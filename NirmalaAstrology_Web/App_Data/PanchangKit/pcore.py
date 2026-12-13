import datetime as dt, math

TZ = 5.5

try:
    import swisseph as swe
    swe.set_sid_mode(swe.SIDM_LAHIRI)
    HAS_SWE = True
except ImportError:
    swe = None
    HAS_SWE = False
    import astronomy as astro

if HAS_SWE:
    FL = swe.FLG_SIDEREAL | swe.FLG_SPEED
    SUN, MOON = swe.SUN, swe.MOON
    MARS, MERCURY, JUPITER, VENUS, SATURN = (
        swe.MARS, swe.MERCURY, swe.JUPITER, swe.VENUS, swe.SATURN
    )
    ENGINE_LABEL = 'Swiss Ephemeris (pyswisseph)'
else:
    SUN, MOON = 'sun', 'moon'
    MARS, MERCURY, JUPITER, VENUS, SATURN = 'mars', 'mercury', 'jupiter', 'venus', 'saturn'
    ENGINE_LABEL = 'Astronomy Engine (VSOP87/ELP2000 – लाहिरी समतुल्य)'
    _BODY_MAP = {
        SUN: astro.Body.Sun,
        MOON: astro.Body.Moon,
        MARS: astro.Body.Mars,
        MERCURY: astro.Body.Mercury,
        JUPITER: astro.Body.Jupiter,
        VENUS: astro.Body.Venus,
        SATURN: astro.Body.Saturn,
    }
    _DIR_RISE = getattr(getattr(astro, 'Direction', None), 'Rise', 1)
    _DIR_SET = getattr(getattr(astro, 'Direction', None), 'Set', -1)
    _ABERR = getattr(getattr(astro, 'Aberration', None), 'Corrected', True)

    _last_rot = (None, None)
    _last_ay = (None, 0.0)

    def _to_astro_time(jd):
        return astro.Time(jd - 2451545.0)

    def _from_astro_res(res, fallback_jd):
        if res is None:
            return fallback_jd
        t = res.time if hasattr(res, 'time') else res
        return t.ut + 2451545.0

    def _nutation_lon_deg(jd):
        T = (jd - 2451545.0) / 36525.0
        rad = math.pi / 180.0
        om = (125.04452 - 1934.136261 * T) * rad
        L = (280.4665 + 36000.7698 * T) * rad
        Lp = (218.3165 + 481267.8813 * T) * rad
        dpsi = -17.20 * math.sin(om) - 1.32 * math.sin(2 * L) - 0.23 * math.sin(2 * Lp) + 0.21 * math.sin(2 * om)
        return dpsi / 3600.0

    def _lahiri_mean(jd):
        T = (jd - 2451545.0) / 36525.0
        return 23.85709233 + (5028.796195 * T + 1.1054348 * T * T) / 3600.0

    def _lahiri_true(jd):
        global _last_ay
        if _last_ay[0] == jd:
            return _last_ay[1]
        v = _lahiri_mean(jd) + _nutation_lon_deg(jd)
        _last_ay = (jd, v)
        return v

    def _mean_node_trop(jd):
        T = (jd - 2451545.0) / 36525.0
        return (125.0445479 - 1934.1362891 * T + 0.0020754 * T * T + (T ** 3) / 467441.0 - (T ** 4) / 60616000.0) % 360.0

    def _trop_lon(body, jd):
        global _last_rot
        t = _to_astro_time(jd)
        vec = astro.GeoVector(_BODY_MAP[body], t, _ABERR)
        if _last_rot[0] == jd:
            rot = _last_rot[1]
        else:
            rot = astro.Rotation_EQJ_ECT(t)
            _last_rot = (jd, rot)
        ecl = astro.RotateVector(rot, vec)
        return math.degrees(math.atan2(ecl.y, ecl.x)) % 360.0

def julday(y, m, d, h=0.0):
    if HAS_SWE:
        return swe.julday(y, m, d, h)
    delta = (dt.datetime(y, m, d) + dt.timedelta(hours=h)) - dt.datetime(2000, 1, 1, 12)
    return 2451545.0 + delta.total_seconds() / 86400.0

def wrap(x):
    return (x + 180) % 360 - 180

def jd_of(d, tz=TZ):
    return julday(d.year, d.month, d.day, d.hour + d.minute / 60.0 + d.second / 3600.0) - tz / 24.0

def to_dt(jd, tz=TZ):
    if HAS_SWE:
        y, m, dd, h = swe.revjul(jd + tz / 24.0)
        return dt.datetime(y, m, dd) + dt.timedelta(hours=h)
    return dt.datetime(2000, 1, 1, 12) + dt.timedelta(days=(jd + tz / 24.0 - 2451545.0))

def tropical_sun_lon(jd):
    if HAS_SWE:
        return swe.calc_ut(jd, SUN, swe.FLG_SWIEPH)[0][0]
    return _trop_lon(SUN, jd)

def lon(body, jd, node_true=False):
    if HAS_SWE:
        if body == 'rahu':
            b = swe.TRUE_NODE if node_true else swe.MEAN_NODE
            return swe.calc_ut(jd, b, FL)[0][0]
        if body == 'ketu':
            return (lon('rahu', jd, node_true) + 180) % 360
        return swe.calc_ut(jd, body, FL)[0][0]
    if body == 'rahu':
        return (_mean_node_trop(jd) - _lahiri_mean(jd)) % 360.0
    if body == 'ketu':
        return (lon('rahu', jd, node_true) + 180.0) % 360.0
    return (_trop_lon(body, jd) - _lahiri_true(jd)) % 360.0

def speed(body, jd, node_true=False):
    if HAS_SWE:
        if body in ('rahu', 'ketu'):
            return swe.calc_ut(jd, swe.TRUE_NODE if node_true else swe.MEAN_NODE, FL)[0][3]
        return swe.calc_ut(jd, body, FL)[0][3]
    if body in ('rahu', 'ketu'):
        return -0.05295377
    h = 1.0 / 48.0
    return wrap(lon(body, jd + h) - lon(body, jd - h)) / (2.0 * h)

def solve(f, a, b, it=28):
    fa = f(a)
    for _ in range(it):
        m = (a + b) / 2.0
        if (f(m) < 0) == (fa < 0): a = m
        else: b = m
    return (a + b) / 2.0

def tithi_angle(jd): return (lon(MOON, jd) - lon(SUN, jd)) % 360.0
def nak_angle(jd): return lon(MOON, jd)
def yoga_angle(jd): return (lon(SUN, jd) + lon(MOON, jd)) % 360.0

def seg_info(angfn, size, jd, maxdur):
    a = angfn(jd); idx = int(a // size); tgt = ((idx + 1) * size) % 360.0
    f = lambda j: wrap(angfn(j) - tgt)
    end = solve(f, jd, jd + maxdur, 26)
    return idx, end

def tithi_seg(jd): return seg_info(tithi_angle, 12, jd, 1.6)
def nak_seg(jd): return seg_info(nak_angle, 360.0 / 27.0, jd, 1.4)
def yoga_seg(jd): return seg_info(yoga_angle, 360.0 / 27.0, jd, 1.6)
def karana_seg(jd): return seg_info(tithi_angle, 6, jd, 0.8)

def sun_rs(date, lat, lonn, alt=0, disc_center=False):
    jd0 = julday(date.year, date.month, date.day, 0) - TZ / 24.0
    if HAS_SWE:
        fl = (swe.BIT_DISC_CENTER if disc_center else 0)
        r = swe.rise_trans(jd0, SUN, swe.CALC_RISE | fl, (lonn, lat, alt), 1013.25, 15)[1][0]
        s = swe.rise_trans(jd0, SUN, swe.CALC_SET | fl, (lonn, lat, alt), 1013.25, 15)[1][0]
        return r, s
    obs = astro.Observer(lat, lonn, alt)
    t0 = _to_astro_time(jd0)
    r = astro.SearchRiseSet(astro.Body.Sun, obs, _DIR_RISE, t0, 1.2)
    s = astro.SearchRiseSet(astro.Body.Sun, obs, _DIR_SET, t0, 1.2)
    return _from_astro_res(r, jd0 + 6.0 / 24.0), _from_astro_res(s, jd0 + 18.0 / 24.0)

def moon_rise(date, lat, lonn):
    jd0 = julday(date.year, date.month, date.day, 0) - TZ / 24.0
    if HAS_SWE:
        return swe.rise_trans(jd0, swe.MOON, swe.CALC_RISE, (lonn, lat, 0), 1013.25, 15)[1][0]
    obs = astro.Observer(lat, lonn, 0)
    t0 = _to_astro_time(jd0)
    r = astro.SearchRiseSet(astro.Body.Moon, obs, _DIR_RISE, t0, 1.2)
    return _from_astro_res(r, jd0 + 1.5)

TITHI = ['प्रतिपदा','द्वितीया','तृतीया','चतुर्थी','पंचमी','षष्ठी','सप्तमी','अष्टमी','नवमी','दशमी','एकादशी','द्वादशी','त्रयोदशी','चतुर्दशी','पूर्णिमा']
NAK = ['अश्विनी','भरणी','कृत्तिका','रोहिणी','मृगशिरा','आर्द्रा','पुनर्वसु','पुष्य','आश्लेषा','मघा','पू.फा.','उ.फा.','हस्त','चित्रा','स्वाती','विशाखा','अनुराधा','ज्येष्ठा','मूल','पू.षा.','उ.षा.','श्रवण','धनिष्ठा','शतभिषा','पू.भा.','उ.भा.','रेवती']
YOGA = ['विष्कुम्भ','प्रीति','आयुष्मान','सौभाग्य','शोभन','अतिगंड','सुकर्मा','धृति','शूल','गंड','वृद्धि','ध्रुव','व्याघात','हर्षण','वज्र','सिद्धि','व्यतिपात','वरीयान्','परिघ','शिव','सिद्ध','साध्य','शुभ','शुक्ल','ब्रह्म','इन्द्र','वैधृति']
KARANA7 = ['बव','बालव','कौलव','तैतिल','गर','वणिज','विष्टि']

def karana_name(k):
    if k == 0: return 'किंस्तु.'
    if k >= 57: return ['शकुनि','चतुष्पाद','नाग'][k-57]
    return KARANA7[(k-1) % 7]

RASHI = ['मेष','वृष','मिथुन','कर्क','सिंह','कन्या','तुला','वृश्चिक','धनु','मकर','कुम्भ','मीन']
WEEK = ['सोम','मंगल','बुध','गुरु','शुक्र','शनि','रवि']

def cross(body, deg, a, b, nt=False):
    f = lambda j: wrap(lon(body, j, nt) - deg)
    fa = f(a)
    lo, hi = a, b
    for _ in range(28):
        m = (lo + hi) / 2.0
        if (f(m) < 0) == (fa < 0): lo = m
        else: hi = m
    return (lo + hi) / 2.0
