/*
 * Kun.svg template binder + helpers for D-1 / varga / chalit / special-lagna charts.
 * Geometry stays in Content/Kun.svg; only existing IDs are populated.
 */
(function (root) {
    'use strict';

    var templatePromise;
    var PLANET_IDS = {
        sun: 's', surya: 's', sur: 's',
        moon: 'c', chandra: 'c', cha: 'c', mon: 'c',
        mars: 'm', mangal: 'm', mangla: 'm', mgl: 'm', mar: 'm',
        mercury: 'b', budha: 'b', budh: 'b', bud: 'b', mer: 'b',
        jupiter: 'g', guru: 'g', gur: 'g', jup: 'g',
        venus: 'sk', sukra: 'sk', shukra: 'sk', suk: 'sk', ven: 'sk',
        saturn: 'sn', sani: 'sn', shani: 'sn', san: 'sn', sat: 'sn',
        rahu: 'r', rah: 'r',
        ketu: 'k', ket: 'k'
    };
    var PLANET_LABELS = {
        s: 'SUR', c: 'CHA', m: 'MGL', b: 'BUD', g: 'GUR',
        sk: 'SUK', sn: 'SAN', r: 'RAH', k: 'KET'
    };

    function read(obj, lower, upper, fallback) {
        if (obj && obj[lower] !== undefined && obj[lower] !== null) return obj[lower];
        if (obj && obj[upper] !== undefined && obj[upper] !== null) return obj[upper];
        return fallback;
    }

    function normalizeName(value) {
        return String(value || '').toLowerCase().replace(/[^a-z]/g, '');
    }

    function planetPrefix(name) {
        return PLANET_IDS[normalizeName(name)] || null;
    }

    function findById(svg, id) {
        return svg.querySelector('[id="' + id + '"]') || null;
    }

    /** Kun.svg uses bare <text id="…"> nodes — set textContent directly. */
    function setExistingText(svg, id, value) {
        var node = findById(svg, id);
        if (!node) return false;
        var text = value == null ? '' : String(value);
        if (node.tagName && node.tagName.toLowerCase() === 'text') {
            while (node.firstChild) node.removeChild(node.firstChild);
            node.appendChild(svg.ownerDocument.createTextNode(text));
            return true;
        }
        var textNodes = node.getElementsByTagName('text');
        if (textNodes.length > 0) {
            textNodes[0].textContent = text;
            for (var i = 1; i < textNodes.length; i++) textNodes[i].textContent = '';
        } else {
            node.textContent = text;
        }
        return true;
    }

    function clearExistingText(svg, id) {
        setExistingText(svg, id, '');
    }

    function appendPlanetLabel(svg, id, label) {
        var node = findById(svg, id);
        if (!node) return;
        var cur = (node.textContent || '').trim();
        var next = cur ? (cur + ' ' + label) : label;
        setExistingText(svg, id, next);
    }

    function loadTemplate(templateUrl) {
        var url = templateUrl || '/Content/Kun.svg';
        if (!templatePromise || templatePromise._url !== url) {
            templatePromise = fetch(url, { cache: 'no-store' })
                .then(function (response) {
                    if (!response.ok) throw new Error('Kun.svg could not be loaded.');
                    return response.text();
                });
            templatePromise._url = url;
        }
        return templatePromise;
    }

    function normalizeSvgSize(svg) {
        // Force readable size regardless of host CSS / missing viewBox
        svg.setAttribute('viewBox', '0 0 400 400');
        svg.setAttribute('preserveAspectRatio', 'xMidYMid meet');
        svg.setAttribute('width', '100%');
        svg.setAttribute('height', '100%');
        svg.style.display = 'block';
        svg.style.maxWidth = '100%';
        svg.style.width = '100%';
        svg.style.height = 'auto';
        svg.style.aspectRatio = '1 / 1';
    }

    function bindTemplate(templateText, houses, positions) {
        var parser = new DOMParser();
        var documentNode = parser.parseFromString(templateText, 'image/svg+xml');
        var svg = documentNode.documentElement;
        if (!svg || svg.nodeName.toLowerCase() === 'parsererror' || svg.querySelector('parsererror')) {
            throw new Error('Kun.svg parse failed.');
        }
        normalizeSvgSize(svg);

        for (var house = 1; house <= 12; house++) {
            var houseData = houses && houses[house - 1] ? houses[house - 1] : {};
            var rashi = read(houseData, 'rashi', 'Rashi', '');
            setExistingText(svg, 'h' + house, rashi === '' ? '' : String(rashi));
        }

        var prefixes = ['s', 'c', 'm', 'b', 'g', 'sk', 'sn', 'r', 'k'];
        for (var p = 0; p < prefixes.length; p++) {
            for (var h = 1; h <= 12; h++) clearExistingText(svg, prefixes[p] + h);
        }
        clearExistingText(svg, 'LAG');

        (positions || []).forEach(function (planet) {
            var houseNo = Number(read(planet, 'house', 'House', 0));
            if (houseNo < 1 || houseNo > 12) return;
            var prefix = planetPrefix(read(planet, 'name', 'Name', ''));
            if (!prefix) return;
            // Stack multiple grahas in the same bhava (VB6 style: SUK SUR KET)
            appendPlanetLabel(svg, prefix + houseNo, PLANET_LABELS[prefix]);
        });

        return new XMLSerializer().serializeToString(svg);
    }

    function housesFromLagnaSign(lagnaSign) {
        var lag = Number(lagnaSign) || 1;
        if (lag < 1 || lag > 12) lag = 1;
        var houses = [];
        for (var h = 1; h <= 12; h++) {
            houses.push({ houseNumber: h, rashi: ((lag - 1 + h - 1) % 12) + 1 });
        }
        return houses;
    }

    function positionsFromSignPlanets(planets, lagnaSign) {
        var lag = Number(lagnaSign) || 1;
        if (lag < 1 || lag > 12) lag = 1;
        var out = [];
        (planets || []).forEach(function (p) {
            var name = p.planetName || p.name || p.code || '';
            if (/lagna|asc|^lag$/i.test(String(name))) return;
            var sign = Number(p.sign || p.rashi || 0);
            var house = Number(p.houseFromLagna || p.house || p.chalitHouse || 0);
            if ((!house || house < 1) && sign >= 1 && sign <= 12) {
                house = ((sign - lag + 12) % 12) + 1;
            }
            if (house >= 1 && house <= 12) out.push({ name: name, house: house });
        });
        return out;
    }

    root.generateKundliSVG = function (houses, options) {
        options = options || {};
        return loadTemplate(options.templateUrl).then(function (templateText) {
            return bindTemplate(templateText, houses || [], options.planetPositions || []);
        });
    };

    // South Indian fixed-sign 4x4 grid coordinates (1=Aries..12=Pisces)
    var SOUTH_SIGN_CELLS = {
        12: [0, 0], 1: [1, 0], 2: [2, 0], 3: [3, 0],
        11: [0, 1],                       4: [3, 1],
        10: [0, 2],                       5: [3, 2],
        9:  [0, 3], 8: [1, 3], 7: [2, 3], 6: [3, 3]
    };
    var RASHI_SHORT = ['', 'Ar', 'Ta', 'Ge', 'Cn', 'Le', 'Vi', 'Li', 'Sc', 'Sg', 'Cp', 'Aq', 'Pi'];

    root.generateSouthIndianSVG = function (lagnaSign, planets, title) {
        var bySign = {};
        for (var s = 1; s <= 12; s++) bySign[s] = [];
        var lag = parseInt(lagnaSign, 10) || 1;
        if (lag >= 1 && lag <= 12) bySign[lag].push('Asc');
        (planets || []).forEach(function (p) {
            var name = p && (p.shortName || p.name || p.label) ? String(p.shortName || p.name || p.label).trim() : '';
            if (!name || name.toLowerCase() === 'asc' || name.toLowerCase() === 'lagna') return;
            var sign = p.signNumber || p.rashiNumber || p.sign || 0;
            if ((!sign || sign < 1 || sign > 12) && p.house) {
                sign = ((lag + parseInt(p.house, 10) - 2) % 12) + 1;
            }
            if (sign >= 1 && sign <= 12) bySign[sign].push(name.substring(0, 3));
        });

        var size = 360, cell = 90;
        var svg = '<svg viewBox="0 0 360 360" xmlns="http://www.w3.org/2000/svg" style="width:100%;height:auto;max-width:360px;">';
        svg += '<rect x="2" y="2" width="356" height="356" fill="var(--surface-soft,#FFF8E7)" stroke="var(--primary,#C62828)" stroke-width="2.5" rx="6"/>';
        for (var signNo = 1; signNo <= 12; signNo++) {
            var pos = SOUTH_SIGN_CELLS[signNo];
            var x = pos[0] * cell, y = pos[1] * cell;
            svg += '<rect x="' + x + '" y="' + y + '" width="' + cell + '" height="' + cell + '" fill="none" stroke="var(--primary,#C62828)" stroke-width="1.2"/>';
            if (signNo === lag) {
                svg += '<line x1="' + x + '" y1="' + (y + 18) + '" x2="' + (x + 18) + '" y2="' + y + '" stroke="var(--primary,#C62828)" stroke-width="1.6"/>';
            }
            svg += '<text x="' + (x + 6) + '" y="' + (y + 15) + '" font-size="10" fill="var(--muted,#765F60)" font-weight="600">' + RASHI_SHORT[signNo] + '</text>';
            var items = bySign[signNo];
            for (var k = 0; k < items.length; k++) {
                var col = k % 2, row = Math.floor(k / 2);
                svg += '<text x="' + (x + 12 + col * 38) + '" y="' + (y + 36 + row * 16) + '" font-size="11.5" font-weight="700" fill="' + (items[k] === 'Asc' ? '#C62828' : 'var(--maroon,#5B151B)') + '">' + items[k] + '</text>';
            }
        }
        svg += '<text x="180" y="172" text-anchor="middle" font-size="13" font-weight="700" fill="var(--maroon,#5B151B)">' + (title || 'South Indian') + '</text>';
        svg += '<text x="180" y="192" text-anchor="middle" font-size="10" fill="var(--muted,#765F60)">Rashi Fixed Chart</text>';
        svg += '</svg>';
        return svg;
    };

    // Exact 12-house North Indian Diamond geometry in 360x360 viewBox
    // House 1 = Top center diamond, counter-clockwise to House 12
    var NORTH_HOUSE_CENTERS = {
        1:  { x: 180, y: 88,  rx: 180, ry: 158 },
        2:  { x: 92,  y: 42,  rx: 92,  ry: 78  },
        3:  { x: 40,  y: 92,  rx: 76,  ry: 92  },
        4:  { x: 92,  y: 180, rx: 156, ry: 184 },
        5:  { x: 40,  y: 268, rx: 76,  ry: 272 },
        6:  { x: 92,  y: 318, rx: 92,  ry: 288 },
        7:  { x: 180, y: 272, rx: 180, ry: 210 },
        8:  { x: 268, y: 318, rx: 268, ry: 288 },
        9:  { x: 320, y: 268, rx: 284, ry: 272 },
        10: { x: 268, y: 180, rx: 204, ry: 184 },
        11: { x: 320, y: 92,  rx: 284, ry: 92  },
        12: { x: 268, y: 42,  rx: 268, ry: 78  }
    };

    root.generateNorthIndianSVG = function (lagnaSign, planets, title) {
        var lag = parseInt(lagnaSign, 10) || 1;
        var houses = housesFromLagnaSign(lag);
        var positions = positionsFromSignPlanets(planets, lag);
        var byHouse = {};
        for (var h = 1; h <= 12; h++) byHouse[h] = [];
        positions.forEach(function (p) {
            if (p && p.house >= 1 && p.house <= 12) {
                var lbl = String(p.name || '').trim();
                if (lbl) byHouse[p.house].push(lbl.substring(0, 3));
            }
        });

        var svg = '<svg viewBox="0 0 360 360" xmlns="http://www.w3.org/2000/svg" class="ni-diamond-svg" style="width:100%;height:auto;max-width:380px;display:block;margin:0 auto;">';
        // Background & Outer Border
        svg += '<rect x="4" y="4" width="352" height="352" rx="6" fill="var(--surface-soft,#FFF8E7)" stroke="var(--primary,#C62828)" stroke-width="2.4"/>';
        // Diagonals
        svg += '<line x1="4" y1="4" x2="356" y2="356" stroke="var(--primary,#C62828)" stroke-width="1.5"/>';
        svg += '<line x1="356" y1="4" x2="4" y2="356" stroke="var(--primary,#C62828)" stroke-width="1.5"/>';
        // Inner Diamond (Midpoints of outer edges)
        svg += '<polygon points="180,4 356,180 180,356 4,180" fill="none" stroke="var(--primary,#C62828)" stroke-width="1.8"/>';
        // Subtle inner accent border
        svg += '<rect x="8" y="8" width="344" height="344" rx="4" fill="none" stroke="var(--gold-dark,#9A7400)" stroke-width="0.6" opacity="0.5"/>';

        for (var houseNo = 1; houseNo <= 12; houseNo++) {
            var c = NORTH_HOUSE_CENTERS[houseNo];
            var signNum = ((lag + houseNo - 2) % 12) + 1;
            // Rashi number
            svg += '<text x="' + c.rx + '" y="' + c.ry + '" text-anchor="middle" font-size="11" font-weight="700" fill="var(--primary,#C62828)" opacity="0.88">' + signNum + '</text>';
            // Planets in this house
            var list = byHouse[houseNo];
            if (houseNo === 1 && list.indexOf('Asc') === -1 && list.indexOf('Lag') === -1) {
                list = ['Asc'].concat(list);
            }
            if (list.length > 0) {
                var perRow = (houseNo === 1 || houseNo === 4 || houseNo === 7 || houseNo === 10) ? 3 : 2;
                var rows = Math.ceil(list.length / perRow);
                var startY = c.y - ((rows - 1) * 8);
                for (var idx = 0; idx < list.length; idx++) {
                    var rIdx = Math.floor(idx / perRow);
                    var cIdx = idx % perRow;
                    var itemsInThisRow = Math.min(perRow, list.length - rIdx * perRow);
                    var offsetX = (cIdx - (itemsInThisRow - 1) / 2) * 28;
                    var px = c.x + offsetX;
                    var py = startY + rIdx * 16;
                    var isAsc = list[idx].toLowerCase() === 'asc' || list[idx].toLowerCase() === 'lag';
                    svg += '<text x="' + px.toFixed(1) + '" y="' + py.toFixed(1) + '" text-anchor="middle" font-size="11.5" font-weight="700" fill="' + (isAsc ? '#C62828' : 'var(--maroon,#5B151B)') + '">' + list[idx] + '</text>';
                }
            }
        }
        svg += '</svg>';
        return svg;
    };

    root.renderNorthIndianChart = function (hostEl, title, lagnaSign, planets, options) {
        if (typeof hostEl === 'string') hostEl = document.getElementById(hostEl);
        if (!hostEl) return Promise.resolve();
        var northSvg = root.generateNorthIndianSVG(lagnaSign, planets, title);
        var southSvg = root.generateSouthIndianSVG(lagnaSign, planets, title);
        hostEl.innerHTML =
            '<div class="ni-chart-card">' +
            '<div class="d-flex justify-content-between align-items-center mb-2">' +
            '<div class="ni-chart-title mb-0 fw-bold">' + (title || 'Lagna Chart (D1)') + '</div>' +
            '<div class="btn-group btn-group-sm chart-style-toggle" role="group">' +
            '<button type="button" class="btn btn-outline-danger py-0 px-2 active" data-style="north">North Indian</button>' +
            '<button type="button" class="btn btn-outline-danger py-0 px-2" data-style="south">South Indian</button>' +
            '</div></div>' +
            '<div class="ni-chart-svg chart-north-pane">' + northSvg + '</div>' +
            '<div class="ni-chart-svg chart-south-pane d-none">' + southSvg + '</div></div>';

        var toggle = hostEl.querySelector('.chart-style-toggle');
        if (toggle) {
            toggle.querySelectorAll('button').forEach(function (btn) {
                btn.addEventListener('click', function () {
                    var isSouth = btn.getAttribute('data-style') === 'south';
                    toggle.querySelectorAll('button').forEach(function (b) { b.classList.remove('active'); });
                    btn.classList.add('active');
                    hostEl.querySelector('.chart-north-pane').classList.toggle('d-none', isSouth);
                    hostEl.querySelector('.chart-south-pane').classList.toggle('d-none', !isSouth);
                });
            });
        }
        return Promise.resolve(northSvg);
    };

    root.kundliChartHelpers = {
        housesFromLagnaSign: housesFromLagnaSign,
        positionsFromSignPlanets: positionsFromSignPlanets
    };
}(window));
