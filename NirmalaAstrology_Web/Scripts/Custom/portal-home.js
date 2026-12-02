/* ============================================================
   Nirmala Astrology Portal Home Controller
   - Live Panchang reload on Date or Location change (/api/v1/panchang)
   - Interactive 3D Mantra Flip Card (/data/mantras.json)
   ============================================================ */
(function () {
    'use strict';

    var mantras = [];
    var currentIdx = 0;

    function esc(s) {
        return String(s == null ? '' : s)
            .replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;');
    }

    function renderMantra(idx) {
        if (!mantras.length) return;
        currentIdx = (idx + mantras.length) % mantras.length;
        var m = mantras[currentIdx];
        var setText = function (id, val) { var el = document.getElementById(id); if (el) el.textContent = val || ''; };
        setText('mDayBadge', m.day || 'Any');
        setText('mCountBadge', (m.count || 108) + 'x');
        setText('mDeity', m.deity || '');
        setText('mTitle', m.title || '');
        setText('mSanskrit', m.sanskrit || '');
        setText('mTranslit', m.transliteration || '');
        setText('mBackTitle', m.title || '');
        setText('mBackCount', (m.count || 108) + ' Chants');
        setText('mMeaning', m.meaning || '');
        setText('mBenefit', m.benefit || '');

        var audioWrap = document.getElementById('mAudioWrap');
        var audioPlayer = document.getElementById('mAudioPlayer');
        if (audioWrap && audioPlayer) {
            if (m.audioUrl) {
                audioPlayer.src = m.audioUrl;
                audioWrap.classList.remove('d-none');
            } else {
                audioPlayer.removeAttribute('src');
                audioWrap.classList.add('d-none');
            }
        }
    }

    function initMantraWidget() {
        var scene = document.getElementById('mantraFlipScene');
        var card = document.getElementById('mantraFlipCard');
        if (scene && card) {
            var toggleFlip = function (e) {
                if (e && e.target && e.target.closest('audio')) return;
                card.classList.toggle('is-flipped');
            };
            scene.addEventListener('click', toggleFlip);
            scene.addEventListener('keydown', function (e) {
                if (e.key === 'Enter' || e.key === ' ') { e.preventDefault(); toggleFlip(e); }
            });
        }

        fetch('/data/mantras.json?t=' + Date.now())
            .then(function (r) { return r.json(); })
            .then(function (data) {
                if (data && Array.isArray(data.mantras) && data.mantras.length) {
                    mantras = data.mantras;
                    var days = ['Sunday', 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday'];
                    var todayName = days[new Date().getDay()];
                    var found = mantras.findIndex(function (m) { return String(m.day || '').toLowerCase() === todayName.toLowerCase(); });
                    renderMantra(found >= 0 ? found : 0);
                }
            })
            .catch(function () { });

        var prevBtn = document.getElementById('mantraPrevBtn');
        var nextBtn = document.getElementById('mantraNextBtn');
        var randBtn = document.getElementById('mantraRandomBtn');
        if (prevBtn) prevBtn.addEventListener('click', function () {
            if (card) card.classList.remove('is-flipped');
            renderMantra(currentIdx - 1);
        });
        if (nextBtn) nextBtn.addEventListener('click', function () {
            if (card) card.classList.remove('is-flipped');
            renderMantra(currentIdx + 1);
        });
        if (randBtn) randBtn.addEventListener('click', function () {
            if (mantras.length < 2) return;
            var next = currentIdx;
            while (next === currentIdx) next = Math.floor(Math.random() * mantras.length);
            if (card) card.classList.remove('is-flipped');
            renderMantra(next);
        });
    }

    function renderChoghadiyaGrid(slots) {
        return '<div class="row g-2">' + (slots || []).map(function (s) {
            var cls = s.Quality === 'Good' ? 'bg-success-subtle text-success'
                : (s.Quality === 'Neutral' ? 'bg-warning-subtle text-warning-emphasis' : 'bg-danger-subtle text-danger');
            return '<div class="col-6 col-md-3"><div class="p-2 rounded border small h-100" data-slot-start="' + s.StartHour + '" data-slot-end="' + s.EndHour + '">' +
                '<div class="d-flex justify-content-between align-items-center mb-1"><span class="badge ' + cls + '">' + esc(s.Name) + '</span>' +
                '<span class="badge bg-danger live-now-badge d-none" style="font-size:0.6rem;">NOW</span></div>' +
                '<div class="text-muted" style="font-size:0.75rem;">' + esc(s.StartText) + ' – ' + esc(s.EndText) + '</div></div></div>';
        }).join('') + '</div>';
    }

    function reloadPanchang() {
        var dateEl = document.getElementById('homePanchangDate');
        var bodyEl = document.getElementById('homePanchangBody');
        if (!bodyEl) return;
        var dateVal = dateEl ? dateEl.value : '';
        bodyEl.style.opacity = '0.55';
        fetch('/api/v1/panchang?date=' + encodeURIComponent(dateVal))
            .then(function (r) { return r.json(); })
            .then(function (res) {
                bodyEl.style.opacity = '1';
                if (!res || !res.success || !res.panchang) return;
                var p = res.panchang;
                var sub = document.getElementById('panchangSubTitle');
                if (sub) sub.textContent = p.PlaceName + ' • ' + p.DateText + ' • ' + p.VaarName;
                var cityBtn = document.getElementById('panchangCityBtn');
                if (cityBtn) cityBtn.textContent = p.PlaceName;
                var heroLoc = document.getElementById('heroLocName');
                if (heroLoc) heroLoc.textContent = p.PlaceName;

                var karanaHtml = (p.Karanas || []).map(function (k) {
                    return '<div class="small"><strong>' + esc(k.Name) + '</strong> <span class="text-muted">(' + esc(k.StartText) + ' – ' + esc(k.EndText) + ')</span></div>';
                }).join('');

                bodyEl.innerHTML =
                    '<div class="row g-2 mb-3">' +
                    '  <div class="col-sm-6 col-md-4"><div class="panchang-metric-tile"><div class="panchang-metric-label">Tithi</div><div class="panchang-metric-val">' + esc(p.Tithi.Name) + ' <small class="fw-normal text-muted">(' + esc(p.Paksha) + ')</small></div><div class="small text-muted">Until ' + esc(p.Tithi.EndText) + '</div></div></div>' +
                    '  <div class="col-sm-6 col-md-4"><div class="panchang-metric-tile"><div class="panchang-metric-label">Nakshatra</div><div class="panchang-metric-val">' + esc(p.Nakshatra.Name) + ' <small class="fw-normal text-muted">(P' + esc(p.NakshatraPada) + ')</small></div><div class="small text-muted">Lord: ' + esc(p.NakshatraLord) + ' &bull; Until ' + esc(p.Nakshatra.EndText) + '</div></div></div>' +
                    '  <div class="col-sm-6 col-md-4"><div class="panchang-metric-tile"><div class="panchang-metric-label">Yoga &amp; Vaar</div><div class="panchang-metric-val">' + esc(p.Yoga.Name) + '</div><div class="small text-muted">Until ' + esc(p.Yoga.EndText) + ' &bull; ' + esc(p.VaarLord) + '</div></div></div>' +
                    '  <div class="col-sm-6 col-md-4"><div class="panchang-metric-tile"><div class="panchang-metric-label">Karana</div>' + karanaHtml + '</div></div>' +
                    '  <div class="col-sm-6 col-md-4"><div class="panchang-metric-tile"><div class="panchang-metric-label">Sun &amp; Moon</div><div class="small"><strong>Rise:</strong> ' + esc(p.Sunrise) + ' &bull; <strong>Set:</strong> ' + esc(p.Sunset) + '</div><div class="small text-muted"><strong>Moon:</strong> ' + esc(p.Moonrise) + ' / ' + esc(p.Moonset) + '</div></div></div>' +
                    '  <div class="col-sm-6 col-md-4"><div class="panchang-metric-tile"><div class="panchang-metric-label">Hindu Calendar &amp; Signs</div><div class="small"><strong>Maas:</strong> ' + esc(p.PurnimantaMaas) + ' (P) / ' + esc(p.AmantaMaas) + ' (A)</div><div class="small text-muted">Vikram ' + esc(p.VikramSamvat) + ' &bull; Shaka ' + esc(p.ShakaSamvat) + '</div><div class="small text-muted">Moon: ' + esc(p.MoonSign) + ' &bull; Sun: ' + esc(p.SunSign) + '</div></div></div>' +
                    '</div>' +
                    '<div class="row g-2 mb-3">' +
                    '  <div class="col-6 col-md-3"><div class="p-2 rounded border h-100" data-slot-start="' + p.AbhijitMuhurta.StartHour + '" data-slot-end="' + p.AbhijitMuhurta.EndHour + '"><div class="d-flex justify-content-between"><span class="small fw-semibold text-success">Abhijit</span><span class="badge bg-danger live-now-badge d-none" style="font-size:0.62rem;">NOW</span></div><div class="small">' + esc(p.AbhijitMuhurta.StartText) + ' – ' + esc(p.AbhijitMuhurta.EndText) + '</div></div></div>' +
                    '  <div class="col-6 col-md-3"><div class="p-2 rounded border h-100" data-slot-start="' + p.RahuKaal.StartHour + '" data-slot-end="' + p.RahuKaal.EndHour + '"><div class="d-flex justify-content-between"><span class="small fw-semibold text-danger">Rahu Kaal</span><span class="badge bg-danger live-now-badge d-none" style="font-size:0.62rem;">NOW</span></div><div class="small">' + esc(p.RahuKaal.StartText) + ' – ' + esc(p.RahuKaal.EndText) + '</div></div></div>' +
                    '  <div class="col-6 col-md-3"><div class="p-2 rounded border h-100" data-slot-start="' + p.GulikaKaal.StartHour + '" data-slot-end="' + p.GulikaKaal.EndHour + '"><div class="d-flex justify-content-between"><span class="small fw-semibold text-warning">Gulika Kaal</span><span class="badge bg-danger live-now-badge d-none" style="font-size:0.62rem;">NOW</span></div><div class="small">' + esc(p.GulikaKaal.StartText) + ' – ' + esc(p.GulikaKaal.EndText) + '</div></div></div>' +
                    '  <div class="col-6 col-md-3"><div class="p-2 rounded border h-100" data-slot-start="' + p.Yamaganda.StartHour + '" data-slot-end="' + p.Yamaganda.EndHour + '"><div class="d-flex justify-content-between"><span class="small fw-semibold text-secondary">Yamaganda</span><span class="badge bg-danger live-now-badge d-none" style="font-size:0.62rem;">NOW</span></div><div class="small">' + esc(p.Yamaganda.StartText) + ' – ' + esc(p.Yamaganda.EndText) + '</div></div></div>' +
                    '</div>' +
                    '<ul class="nav nav-pills nav-sm mb-2" role="tablist">' +
                    '  <li class="nav-item"><button class="nav-link active py-1 px-3 small" data-bs-toggle="tab" data-bs-target="#dayChogTab" type="button">Day Choghadiya</button></li>' +
                    '  <li class="nav-item"><button class="nav-link py-1 px-3 small" data-bs-toggle="tab" data-bs-target="#nightChogTab" type="button">Night Choghadiya</button></li>' +
                    '</ul>' +
                    '<div class="tab-content">' +
                    '  <div class="tab-pane fade show active" id="dayChogTab">' + renderChoghadiyaGrid(p.DayChoghadiya) + '</div>' +
                    '  <div class="tab-pane fade" id="nightChogTab">' + renderChoghadiyaGrid(p.NightChoghadiya) + '</div>' +
                    '</div>';

                if (window.NirmalaPortal && typeof window.NirmalaPortal.highlightLiveSlots === 'function') {
                    window.NirmalaPortal.highlightLiveSlots();
                }
            })
            .catch(function () { bodyEl.style.opacity = '1'; });
    }

    window.reloadPortalPanchang = reloadPanchang;

    document.addEventListener('DOMContentLoaded', function () {
        initMantraWidget();
        var dateEl = document.getElementById('homePanchangDate');
        if (dateEl) dateEl.addEventListener('change', reloadPanchang);
    });
})();
