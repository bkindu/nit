import sys, json, argparse, datetime as dt
from engine import *
from openpyxl import Workbook
from openpyxl.styles import Font, PatternFill, Alignment, Border, Side
from openpyxl.utils import get_column_letter

def _cell_json(v):
    if v is None:
        return ''
    if isinstance(v, dt.datetime):
        return v.strftime('%Y-%m-%d %H:%M')
    if isinstance(v, dt.date):
        return v.isoformat()
    if isinstance(v, float):
        return round(v, 4)
    if isinstance(v, (int, bool, str)):
        return v
    return str(v)

def build(P, samvat=2083, out='Panchang_2083.xlsx', start_date=None, end_date=None, data_out=None):
    start_year = samvat - 57
    if start_date and end_date:
        S, E = start_date, end_date
        L = lm(S.year - 1, E.year + 2)
    else:
        L = lm(start_year - 1, start_year + 3)
        chaitra = [m for m in L if m.idx == 0 and not m.adhika and to_dt(m.start).year in (start_year, start_year+1)]
        S = civil_of(chaitra[0].start)
        E = civil_of(chaitra[1].start) - dt.timedelta(days=1)

    jS = jd_of(dt.datetime(S.year, S.month, S.day))
    jE = jd_of(dt.datetime(E.year, E.month, E.day)) + 1
    T, N, Y, K = segsets_jd(jS, jE)

    sheets_data = []
    wb = Workbook()
    wb.remove(wb.active)
    HF = Font(name='Nirmala UI', bold=True, color='FFFFFF')
    BF = Font(name='Nirmala UI')
    thin = Side(style='thin', color='C9B27A')
    BR = Border(left=thin, right=thin, top=thin, bottom=thin)

    def sheet(title, headers, rows, widths=None, title_text=None):
        json_rows = []
        ws = wb.create_sheet(title[:31])
        r0 = 1
        if title_text:
            ws.cell(1, 1, title_text).font = Font(name='Nirmala UI', bold=True, size=13, color='5B2A86')
            ws.merge_cells(start_row=1, start_column=1, end_row=1, end_column=len(headers))
            r0 = 2
        for c, h in enumerate(headers, 1):
            x = ws.cell(r0, c, h)
            x.font = HF
            x.fill = PatternFill('solid', fgColor='5B2A86')
            x.alignment = Alignment(horizontal='center', vertical='center', wrap_text=True)
            x.border = BR
        for i, row in enumerate(rows):
            fill = None
            merge = False
            cells = row
            if isinstance(row, dict):
                fill = row.get('fill')
                merge = row.get('merge', False)
                cells = row['cells']
            json_rows.append({
                'cells': [_cell_json(v) for v in cells],
                'fill': fill,
                'merge': bool(merge)
            })
            for c, v in enumerate(cells, 1):
                x = ws.cell(r0 + 1 + i, c, v)
                x.font = BF
                x.border = BR
                x.alignment = Alignment(horizontal='center', vertical='center', wrap_text=True)
                if fill:
                    x.fill = PatternFill('solid', fgColor=fill)
            if merge:
                ws.merge_cells(start_row=r0+1+i, start_column=1, end_row=r0+1+i, end_column=len(headers))
                mc = ws.cell(r0+1+i, 1)
                mc.font = Font(name='Nirmala UI', bold=True, color='FFFFFF')
                mc.fill = PatternFill('solid', fgColor='C0392B')
        for c in range(1, len(headers) + 1):
            ws.column_dimensions[get_column_letter(c)].width = (widths[c-1] if widths else 16)
        ws.freeze_panes = ws.cell(r0 + 1, 1)
        sheets_data.append({
            'id': title[:31],
            'title': title_text or title,
            'headers': list(headers),
            'rows': json_rows
        })
        return ws

    # ---------------- 1, 2, 3: Graha, Vakri-Margi, Asta-Udaya
    G_rows, V_rows, A_rows = [], [], []
    notes = {}
    def note(d, t): notes.setdefault(d, []).append(t)

    for name, body in GR:
        for t, r in rashi_events(body, jS, jE, 0.25 if body != SUN else 0.5):
            d = fdt(t).date()
            if body == SUN:
                note(d, 'सूर्य संक्रान्ति: %s %s' % (RASHI[r], hm_civil(t, d)))
            else:
                note(d, '%s %s में %s' % (name, RASHI[r], hm_civil(t, d)))
            G_rows.append([name, RASHI[r], d, WEEK[d.weekday()], hm_civil(t, d), dm_time(t)])

        if body in (SUN, 'rahu', 'ketu'):
            continue

        ev = retro_events(body, jS - 300, jE + 300)
        i = 0
        while i < len(ev):
            t0, k0 = ev[i]
            if k0 == 'वक्री':
                t1 = ev[i+1][0] if i+1 < len(ev) else None
                if (t1 is None or t1 >= jS) and t0 <= jE:
                    V_rows.append([name, fdt(t0), fdt(t1) if t1 else '', (t1 - t0) if t1 else ''])
                    if jS <= t0 <= jE: note(fdt(t0).date(), '%s वक्री %s' % (name, hm_civil(t0, fdt(t0).date())))
                    if t1 and jS <= t1 <= jE: note(fdt(t1).date(), '%s मार्गी %s' % (name, hm_civil(t1, fdt(t1).date())))
            i += 1

        if body in ORB:
            ev = asta_events(body, jS - 300, jE + 300)
            i = 0
            while i < len(ev):
                t0, k0 = ev[i]
                if k0 == 'अस्त':
                    t1 = ev[i+1][0] if i+1 < len(ev) else None
                    if (t1 is None or t1 >= jS) and t0 <= jE:
                        A_rows.append([name, fdt(t0), fdt(t1) if t1 else '', (t1 - t0) if t1 else ''])
                        if jS <= t0 <= jE: note(fdt(t0).date(), '%s अस्त %s' % (name, hm_civil(t0, fdt(t0).date())))
                        if t1 and jS <= t1 <= jE: note(fdt(t1).date(), '%s उदय %s' % (name, hm_civil(t1, fdt(t1).date())))
                i += 1

    order = {n: i for i, (n, _) in enumerate(GR)}
    G_rows.sort(key=lambda r: (order[r[0]], r[2], r[4]))

    ws = sheet('ग्रह राशि प्रवेश', ['ग्रह','राशि','दिनांक','वार','समय (24+)','दिनांक-समय'], G_rows,
               [10,12,14,8,12,22],
               title_text='ग्रहों का राशि प्रवेश काल – संवत् %d  (राहु-केतु: मध्यम गति, सदैव वक्री)' % samvat)
    for r in ws.iter_rows(min_row=3, min_col=3, max_col=3):
        r[0].number_format = 'DD-MMM-YYYY'

    ws = sheet('वक्री-मार्गी', ['ग्रह','वक्री आरंभ','मार्गी (वक्री समाप्त)','अवधि (दिन)'],
               [[a, b, c, round(d, 1) if d != '' else ''] for a, b, c, d in V_rows],
               [12,22,22,12],
               title_text='ग्रहों के वक्री होने की अवधि – राहु-केतु सदैव वक्री')
    for r in ws.iter_rows(min_row=3, min_col=2, max_col=3):
        for c in r: c.number_format = 'DD-MMM-YYYY HH:MM'

    ws = sheet('अस्त-उदय', ['ग्रह','अस्त आरंभ','उदय (अस्त समाप्त)','अवधि (दिन)'],
               [[a, b, c, round(d, 1) if d != '' else ''] for a, b, c, d in A_rows],
               [12,22,22,12],
               title_text='ग्रहों के अस्त होने की अवधि – राहु-केतु सदैव अस्त (छाया ग्रह)')
    for r in ws.iter_rows(min_row=3, min_col=2, max_col=3):
        for c in r: c.number_format = 'DD-MMM-YYYY HH:MM'

    # ---------------- 4: Sankranti - Purnima - Vrat
    segs = lambda num: [s for s in T.l if s.idx+1 == num and jS-3 <= s.start <= jE+3]
    def moon_day(s):
        c = [d for d in days_between(civil_of(s.start-1), civil_of(s.end+1)) if s.start <= moonrise_jd(d, P) < s.end]
        return c[0] if c else udaya_day_first(s, P)
    def in_rng(d): return d is not None and S <= d <= E

    V = {}
    V['purnima'] = [udaya_day_first(s, P) for s in segs(15)]
    V['amavasya'] = [udaya_day_first(s, P) for s in segs(30)]
    V['satya'] = [day_for(s, P, 'pradosh') for s in segs(15)]
    V['shivratri'] = [day_for(s, P, 'nishita') for s in segs(29)]
    V['sankashti'] = [moon_day(s) for s in segs(19)]
    V['ganesh'] = [day_for(s, P, 'madhyahna') for s in segs(4)]
    V['durga'] = [udaya_day_first(s, P) for s in segs(8)]
    V['kala'] = [day_for(s, P, 'nishita') for s in segs(23)]
    V['rohini'] = []
    for d in days_between(S, E):
        di = day_info(d, P.lat, P.lon)
        if N.at(di.rise).idx == 3 and (not V['rohini'] or (d - V['rohini'][-1]).days > 2):
            V['rohini'].append(d)

    def sayan_cross(deg, a, b):
        f = lambda j: wrap(tropical_sun_lon(j) - deg)
        fa = f(a); lo, hi = a, b
        for _ in range(28):
            m = (lo + hi) / 2
            if (f(m) < 0) == (fa < 0): lo = m
            else: hi = m
        return (lo + hi) / 2

    sayan = []
    j = jS - 2; prev = int(tropical_sun_lon(j) // 30)
    while j < jE + 2:
        n = j + 1; r = int(tropical_sun_lon(n) // 30)
        if r != prev: sayan.append((sayan_cross(r*30, j, n), r))
        prev = r; j = n

    months = []; d = dt.date(S.year, S.month, 1)
    while d <= E:
        months.append(d)
        d = (d.replace(day=28) + dt.timedelta(days=4)).replace(day=1)

    MN = ['','जनवरी','फरवरी','मार्च','अप्रैल','मई','जून','जुलाई','अगस्त','सितंबर','अक्टूबर','नवंबर','दिसंबर']
    sun_ev = [(t, r) for t, r in rashi_events(SUN, jS - 2, jE + 2, 0.5)]
    rows = []
    for i, m0 in enumerate(months):
        def pick(lst):
            out = [x for x in lst if in_rng(x) and x.year == m0.year and x.month == m0.month]
            return '\n'.join(fdate(x) for x in out)
        sk = '\n'.join('%s %s %s' % (fdate(fdt(t).date()), RASHI[r], hm_civil(t, fdt(t).date())) for t, r in sun_ev if fdt(t).year == m0.year and fdt(t).month == m0.month)
        sy = '\n'.join('%s %s' % (fdate(fdt(t).date()), RASHI[r]) for t, r in sayan if fdt(t).year == m0.year and fdt(t).month == m0.month)
        rows.append({
            'cells': ['%s %d' % (MN[m0.month], m0.year), sk, pick(V['purnima']), pick(V['amavasya']), pick(V['satya']), pick(V['shivratri']), pick(V['sankashti']), pick(V['ganesh']), pick(V['durga']), pick(V['kala']), pick(V['rohini']), sy],
            'fill': 'E8EFB0' if i % 2 else None
        })
    sheet('संक्रान्ति-पूर्णिमा-व्रत',
          ['माह','सूर्य संक्रान्ति (निरयण)','पूर्णिमा','अमावस','श्री सत्यनारायण व्रत','शिवरात्रि व्रत (मासिक)','संकष्टी चौथ','श्री गणेश चतुर्थी','दुर्गाष्टमी','कालाष्टमी','रोहिणी व्रत','सूर्य संक्रान्ति (सायन)'],
          rows, [14,22,14,14,16,16,14,14,14,14,14,16],
          title_text='विक्रमी संवत् %d के संक्रान्ति, पूर्णिमा, अमावस व व्रत एकदृष्ट्या' % samvat)

    # ---------------- 5: Ekadashi - Pradosh
    EKA = {('चैत्र','शु.'):'कामदा',('वैशाख','कृ.'):'वरुथिनी',('वैशाख','शु.'):'मोहिनी',('ज्येष्ठ','कृ.'):'अपरा',('ज्येष्ठ','शु.'):'निर्जला',('आषाढ़','कृ.'):'योगिनी',('आषाढ़','शु.'):'हरिशयनी',('श्रावण','कृ.'):'कामिका',('श्रावण','शु.'):'पवित्रा',('भाद्रपद','कृ.'):'अजा',('भाद्रपद','शु.'):'पद्मा',('आश्विन','कृ.'):'इन्दिरा',('आश्विन','शु.'):'पापांकुशा',('कार्तिक','कृ.'):'रमा',('कार्तिक','शु.'):'हरिप्रबोधिनी',('मार्गशीर्ष','कृ.'):'उत्पन्ना',('मार्गशीर्ष','शु.'):'मोक्षदा',('पौष','कृ.'):'सफला',('पौष','शु.'):'पुत्रदा',('माघ','कृ.'):'षट्तिला',('माघ','शु.'):'जया',('फाल्गुन','कृ.'):'विजया',('फाल्गुन','शु.'):'आमलकी',('चैत्र','कृ.'):'पापमोचनी'}
    ek_rows, ek_dates = [], []
    for s in sorted(segs(11) + segs(26), key=lambda x: x.start):
        d = ekadashi_vrat_day(s, P)
        if not in_rng(d): continue
        n, a, p = paksha_label(s.start + 0.3, L)
        nm = 'पुरुषोत्तम' if a else EKA.get((n, p), '')
        ek_dates.append((d, nm))
        ek_rows.append((d, n + ('(अ)' if a else '') + ' ' + p, nm))

    pr_dates = []
    for s in sorted(segs(13) + segs(28), key=lambda x: x.start):
        d = day_for(s, P, 'pradosh')
        if in_rng(d): pr_dates.append(d)

    PN = {0:'सोम प्रदोष', 1:'भौम प्रदोष', 5:'शनि प्रदोष'}
    pr_list = [(d, PN.get(d.weekday(), '')) for d in pr_dates]
    rows = []
    for i in range(max(len(ek_rows), len(pr_list))):
        ek = ek_rows[i] if i < len(ek_rows) else (None, '', '')
        pd_ = pr_list[i] if i < len(pr_list) else (None, '')
        rows.append({'cells': [ek[1], fdate(ek[0]) if ek[0] else '', ek[2], fdate(pd_[0]) if pd_[0] else '', pd_[1]], 'fill': 'DDEBF7' if i % 2 else None})
    for d, nm in ek_dates: note(d, 'एकादशी व्रत – ' + nm)
    for d, nn in pr_list: note(d, 'प्रदोष व्रत' + (' (' + nn + ')' if nn else ''))
    sheet('एकादशी-प्रदोष', ['मास-पक्ष (एकादशी)','एकादशी व्रत दिनांक','एकादशी संज्ञा','प्रदोष व्रत दिनांक','प्रदोष संज्ञा'],
          rows, [22,16,18,16,16],
          title_text='विक्रमी संवत् %d के एकादशी व प्रदोष व्रत' % samvat)

    # ---------------- 6: Shraddh
    SH = ['पूर्णिमा/प्रोष्ठपदी','पहला','दूसरा','तीसरा','चौथा','पांचवां','छठा','सातवां','आठवां','नौवां','दसवां','ग्यारहवां','बारहवां','तेरहवां','चौदहवां','अमावस (सर्वपितृ)']
    sh_rows = []
    pfs = [m for m in L if m.idx == 5 and not m.adhika and (S - dt.timedelta(days=20)) <= civil_of(m.start) <= E]
    for pf in pfs:
        fm = pf.fm
        block = []
        for k, nm in enumerate(SH):
            num = 15 if k == 0 else (15 + k if k < 15 else 30)
            cand = [s for s in T.l if s.idx+1 == num and s.start > fm - 1.5 and s.start < fm + 17]
            if not cand: continue
            d = day_for(cand[0], P, 'aparahna') or udaya_day_first(cand[0], P)
            if not in_rng(d): continue
            block.append([nm, fdate(d), d, 'श्राद्ध तिथि' if k else 'पूर्णिमा श्राद्ध'])
        if len(block) >= 16:
            block[-1][3] = 'सर्वपितृ अमावस्या'
            block[14][3] = 'चतुर्दशी – शस्त्र/विष/दुर्घटना मृत्यु का श्राद्ध'
        sh_rows.extend(block)
    ws = sheet('श्राद्ध', ['श्राद्ध संख्या','आश्विन कृष्ण पक्ष के श्राद्ध (दिनांक-वार)','दिनांक','टिप्पणी'], sh_rows,
               [26,30,14,48], title_text='श्राद्ध (पितृ पक्ष) – अपराह्न काल नियम')
    for r in ws.iter_rows(min_row=3, min_col=3, max_col=3):
        r[0].number_format = 'DD-MMM-YYYY'
    for r in sh_rows: note(r[2], 'श्राद्ध – ' + r[0])

    # ---------------- 7: Navratri
    def nav_block(month_idx, title):
        ms = [x for x in L if x.idx == month_idx and not x.adhika and (S - dt.timedelta(days=10)) <= civil_of(x.start) <= (E + dt.timedelta(days=1))]
        out = []
        for m in ms:
            p1s = [s for s in T.l if s.idx == 0 and abs(s.start - m.start) < 0.5]
            n9s = [s for s in T.l if s.idx == 8 and s.start > m.start and s.start < m.start + 10]
            if not p1s or not n9s: continue
            p1, n9 = p1s[0], n9s[0]
            ud = udaya_days(p1, P)
            start = ud[0] if ud else day_for(p1, P, 'madhyahna') or civil_of(p1.start)
            if not ud and civil_of(p1.start) < start: start = civil_of(p1.start)
            endd = udaya_days(n9, P)
            endd = endd[0] if endd else day_for(n9, P, 'madhyahna')
            for d in days_between(start, endd):
                if not in_rng(d): continue
                di = day_info(d, P.lat, P.lon)
                t = 1 if d == start else tithi_at(di.rise)
                day_nm = ['पहला','दूसरा','तीसरा','चौथा','पांचवां','छठा','सातवां','आठवां','नौवां'][t-1] if 1 <= t <= 9 else str(t)
                out.append([title, day_nm, fdate(d), d, TITHI[t-1] if 1 <= t <= 15 else ''])
            pd_ = endd + dt.timedelta(days=1)
            if in_rng(pd_):
                out.append([title, 'व्रत पारणा', fdate(pd_), pd_, ''])
        return out

    nv = []
    nv += nav_block(0, 'चैत्र के नवरात्र (वासंतिक)')
    nv += nav_block(6, 'आश्विन के नवरात्र (शारदीय)')
    nv += nav_block(3, 'गुप्त नवरात्र (आषाढ़)')
    nv += nav_block(10, 'गुप्त नवरात्र (माघ)')
    nv.sort(key=lambda r: r[3])
    ws = sheet('नवरात्र', ['नवरात्र','दिन','दिनांक-वार','दिनांक','तिथि'], nv, [28,14,16,14,14],
               title_text='नवरात्र (शुक्ल प्रतिपदा से नवमी) – उदया तिथि के अनुसार')
    for r in ws.iter_rows(min_row=3, min_col=4, max_col=4): r[0].number_format = 'DD-MMM-YYYY'
    for r in nv: note(r[3], r[0].split(' (')[0] + ' – ' + r[1])

    for k, v in (('purnima','पूर्णिमा'),('amavasya','अमावस्या'),('satya','सत्यनारायण व्रत'),('shivratri','मासिक शिवरात्रि'),('sankashti','संकष्टी चतुर्थी'),('ganesh','गणेश चतुर्थी'),('durga','दुर्गाष्टमी'),('kala','कालाष्टमी'),('rohini','रोहिणी व्रत')):
        for d in V[k]:
            if in_rng(d): note(d, v)

    # ---------------- 8: Daily Panchang
    sun_in = [(civil_of(t), r) for t, r in rashi_events(SUN, jS - 40, jE + 2, 0.5)]
    def pravishta(d):
        last = None
        for dd, r in sun_in:
            if dd <= d: last = (dd, r)
        return ((d - last[0]).days + 1) if last else ''

    daily = []; cur_label = None
    for d in days_between(S, E):
        di = day_info(d, P.lat, P.lon)
        rise, nxt = di.rise, di.next_rise
        ts = T.at(rise)
        lab = plabel_full(di.set - 0.01 if (ts.idx == 29 and T.at(di.set - 0.01).idx == 0) else rise, L)
        if lab != cur_label:
            cur_label = lab
            daily.append({'cells': [lab + ' (%s से)' % fdate_s(d)], 'merge': True})

        def endtxt(e): return 'अहोरात्र' if e >= nxt else hm_civil(e, d)
        def chain(SG, names):
            sg = SG.at(rise); out = []
            while sg:
                out.append((names[sg.idx], endtxt(sg.end)))
                if sg.end >= nxt: break
                sg = SG.after(sg)
                if not sg or sg.end >= nxt:
                    if sg: out.append((names[sg.idx], endtxt(sg.end)))
                    break
            return out

        nk = chain(N, NAK); yg = chain(Y, YOGA)
        ks = K.at(rise)
        r0 = int(lon(MOON, rise) // 30); r1 = int(lon(MOON, nxt) // 30)
        mr, mt = RASHI[r0], ''
        if r1 != r0:
            t = cross(MOON, (r1 * 30) % 360, rise, nxt)
            mr = RASHI[r1]; mt = hm_civil(t, d)
        pv = pravishta(d)

        bh = ''
        for sg in K.l:
            if karana_name(sg.idx) == 'विष्टि' and sg.end > rise and sg.start < nxt:
                a = sg.start >= rise; b = sg.end <= nxt
                if a and b: bh = 'भद्रा %s से %s तक' % (hm_civil(sg.start, d), hm_civil(sg.end, d))
                elif a: bh = 'भद्रा %s से' % hm_civil(sg.start, d)
                elif b: bh = 'भद्रा %s तक' % hm_civil(sg.end, d)

        nts = list(notes.get(d, []))
        if bh: nts.append(bh)

        ksh = []
        sg = ts
        while sg and sg.end < nxt:
            sg = T.after(sg)
            if sg and sg.end < nxt: ksh.append(sg)

        def tdisp(n): return n if n <= 15 else n - 15
        row = [tdisp(ts.idx + 1), WEEK[d.weekday()], endtxt(ts.end),
               '\n'.join(a for a, b in nk), '\n'.join(b for a, b in nk),
               '\n'.join(a for a, b in yg), '\n'.join(b for a, b in yg),
               karana_name(ks.idx), endtxt(ks.end), pv, d, mr, mt,
               hm_civil(di.rise, d), hm_civil(di.set, d), '; '.join(nts)]
        for s in ksh:
            row[-1] = (row[-1] + '; ' if row[-1] else '') + '%s तिथि क्षय' % TITHI[s.idx % 15]
        daily.append({'cells': row, 'fill': None})
        for s in ksh:
            daily.append({'cells': [tdisp(s.idx + 1), row[1], hm_civil(s.end, d), '-','-','-','-','-','-','','','','','','', '%s तिथि क्षय' % TITHI[s.idx % 15]], 'fill': 'F4B183'})

    hdr = ['तिथि','वार','समाप्ति काल','नक्षत्र','समाप्ति काल','योग','समाप्ति काल','करण','समाप्ति काल','प्रविष्टा (सौर दिन)','दिनांक','चंद्र राशि','प्रवेश काल','सूर्योदय','सूर्यास्त','विशेष / व्रत / ग्रह']
    ws = sheet('दैनिक पंचांग', hdr, daily, [7,8,11,14,11,14,11,10,11,10,13,10,10,9,9,60],
               title_text='दैनिक पंचांग – विक्रमी संवत् %d  (स्थान: %s  अक्षांश %.4f  देशांतर %.4f; लाहिरी अयनांश; समय IST 24+ घंटे)' % (samvat, P.name or '-', P.lat, P.lon))
    for r in ws.iter_rows(min_row=3, min_col=11, max_col=11):
        r[0].number_format = 'DD-MMM-YYYY'
    ws.row_dimensions[2].height = 30

    # ---------------- 9: Info
    info = [
        ['स्थान', '%s (lat %.4f, lon %.4f)' % (P.name or '-', P.lat, P.lon)],
        ['अयनांश', 'लाहिरी (चित्रपक्ष)'],
        ['गणना', ENGINE_LABEL],
        ['राहु', 'मध्यम (Mean) नोड – पुस्तिका से मिलान'],
        ['अस्त परिधि (अंश)', 'मंगल 17, बुध 13.2 (वक्री 12.2), गुरु 9, शुक्र 10 (वक्री 8), शनि 15'],
        ['नियम – एकादशी', 'उदया तिथि; दशमी-विद्ध (अरुणोदय) हो तो अगला दिन; वृद्धि हो तो दूसरा दिन'],
        ['नियम – प्रदोष', 'सूर्यास्त से 2 घं 24 मि में त्रयोदशी'],
        ['नियम – श्राद्ध', 'अपराह्न काल (दिनमान का 3/5 से 4/5)'],
        ['नियम – नवरात्र', 'प्रतिपदा से नवमी, उदया तिथि'],
        ['अवधि', '%s से %s' % (S, E)]
    ]
    sheet('जानकारी', ['विवरण','मान'], info, [28,90], title_text='गणना सेटिंग')

    if out:
        wb.save(out)
    if data_out:
        payload = {
            'success': True,
            'engine': ENGINE_LABEL,
            'place': {'name': P.name, 'lat': P.lat, 'lon': P.lon},
            'samvat': samvat,
            'from': S.isoformat(),
            'to': E.isoformat(),
            'sheets': sheets_data
        }
        with open(data_out, 'w', encoding='utf-8') as f:
            json.dump(payload, f, ensure_ascii=False)
    return out or data_out

def parse_date(s):
    if not s: return None
    return dt.date.fromisoformat(s.strip()[:10])

if __name__ == '__main__':
    ap = argparse.ArgumentParser(description='Panchang Excel export (booklet style)')
    ap.add_argument('--json', default='', help='UTF-8 JSON input file written by Excel VBA')
    ap.add_argument('--lat', type=float, default=30.7333)
    ap.add_argument('--lon', type=float, default=76.7794)
    ap.add_argument('--name', default='चंडीगढ़')
    ap.add_argument('--start', default='')
    ap.add_argument('--end', default='')
    ap.add_argument('--samvat', type=int, default=2083)
    ap.add_argument('--out', default='Panchang_2083.xlsx')
    ap.add_argument('--data-out', default='', help='Optional UTF-8 JSON of all sheets (for web UI)')
    a = ap.parse_args()

    data_out = a.data_out or None
    if a.json:
        with open(a.json, 'r', encoding='utf-8-sig') as f:
            cfg = json.load(f)
        P = Place(float(cfg['lat']), float(cfg['lon']), cfg.get('name') or 'चंडीगढ़')
        sd = parse_date(cfg.get('start', ''))
        ed = parse_date(cfg.get('end', ''))
        sv = int(cfg.get('samvat') or 2083)
        out = cfg.get('out') or a.out
        data_out = cfg.get('data_out') or data_out
        print(build(P, samvat=sv, out=out, start_date=sd, end_date=ed, data_out=data_out))
    else:
        P = Place(a.lat, a.lon, a.name or 'lat %.2f lon %.2f' % (a.lat, a.lon))
        print(build(P, samvat=a.samvat, out=a.out, start_date=parse_date(a.start), end_date=parse_date(a.end), data_out=data_out))
