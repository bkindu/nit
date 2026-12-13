from pcore import *
import functools, bisect

H = 1/24
MONTHS = ['चैत्र','वैशाख','ज्येष्ठ','आषाढ़','श्रावण','भाद्रपद','आश्विन','कार्तिक','मार्गशीर्ष','पौष','माघ','फाल्गुन']
MON_EN = ['','जन.','फर.','मार्च','अप्रै.','मई','जून','जुला.','अग.','सित.','अक्टू.','नव.','दिस.']
WD1 = {0:'सो',1:'मं',2:'बु',3:'गु',4:'शु',5:'श',6:'र'}

class Place:
    def __init__(s, lat, lon, name=''): s.lat, s.lon, s.name = lat, lon, name

@functools.lru_cache(None)
def sunrs(date, lat, lonn):
    return sun_rs(date, lat, lonn)

def fdate(d): return "%02d %s %s" % (d.day, MON_EN[d.month], WD1[d.weekday()])
def fdate_s(d): return "%02d %s" % (d.day, MON_EN[d.month])
def fdt(jd):
    t = to_dt(jd); t += dt.timedelta(seconds=30); return t

def hm_civil(jd, civil):
    t = fdt(jd); h = (t - dt.datetime(civil.year, civil.month, civil.day)).total_seconds()/3600
    return "%02d:%02d" % (int(h), int(h*60) % 60)

def dm_time(jd):
    t = fdt(jd); return "%02d %s %02d:%02d" % (t.day, MON_EN[t.month], t.hour, t.minute)

def civil_of(jd): return fdt(jd).date()

def cross_ang(fn, deg, a, b):
    f = lambda j: wrap(fn(j) - deg); fa = f(a); lo, hi = a, b
    for _ in range(28):
        m = (lo+hi)/2
        if (f(m) < 0) == (fa < 0): lo = m
        else: hi = m
    return (lo+hi)/2

def new_moons(y0=2024, y1=2030):
    out = []; j = julday(y0, 1, 1, 0)
    prev = tithi_angle(j)
    end = julday(y1, 1, 1, 0)
    while j < end:
        n = j + 0.5; a = tithi_angle(n)
        if prev > 300 and a < 60:
            out.append(cross_ang(tithi_angle, 0, j, n))
        prev = a; j = n
    return out

def sun_rashi(jd): return int(lon(SUN, jd)//30)

class LMonth: pass

def lunar_months(y0=2024, y1=2030):
    nm = new_moons(y0, y1); res = []
    for i in range(len(nm)-1):
        m = LMonth(); m.start = nm[i]; m.end = nm[i+1]
        r0, r1 = sun_rashi(nm[i]), sun_rashi(nm[i+1])
        m.idx = (r0+1) % 12; m.adhika = (r0 == r1)
        m.fm = cross_ang(tithi_angle, 180, nm[i]+10, nm[i]+20)
        res.append(m)
    return res

_LM_CACHE = {}
def lm(y0=2024, y1=2030):
    key = (y0, y1)
    if key not in _LM_CACHE:
        _LM_CACHE[key] = lunar_months(y0, y1)
    return _LM_CACHE[key]

def month_of_jd(jd, L=None):
    lst = L if L is not None else lm()
    for k,m in enumerate(lst):
        if m.start <= jd < m.end: return k, m
    return len(lst)-1, lst[-1]

def paksha_label(jd, L=None):
    lst = L if L is not None else lm()
    k, m = month_of_jd(jd, lst)
    shukla = jd < m.fm
    if shukla: return MONTHS[m.idx], m.adhika, 'शु.'
    if m.adhika: return MONTHS[m.idx], True, 'कृ.'
    nxt = lst[min(k+1, len(lst)-1)]
    return MONTHS[nxt.idx], False, 'कृ.'

def plabel_full(jd, L=None):
    n, a, p = paksha_label(jd, L)
    return ('(अधिक) ' if a else '') + n + (' शुक्ल पक्ष' if p == 'शु.' else ' कृष्ण पक्ष')

class Day: pass

@functools.lru_cache(None)
def day_info(date, lat, lonn):
    d = Day(); d.date = date
    d.rise, d.set = sunrs(date, lat, lonn)
    nxt = sunrs(date + dt.timedelta(days=1), lat, lonn)
    d.next_rise = nxt[0]
    d.noon = (d.rise + d.set)/2
    dl = d.set - d.rise
    d.apar = (d.rise + dl*3/5, d.rise + dl*4/5)
    d.prad = (d.set, d.set + 144/1440)
    d.tithi = int(tithi_angle(d.rise)//12) + 1
    return d

def tithi_at(jd): return int(tithi_angle(jd)//12) + 1

class Seg:
    def __init__(s, idx, start, end): s.idx, s.start, s.end = idx, start, end

def build_segs(angfn, size, j0, j1, maxdur):
    segs = []; j = j0
    while j < j1:
        i, e = seg_info(angfn, size, j, maxdur)
        st = segs[-1].end if segs else None
        segs.append(Seg(i, st, e)); j = e + 1e-5
    first = segs[0]
    tgt = (first.idx*size) % 360
    first.start = cross_ang(angfn, tgt, j0 - 2, j0 + 0.0001)
    return segs

class Segs:
    def __init__(s, segs): s.l = segs; s.ends = [x.end for x in segs]
    def at(s, jd):
        k = bisect.bisect_right(s.ends, jd)
        return s.l[min(k, len(s.l)-1)]
    def after(s, seg):
        k = s.l.index(seg)
        return s.l[k+1] if k+1 < len(s.l) else None

def segsets_jd(jS, jE):
    j0 = jS - 45; j1 = jE + 45
    T = Segs(build_segs(tithi_angle, 12, j0, j1, 1.6))
    N = Segs(build_segs(nak_angle, 360/27, j0, j1, 1.4))
    Y = Segs(build_segs(yoga_angle, 360/27, j0, j1, 1.6))
    K = Segs(build_segs(tithi_angle, 6, j0, j1, 0.8))
    return T, N, Y, K

GR = [('सूर्य', SUN), ('मंगल', MARS), ('बुध', MERCURY), ('गुरु', JUPITER), ('शुक्र', VENUS), ('शनि', SATURN), ('राहु','rahu'), ('केतु','ketu')]
ORB = {MARS:(17,17), MERCURY:(13.2,12.2), VENUS:(10,8), JUPITER:(9,9), SATURN:(15,15)}

def rashi_events(body, j0, j1, step=0.25):
    ev = []; j = j0; prev = int(lon(body,j)//30)
    while j < j1:
        n = j + step; r = int(lon(body,n)//30)
        if r != prev:
            deg = (r*30) if ((r - prev) % 12) == 1 else (prev*30)
            t = cross(body, deg % 360, j, n)
            ev.append((t, r))
        prev = r; j = n
    return ev

def retro_events(body, j0, j1, step=0.5):
    ev = []; j = j0; prev = speed(body, j) < 0
    while j < j1:
        n = j + step; cur = speed(body, n) < 0
        if cur != prev:
            lo, hi = j, n
            for _ in range(26):
                m = (lo+hi)/2
                if (speed(body,m) < 0) == prev: lo = m
                else: hi = m
            ev.append(((lo+hi)/2, 'वक्री' if cur else 'मार्गी'))
        prev = cur; j = n
    return ev

def asta_events(body, j0, j1, step=0.25):
    def sep(j): return abs(wrap(lon(body,j) - lon(SUN,j)))
    def lim(j):
        o = ORB[body]; return o[1] if speed(body,j) < 0 else o[0]
    f = lambda j: sep(j) - lim(j)
    ev = []; j = j0; prev = f(j) < 0
    while j < j1:
        n = j + step; cur = f(n) < 0
        if cur != prev:
            lo, hi = j, n
            for _ in range(26):
                m = (lo+hi)/2
                if (f(m) < 0) == prev: lo = m
                else: hi = m
            ev.append(((lo+hi)/2, 'अस्त' if cur else 'उदय'))
        prev = cur; j = n
    return ev

def overlap(a0, a1, b0, b1): return max(0.0, min(a1,b1) - max(a0,b0))

def days_between(d0, d1):
    d = d0
    while d <= d1:
        yield d; d += dt.timedelta(days=1)

def day_for(seg, P, kind):
    d0 = civil_of(seg.start - 1); d1 = civil_of(seg.end + 1)
    best = None
    for d in days_between(d0, d1):
        di = day_info(d, P.lat, P.lon)
        if kind == 'udaya': w = (di.rise, di.rise + 1/1440)
        elif kind == 'pradosh': w = di.prad
        elif kind == 'aparahna': w = di.apar
        elif kind == 'madhyahna': w = (di.noon - 1/48, di.noon + 1/48)
        elif kind == 'nishita':
            m = (di.set + sunrs(d + dt.timedelta(days=1), P.lat, P.lon)[0]) / 2
            w = (m - 1/48, m + 1/48)
        o = overlap(seg.start, seg.end, *w)
        if o > 0 and (best is None or o > best[0] + 1e-9): best = (o, d)
    return best[1] if best else None

def udaya_days(seg, P):
    out = []
    for d in days_between(civil_of(seg.start-1), civil_of(seg.end+1)):
        di = day_info(d, P.lat, P.lon)
        if seg.start <= di.rise < seg.end: out.append(d)
    return out

def ekadashi_day(seg, P):
    u = udaya_days(seg, P)
    if u: return u[-1]
    for d in days_between(civil_of(seg.start-1), civil_of(seg.end+1)):
        if day_info(d, P.lat, P.lon).rise >= seg.end: return d
    return civil_of(seg.end)

def udaya_day_first(seg, P):
    u = udaya_days(seg, P)
    if u: return u[0]
    return ekadashi_day(seg, P)

def viddha(d, P):
    di = day_info(d, P.lat, P.lon)
    return tithi_at(di.rise - 96/1440) in (10, 25)

def ekadashi_vrat_day(seg, P):
    d = ekadashi_day(seg, P)
    if d in udaya_days(seg, P) and viddha(d, P): d += dt.timedelta(days=1)
    return d

def moonrise_jd(d, P):
    return moon_rise(d, P.lat, P.lon)
