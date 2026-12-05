/* ============================================================
   Nirmala Astrology Portal Shell Controller
   - Light / Dark Theme Toggle (persisted in localStorage)
   - Collapsible Left Sidebar (Expanded <-> Icon-only + Tooltips)
   - Mobile Off-Canvas Drawer
   - Global Location Picker (Atlas Search + Quick Cities + GPS)
   - Live Clock Highlighting for Panchang & Choghadiya
   - Guest Trial One-Click Activation
   ============================================================ */
(function () {
    'use strict';

    var THEME_KEY = 'nirmala_theme';
    var SIDEBAR_KEY = 'nirmala_sidebar_collapsed';
    var tooltips = [];

    function setTheme(theme) {
        var t = theme === 'dark' ? 'dark' : 'light';
        document.documentElement.setAttribute('data-theme', t);
        try { localStorage.setItem(THEME_KEY, t); } catch (e) { }
        var icon = document.getElementById('themeToggleIcon');
        var btn = document.getElementById('themeToggleBtn');
        if (icon) {
            icon.className = t === 'dark' ? 'bi bi-sun-fill' : 'bi bi-moon-stars-fill';
        }
        if (btn) {
            btn.title = t === 'dark' ? 'Switch to Light Mode' : 'Switch to Dark Mode';
        }
    }

    function initTheme() {
        var saved = 'light';
        try { saved = localStorage.getItem(THEME_KEY) || 'light'; } catch (e) { }
        setTheme(saved);
        var btn = document.getElementById('themeToggleBtn');
        if (btn) {
            btn.addEventListener('click', function () {
                var cur = document.documentElement.getAttribute('data-theme') || 'light';
                setTheme(cur === 'dark' ? 'light' : 'dark');
            });
        }
    }

    function disposeTooltips() {
        tooltips.forEach(function (t) { try { t.dispose(); } catch (e) { } });
        tooltips = [];
    }

    function refreshSidebarTooltips() {
        disposeTooltips();
        var shell = document.getElementById('portalShell');
        if (!shell || !shell.classList.contains('sidebar-collapsed')) return;
        if (typeof bootstrap === 'undefined' || !bootstrap.Tooltip) return;
        document.querySelectorAll('#portalSidebar .portal-nav-link[data-bs-title]').forEach(function (el) {
            tooltips.push(new bootstrap.Tooltip(el, { placement: 'right', trigger: 'hover focus', container: 'body' }));
        });
    }

    function initSidebar() {
        var shell = document.getElementById('portalShell');
        var toggleBtn = document.getElementById('sidebarToggleBtn');
        var mobileBtn = document.getElementById('mobileSidebarBtn');
        var backdrop = document.getElementById('sidebarBackdrop');
        if (!shell) return;

        var isDesktop = window.innerWidth >= 992;
        var savedCollapsed = false;
        try { savedCollapsed = localStorage.getItem(SIDEBAR_KEY) === '1'; } catch (e) { }
        if (isDesktop && savedCollapsed) {
            shell.classList.add('sidebar-collapsed');
            refreshSidebarTooltips();
        }

        if (toggleBtn) {
            toggleBtn.addEventListener('click', function () {
                if (window.innerWidth < 992) {
                    shell.classList.toggle('sidebar-mobile-open');
                } else {
                    shell.classList.toggle('sidebar-collapsed');
                    var collapsed = shell.classList.contains('sidebar-collapsed');
                    try { localStorage.setItem(SIDEBAR_KEY, collapsed ? '1' : '0'); } catch (e) { }
                    refreshSidebarTooltips();
                }
            });
        }
        if (mobileBtn) {
            mobileBtn.addEventListener('click', function () {
                shell.classList.toggle('sidebar-mobile-open');
            });
        }
        if (backdrop) {
            backdrop.addEventListener('click', function () {
                shell.classList.remove('sidebar-mobile-open');
            });
        }
    }

    function saveGlobalLocation(payload) {
        fetch('/api/v1/location', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(payload)
        })
            .then(function (r) { return r.json(); })
            .then(function (res) {
                if (res && res.success) {
                    var label = document.getElementById('globalLocationLabel');
                    if (label) label.textContent = res.placeName || payload.placeName;
                    var modalEl = document.getElementById('globalLocationModal');
                    if (modalEl && typeof bootstrap !== 'undefined') {
                        var inst = bootstrap.Modal.getInstance(modalEl);
                        if (inst) inst.hide();
                    }
                    window.dispatchEvent(new CustomEvent('nirmala:locationChanged', { detail: res }));
                    if (typeof window.reloadPortalPanchang === 'function') {
                        window.reloadPortalPanchang();
                    } else {
                        try {
                            var url = new URL(window.location.href);
                            url.searchParams.delete('lat');
                            url.searchParams.delete('lon');
                            url.searchParams.delete('tz');
                            url.searchParams.delete('place');
                            window.location.href = url.toString();
                        } catch (e) {
                            window.location.reload();
                        }
                    }
                }
            })
            .catch(function () { });
    }

    function initLocationPicker() {
        var searchInput = document.getElementById('globalPlaceSearch');
        var resultsBox = document.getElementById('globalPlaceResults');
        var gpsBtn = document.getElementById('useMyLocationBtn');
        var timer = null;

        var quickBox = document.getElementById('globalQuickCities');
        if (quickBox) {
            fetch('/Home/PopularPlaces')
                .then(function (r) { return r.json(); })
                .then(function (items) {
                    var list = Array.isArray(items) ? items : [];
                    if (!list.length) {
                        quickBox.innerHTML = '<span class="small text-muted">No cities in atlas. Import tbl_place / 03_places_from_access.sql.</span>';
                        return;
                    }
                    quickBox.innerHTML = list.map(function (p) {
                        var id = p.placeId || p.PlaceID || 0;
                        var name = p.placeName || p.PlaceName || '';
                        var lat = p.latitude || p.Latitude || 0;
                        var lon = p.longitude || p.Longitude || 0;
                        var tz = p.timezone || p.timeZone || p.TimeZone || '5.30';
                        return '<button type="button" class="btn btn-sm btn-outline-secondary quick-city-btn" ' +
                            'data-id="' + id + '" data-name="' + String(name).replace(/"/g, '&quot;') +
                            '" data-lat="' + lat + '" data-lon="' + lon + '" data-tz="' + tz + '">' + name + '</button>';
                    }).join('');
                    quickBox.querySelectorAll('.quick-city-btn').forEach(function (btn) {
                        btn.addEventListener('click', function () {
                            saveGlobalLocation({
                                placeId: parseInt(btn.getAttribute('data-id') || '0', 10),
                                placeName: btn.getAttribute('data-name'),
                                lat: parseFloat(btn.getAttribute('data-lat')),
                                lon: parseFloat(btn.getAttribute('data-lon')),
                                tz: parseFloat(btn.getAttribute('data-tz') || '5.5')
                            });
                        });
                    });
                })
                .catch(function () {
                    quickBox.innerHTML = '<span class="small text-danger">Could not load cities from database.</span>';
                });
        }

        if (searchInput && resultsBox) {
            searchInput.addEventListener('input', function () {
                var q = (searchInput.value || '').trim();
                clearTimeout(timer);
                if (q.length < 2) {
                    resultsBox.innerHTML = '';
                    return;
                }
                timer = setTimeout(function () {
                    resultsBox.innerHTML = '<div class="list-group-item small text-muted"><i class="bi bi-hourglass-split me-1"></i>Searching cities...</div>';
                    fetch('/Home/SearchPlace?keyword=' + encodeURIComponent(q))
                        .then(function (r) { return r.json(); })
                        .then(function (items) {
                            var list = Array.isArray(items) ? items : (items && items.places ? items.places : []);
                            if (!list.length) {
                                resultsBox.innerHTML = '<div class="list-group-item small text-muted">No matching cities found.</div>';
                                return;
                            }
                            resultsBox.innerHTML = list.slice(0, 12).map(function (p) {
                                var id = p.PlaceID || p.placeId || p.id || 0;
                                var name = p.PlaceName || p.placeName || p.name || '';
                                var country = p.CountryName || p.countryName || '';
                                var lat = p.Latitude || p.latitude || 28.6139;
                                var lon = p.Longitude || p.longitude || 77.2090;
                                var tz = p.timezone || p.timeZone || p.TimeZone || '5.30';
                                return '<button type="button" class="list-group-item list-group-item-action d-flex justify-content-between align-items-center global-place-opt" ' +
                                    'data-id="' + id + '" data-name="' + String(name).replace(/"/g, '&quot;') + '" data-lat="' + lat + '" data-lon="' + lon + '" data-tz="' + tz + '">' +
                                    '<span><strong>' + name + '</strong>' + (country ? ', <small class="text-muted">' + country + '</small>' : '') + '</span>' +
                                    '<span class="badge bg-light text-dark border">' + lat + ', ' + lon + '</span></button>';
                            }).join('');
                            resultsBox.querySelectorAll('.global-place-opt').forEach(function (opt) {
                                opt.addEventListener('click', function () {
                                    saveGlobalLocation({
                                        placeId: parseInt(opt.getAttribute('data-id') || '0', 10),
                                        placeName: opt.getAttribute('data-name'),
                                        lat: parseFloat(opt.getAttribute('data-lat')),
                                        lon: parseFloat(opt.getAttribute('data-lon')),
                                        tz: parseFloat(opt.getAttribute('data-tz') || '5.30')
                                    });
                                });
                            });
                        })
                        .catch(function () {
                            resultsBox.innerHTML = '<div class="list-group-item small text-danger">Unable to search right now. Try quick cities above.</div>';
                        });
                }, 250);
            });
        }

        if (gpsBtn) {
            gpsBtn.addEventListener('click', function () {
                if (!navigator.geolocation) {
                    alert('Geolocation is not supported by your browser.');
                    return;
                }
                gpsBtn.disabled = true;
                navigator.geolocation.getCurrentPosition(function (pos) {
                    gpsBtn.disabled = false;
                    var tzHours = -(new Date().getTimezoneOffset() / 60.0);
                    saveGlobalLocation({
                        placeId: 0,
                        placeName: 'My Location (' + pos.coords.latitude.toFixed(2) + ', ' + pos.coords.longitude.toFixed(2) + ')',
                        lat: pos.coords.latitude,
                        lon: pos.coords.longitude,
                        tz: tzHours
                    });
                }, function () {
                    gpsBtn.disabled = false;
                    alert('Could not detect GPS location. Please choose a city from the list.');
                });
            });
        }
    }

    function initGuestTrialButtons() {
        document.querySelectorAll('[data-start-guest-trial]').forEach(function (btn) {
            btn.addEventListener('click', function (e) {
                e.preventDefault();
                fetch('/api/v1/guest-trial', { method: 'POST' })
                    .then(function (r) { return r.json(); })
                    .then(function (res) {
                        if (res && res.success) {
                            window.location.reload();
                        }
                    })
                    .catch(function () { });
            });
        });
    }

    function highlightLiveSlots() {
        var now = new Date();
        var curHr = now.getHours() + (now.getMinutes() / 60.0);
        document.querySelectorAll('[data-slot-start][data-slot-end]').forEach(function (el) {
            var s = parseFloat(el.getAttribute('data-slot-start'));
            var e = parseFloat(el.getAttribute('data-slot-end'));
            var testHr = curHr;
            if (s >= 24 && curHr < 12) testHr = curHr + 24;
            var active = !isNaN(s) && !isNaN(e) && testHr >= s && testHr < e;
            el.classList.toggle('panchang-live-row', active);
            var badge = el.querySelector('.live-now-badge');
            if (badge) badge.classList.toggle('d-none', !active);
        });
    }

    window.NirmalaPortal = {
        setTheme: setTheme,
        highlightLiveSlots: highlightLiveSlots,
        saveGlobalLocation: saveGlobalLocation
    };

    document.addEventListener('DOMContentLoaded', function () {
        initTheme();
        initSidebar();
        initLocationPicker();
        initGuestTrialButtons();
        highlightLiveSlots();
        setInterval(highlightLiveSlots, 60000);
    });
})();
