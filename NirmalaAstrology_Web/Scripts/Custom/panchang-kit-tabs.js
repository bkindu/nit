/**
 * Loads Python XLSM-kit sheet JSON into Bootstrap tabs (#panchangKitTabs / #panchangKitPanels).
 * Expects data-kit-url on #panchangKitRoot.
 */
(function (window, $) {
    'use strict';
    if (!$ || !window.jQuery) return;

    var SHORT = {
        'ग्रह राशि प्रवेश': 'Graha Ingress',
        'वक्री-मार्गी': 'Vakri / Margi',
        'अस्त-उदय': 'Asta / Udaya',
        'संक्रान्ति-पूर्णिमा-व्रत': 'Sankranti / Vrat',
        'एकादशी-प्रदोष': 'Ekadashi / Pradosh',
        'श्राद्ध': 'Shraddh',
        'नवरात्र': 'Navratri',
        'दैनिक पंचांग': 'Daily',
        'जानकारी': 'Info'
    };

    function esc(s) {
        if (s == null) return '';
        return String(s)
            .replace(/&/g, '&amp;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;')
            .replace(/"/g, '&quot;');
    }

    function cellHtml(v) {
        return esc(v).replace(/\n/g, '<br/>');
    }

    function renderSheet(sheet, idx) {
        var id = 'kit-sheet-' + idx;
        var short = SHORT[sheet.id] || sheet.id;
        var tab = $('<li class="nav-item" role="presentation"></li>');
        tab.append(
            $('<button type="button" class="nav-link' + (idx === 0 ? ' active' : '') + '" role="tab"></button>')
                .attr({ id: id + '-tab', 'data-bs-toggle': 'tab', 'data-bs-target': '#' + id, 'aria-controls': id, 'aria-selected': idx === 0 ? 'true' : 'false' })
                .html('<span class="d-none d-md-inline">' + esc(sheet.id) + '</span><span class="d-md-none">' + esc(short) + '</span>')
        );

        var pane = $('<div class="tab-pane fade' + (idx === 0 ? ' show active' : '') + '" role="tabpanel"></div>')
            .attr({ id: id, 'aria-labelledby': id + '-tab' });
        if (sheet.title) {
            pane.append($('<div class="small text-muted mb-2"></div>').text(sheet.title));
        }
        var table = $('<table class="table table-sm table-bordered align-middle mb-0 small panchang-kit-table"></table>');
        var thead = $('<thead></thead>');
        var hr = $('<tr></tr>');
        (sheet.headers || []).forEach(function (h) {
            hr.append($('<th scope="col" class="text-nowrap"></th>').text(h));
        });
        thead.append(hr);
        table.append(thead);
        var tbody = $('<tbody></tbody>');
        (sheet.rows || []).forEach(function (row) {
            var cells = row.cells || row;
            var tr = $('<tr></tr>');
            if (row.merge) {
                tr.addClass('table-danger text-white');
                tr.append($('<td></td>').attr('colspan', (sheet.headers || []).length || 1).html(cellHtml(cells[0])));
            } else {
                if (row.fill) tr.css('background-color', '#' + row.fill);
                (cells || []).forEach(function (c) {
                    tr.append($('<td></td>').html(cellHtml(c)));
                });
            }
            tbody.append(tr);
        });
        table.append(tbody);
        pane.append($('<div class="table-responsive" style="max-height:28rem;"></div>').append(table));
        return { tab: tab, pane: pane };
    }

    function loadKit($root) {
        var url = $root.data('kit-url');
        if (!url) return;
        var $status = $root.find('[data-kit-status]');
        var $tabs = $root.find('#panchangKitTabs');
        var $panels = $root.find('#panchangKitPanels');
        $status.removeClass('text-danger').addClass('text-muted').text($root.data('kit-loading') || 'Loading accurate panchang sheets…');
        $tabs.empty();
        $panels.empty();

        $.ajax({
            url: url,
            dataType: 'json',
            timeout: 190000
        }).done(function (data) {
            if (!data || data.success === false || !data.sheets || !data.sheets.length) {
                $status.removeClass('text-muted').addClass('text-danger')
                    .text((data && data.message) || ($root.data('kit-error') || 'Could not load kit data.'));
                return;
            }
            $status.addClass('d-none');
            data.sheets.forEach(function (sheet, i) {
                var parts = renderSheet(sheet, i);
                $tabs.append(parts.tab);
                $panels.append(parts.pane);
            });
            var meta = [];
            if (data.from && data.to) meta.push(data.from + ' → ' + data.to);
            if (data.samvat) meta.push('Samvat ' + data.samvat);
            if (data.engine) meta.push(data.engine);
            if (meta.length) {
                $root.find('[data-kit-meta]').text(meta.join(' · ')).removeClass('d-none');
            }
        }).fail(function (xhr) {
            var msg = $root.data('kit-error') || 'Could not load kit data.';
            if (xhr && xhr.responseJSON && xhr.responseJSON.message) msg = xhr.responseJSON.message;
            $status.removeClass('text-muted').addClass('text-danger').text(msg);
        });
    }

    $(function () {
        var $root = $('#panchangKitRoot');
        if ($root.length) loadKit($root);
    });
})(window, window.jQuery);
