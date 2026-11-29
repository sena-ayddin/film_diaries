/* admin_list.js - liste + sag panel yonetim sayfalari (Content, Notification):
   AJAX arama, satir secimi (paneli AJAX ile yukleme), istemci tarafi siralama.
   Gerekli isaretleme: #listSearch[data-search-url], #listTable[data-details-url][data-id-input],
   #listBody, #editPanelBody */
(function ($) {
    'use strict';

    var $table = $('#listTable');
    if (!$table.length) { return; }

    var $search = $('#listSearch');
    var $body = $('#listBody');
    var $panel = $('#editPanelBody');
    var idInput = $table.data('id-input');
    var timer = null;

    function selectedId() {
        return $panel.find('input[name="' + idInput + '"]').val();
    }

    function markSelected(id) {
        $body.find('tr').removeClass('selected');
        if (id) { $body.find('tr[data-id="' + id + '"]').addClass('selected'); }
    }

    function loadDetails(id) {
        $.get($table.data('details-url'), { id: id })
            .done(function (html) {
                $panel.html(html);
                var $form = $panel.find('form');
                if ($.validator && $.validator.unobtrusive) { $.validator.unobtrusive.parse($form); }
                markSelected(id);
                $(document).trigger('admin:panel-loaded', [$panel]);
            })
            .fail(function () {
                $panel.html('<p class="panel-hint">Could not load this item. Try again.</p>');
            });
    }

    $body.on('click', 'tr[data-id]', function () { loadDetails($(this).data('id')); });
    $body.on('keydown', 'tr[data-id]', function (e) {
        if (e.key === 'Enter' || e.key === ' ') { e.preventDefault(); loadDetails($(this).data('id')); }
    });

    $search.on('input', function () {
        clearTimeout(timer);
        timer = setTimeout(function () {
            var keep = selectedId();
            $.get($search.data('search-url'), { q: $.trim($search.val()) })
                .done(function (html) { $body.html(html); markSelected(keep); });
        }, 300);
    });

    $table.find('th[data-type]').on('click', function () {
        var $th = $(this);
        var idx = $th.index();
        var type = $th.data('type');
        var asc = !$th.data('asc');
        $table.find('th').data('asc', false).find('.sort').html('&#9650;');
        $th.data('asc', asc).find('.sort').html(asc ? '&#9650;' : '&#9660;');

        var rows = $body.find('tr[data-id]').get();
        rows.sort(function (a, b) {
            var x = $(a).children().eq(idx).attr('data-v') || '';
            var y = $(b).children().eq(idx).attr('data-v') || '';
            var r = (type === 'num') ? (parseFloat(x) || 0) - (parseFloat(y) || 0) : x.localeCompare(y);
            return asc ? r : -r;
        });
        $.each(rows, function (_, row) { $body.append(row); });
    });

    markSelected(selectedId());
})(jQuery);
