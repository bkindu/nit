/**
 * WYSIWYG Kundli PDF export (Option B: svg→PNG → html2canvas → jsPDF).
 * Produces exactly 2 A4 portrait pages matching the on-screen report.
 * Requires: html2canvas, jspdf (window.jspdf.jsPDF).
 */
(function (root) {
    'use strict';

    var A4_MM = { w: 210, h: 297 };
    var CAPTURE_SCALE = 3; // ~288–300 DPI equivalent for screen CSS px

    function $(sel, ctx) {
        return (ctx || document).querySelector(sel);
    }

    function textOf(sel) {
        var el = $(sel);
        return el ? (el.textContent || '').trim() : '-';
    }

    function showStatus(msg) {
        var el = $('#pdfExportStatus');
        if (el) el.textContent = msg || '';
    }

    function showSpinnerSafe(msg) {
        if (typeof showSpinner === 'function') showSpinner(msg || 'Exporting PDF…');
    }

    function hideSpinnerSafe() {
        if (typeof hideSpinner === 'function') hideSpinner();
    }

    /**
     * Rasterize an SVG element to a PNG data URL at high DPI (square).
     */
    function svgElementToPngDataUrl(svgEl, pixelSize) {
        return new Promise(function (resolve, reject) {
            if (!svgEl) {
                reject(new Error('SVG chart not found'));
                return;
            }
            pixelSize = pixelSize || 1200;
            var clone = svgEl.cloneNode(true);
            clone.setAttribute('xmlns', 'http://www.w3.org/2000/svg');
            clone.setAttribute('viewBox', clone.getAttribute('viewBox') || '0 0 400 400');
            clone.setAttribute('preserveAspectRatio', 'xMidYMid meet');
            clone.setAttribute('width', String(pixelSize));
            clone.setAttribute('height', String(pixelSize));

            var serializer = new XMLSerializer();
            var svgText = serializer.serializeToString(clone);
            if (svgText.indexOf('xmlns') === -1) {
                svgText = svgText.replace('<svg', '<svg xmlns="http://www.w3.org/2000/svg"');
            }
            var blob = new Blob([svgText], { type: 'image/svg+xml;charset=utf-8' });
            var url = URL.createObjectURL(blob);
            var img = new Image();
            img.onload = function () {
                try {
                    var canvas = document.createElement('canvas');
                    canvas.width = pixelSize;
                    canvas.height = pixelSize;
                    var ctx = canvas.getContext('2d');
                    ctx.fillStyle = '#FFFEF5';
                    ctx.fillRect(0, 0, pixelSize, pixelSize);
                    ctx.drawImage(img, 0, 0, pixelSize, pixelSize);
                    URL.revokeObjectURL(url);
                    resolve(canvas.toDataURL('image/png'));
                } catch (err) {
                    URL.revokeObjectURL(url);
                    reject(err);
                }
            };
            img.onerror = function () {
                URL.revokeObjectURL(url);
                reject(new Error('SVG→PNG conversion failed'));
            };
            img.src = url;
        });
    }

    function cloneTableHtml(sourceSelector, className) {
        var src = $(sourceSelector);
        if (!src) return '';
        var clone = src.cloneNode(true);
        clone.className = 'kundli-pdf-table' + (className ? ' ' + className : '');
        clone.removeAttribute('id');
        // Strip Bootstrap dark theme classes so print CSS wins
        clone.classList.remove('table', 'table-dark', 'table-bordered', 'table-sm');
        return clone.outerHTML;
    }

    function kvTable(rows) {
        var html = '<table class="kundli-pdf-table"><tbody>';
        for (var i = 0; i < rows.length; i += 2) {
            var a = rows[i];
            var b = rows[i + 1];
            html += '<tr>';
            html += '<th>' + escapeHtml(a[0]) + '</th><td>' + escapeHtml(a[1]) + '</td>';
            if (b) {
                html += '<th>' + escapeHtml(b[0]) + '</th><td>' + escapeHtml(b[1]) + '</td>';
            } else {
                html += '<th></th><td></td>';
            }
            html += '</tr>';
        }
        html += '</tbody></table>';
        return html;
    }

    function escapeHtml(s) {
        return String(s == null ? '' : s)
            .replace(/&/g, '&amp;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;')
            .replace(/"/g, '&quot;');
    }

    /**
     * Fit page inner content into 297mm by scaling down if needed.
     */
    function fitPageContent(pageEl) {
        var inner = pageEl.querySelector('.kundli-pdf-page-inner');
        if (!inner) return;
        inner.style.transform = 'none';
        // Force layout in mm → CSS px
        var avail = inner.clientHeight;
        var need = inner.scrollHeight;
        if (need > avail && avail > 0) {
            var scale = Math.max(0.72, Math.min(1, avail / need));
            inner.style.transform = 'scale(' + scale.toFixed(4) + ')';
            inner.style.width = (100 / scale).toFixed(2) + '%';
        }
    }

    function ensureRoot() {
        var root = $('#kundliWysiwygRoot');
        if (!root) {
            root = document.createElement('div');
            root.id = 'kundliWysiwygRoot';
            root.setAttribute('aria-hidden', 'true');
            document.body.appendChild(root);
        }
        return root;
    }

    function buildDocument(chartPngDataUrl) {
        var root = ensureRoot();
        var name = textOf('#otpReportName') || textOf('#kundliPersonInfo strong') || 'Native';
        var page1 =
            '<div class="kundli-pdf-page" data-page="1">' +
            '  <div class="kundli-pdf-page-inner">' +
            '    <div class="kundli-pdf-title">HOROSCOPE / JANAM PATRI</div>' +
            '    <div class="kundli-pdf-subtitle">' + escapeHtml(name) + '</div>' +
            '    <div class="kundli-pdf-meta">' + escapeHtml(textOf('#kundliPersonInfo').replace(/\s+/g, ' ')) + '</div>' +
            '    <div class="kundli-pdf-section">BIRTH DATA</div>' +
            kvTable([
                ['DATE OF BIRTH', textOf('#otpDob')],
                ['BIRTH TIME', textOf('#otpTime')],
                ['DAY (Eng)', textOf('#otpDay')],
                ['BIRTH PLACE', textOf('#otpPlace')],
                ['LONGITUDE', textOf('#otpLongitude')],
                ['LATITUDE', textOf('#otpLatitude')]
            ]) +
            '    <div class="kundli-pdf-section">PANCHANG (SUMMARY)</div>' +
            kvTable([
                ['TITHI', textOf('#otpTithi')],
                ['SUN RISE', textOf('#otpSunrise')],
                ['NAKSHATRA', textOf('#otpNakshatra')],
                ['SUN SET', textOf('#otpSunset')],
                ['YOGA', textOf('#otpYoga')],
                ['KARAN', textOf('#otpKaran')],
                ['AYANAMSA', textOf('#otpAyanamsa')],
                ['SIDEREAL TIME', textOf('#otpSidereal')]
            ]) +
            '    <div class="kundli-pdf-section">JANAM LAGAN KUNDALI</div>' +
            '    <div class="kundli-pdf-chart-wrap">' +
            (chartPngDataUrl
                ? '<img src="' + chartPngDataUrl + '" alt="Kundli chart" width="1180" height="1180" />'
                : '<div>Chart unavailable</div>') +
            '    </div>' +
            '  </div>' +
            '  <div class="kundli-pdf-page-label">Page 1 / 2</div>' +
            '</div>';

        var planetTable = cloneTableHtml('#otpPlanetTable', 'planets');
        if (!planetTable) planetTable = cloneTableHtml('#detailPlanetTable', 'planets');

        var page2 =
            '<div class="kundli-pdf-page" data-page="2">' +
            '  <div class="kundli-pdf-page-inner">' +
            '    <div class="kundli-pdf-title">DETAILED HOROSCOPE — PLANETARY DETAILS</div>' +
            '    <div class="kundli-pdf-subtitle">' + escapeHtml(name) + ' · Page 2</div>' +
            '    <div class="kundli-pdf-section">NIRAYANA GRAHA SPASTA</div>' +
            (planetTable || '<p>No planetary table available.</p>') +
            '    <div class="kundli-pdf-section">KEY DETAILS</div>' +
            kvTable([
                ['Birth Rashi', textOf('#detailBirthRashi')],
                ['Sun Sign', textOf('#detailSunSign')],
                ['Janma Nakshatra', textOf('#detailNakshatra')],
                ['Gandmool', textOf('#detailGandmool')],
                ['Paya', textOf('#detailPaya')],
                ['Manglik', textOf('#detailManglik')]
            ]) +
            '    <div class="kundli-pdf-section">CALENDARICAL TERMS</div>' +
            kvTable([
                ['SAMVATSAR', textOf('#otpSamvatsar')],
                ['VIKRAMI SAMVAT', textOf('#otpVikrami')],
                ['SAKA SAMVAT', textOf('#otpSaka')],
                ['AYAN', textOf('#otpAyan')],
                ['GOLA', textOf('#otpGola')],
                ['RITU', textOf('#otpRitu')],
                ['SAUR MAAS', textOf('#otpSaurMaas')],
                ['PAKSHA', textOf('#otpPaksha')]
            ]) +
            '  </div>' +
            '  <div class="kundli-pdf-page-label">Page 2 / 2</div>' +
            '</div>';

        root.innerHTML = page1 + page2;
        var pages = root.querySelectorAll('.kundli-pdf-page');
        for (var i = 0; i < pages.length; i++) fitPageContent(pages[i]);
        return root;
    }

    function waitForImages(root) {
        var imgs = root.querySelectorAll('img');
        var tasks = [];
        for (var i = 0; i < imgs.length; i++) {
            (function (img) {
                if (img.complete) return;
                tasks.push(new Promise(function (res) {
                    img.onload = res;
                    img.onerror = res;
                }));
            })(imgs[i]);
        }
        return Promise.all(tasks);
    }

    function capturePage(pageEl) {
        return window.html2canvas(pageEl, {
            scale: CAPTURE_SCALE,
            useCORS: true,
            allowTaint: true,
            backgroundColor: '#FFFEF5',
            logging: false,
            imageTimeout: 15000,
            width: pageEl.offsetWidth,
            height: pageEl.offsetHeight,
            windowWidth: pageEl.offsetWidth,
            windowHeight: pageEl.offsetHeight
        }).then(function (canvas) {
            return canvas.toDataURL('image/png', 1.0);
        });
    }

    /**
     * Main entry: build 2-page WYSIWYG PDF and download.
     */
    function exportWysiwygPdf(options) {
        options = options || {};
        if (typeof window.html2canvas !== 'function') {
            alert('html2canvas is not loaded. Cannot export PDF.');
            return Promise.reject(new Error('html2canvas missing'));
        }
        var JsPDF = window.jspdf && window.jspdf.jsPDF;
        if (!JsPDF) {
            alert('jsPDF is not loaded. Cannot export PDF.');
            return Promise.reject(new Error('jsPDF missing'));
        }

        showSpinnerSafe('Preparing WYSIWYG PDF…');
        showStatus('Rasterizing Kundli chart at high resolution…');

        var svgEl = $('#kundliChart svg');
        return svgElementToPngDataUrl(svgEl, 1200)
            .catch(function () { return null; })
            .then(function (png) {
                showStatus('Building 2-page A4 layout…');
                var docRoot = buildDocument(png);
                docRoot.classList.add('is-capturing');
                return waitForImages(docRoot).then(function () {
                    return new Promise(function (r) { setTimeout(r, 120); }).then(function () {
                        // Fit after on-screen layout so clientHeight is real
                        var pagesFit = docRoot.querySelectorAll('.kundli-pdf-page');
                        for (var i = 0; i < pagesFit.length; i++) fitPageContent(pagesFit[i]);
                        return docRoot;
                    });
                });
            })
            .then(function (docRoot) {
                var pages = docRoot.querySelectorAll('.kundli-pdf-page');
                if (pages.length !== 2) throw new Error('Expected exactly 2 PDF pages');
                showStatus('Capturing page 1 of 2…');
                return capturePage(pages[0]).then(function (p1) {
                    showStatus('Capturing page 2 of 2…');
                    return capturePage(pages[1]).then(function (p2) {
                        return { p1: p1, p2: p2, docRoot: docRoot };
                    });
                });
            })
            .then(function (pack) {
                showStatus('Writing PDF…');
                var pdf = new JsPDF({ orientation: 'portrait', unit: 'mm', format: 'a4', compress: true });
                pdf.addImage(pack.p1, 'PNG', 0, 0, A4_MM.w, A4_MM.h, undefined, 'FAST');
                pdf.addPage();
                pdf.addImage(pack.p2, 'PNG', 0, 0, A4_MM.w, A4_MM.h, undefined, 'FAST');

                var name = (textOf('#otpReportName') || 'Kundli').replace(/[^\w\-]+/g, '_');
                var fileName = 'NirmalaAstrology_' + name + '_' + new Date().toISOString().slice(0, 10) + '.pdf';
                pdf.save(fileName);

                pack.docRoot.classList.remove('is-capturing');
                pack.docRoot.innerHTML = '';
                showStatus('PDF exported (2 × A4). Chart preserved at high resolution.');
                hideSpinnerSafe();
                return fileName;
            })
            .catch(function (err) {
                var rootEl = $('#kundliWysiwygRoot');
                if (rootEl) {
                    rootEl.classList.remove('is-capturing');
                    rootEl.innerHTML = '';
                }
                hideSpinnerSafe();
                showStatus('Export failed. See troubleshooting in Docs/KUNDLI_PDF_WYSIWYG.md');
                console.error('[KundliPdfExport]', err);
                alert('PDF export failed: ' + (err && err.message ? err.message : err));
                throw err;
            });
    }

    function printWysiwyg() {
        var svgEl = $('#kundliChart svg');
        showStatus('Preparing print layout…');
        return svgElementToPngDataUrl(svgEl, 1200)
            .catch(function () { return null; })
            .then(function (png) {
                var docRoot = buildDocument(png);
                return waitForImages(docRoot).then(function () {
                    return new Promise(function (r) { setTimeout(r, 150); });
                }).then(function () {
                    window.print();
                    // Keep markup briefly so print preview can paint; clear after.
                    setTimeout(function () {
                        docRoot.innerHTML = '';
                        showStatus('Print dialog closed — layout cleared.');
                    }, 1000);
                });
            });
    }

    root.KundliPdfExport = {
        exportWysiwygPdf: exportWysiwygPdf,
        printWysiwyg: printWysiwyg,
        svgElementToPngDataUrl: svgElementToPngDataUrl
    };
}(window));
