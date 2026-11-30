/* admin_user.js - User Management: AJAX arama, satir secimi, siralama */
(function ($) {
    'use strict';

    var $search = $('#userSearch');
    var $table = $('#userTable');
    var $body = $('#userTableBody');
    var $panel = $('#editPanelBody');
    var timer = null;

    // ---- secili satiri isaretle ----
    function markSelected(id) {
        $body.find('tr').removeClass('selected');
        if (id) { $body.find('tr[data-id="' + id + '"]').addClass('selected'); }
    }

    // ---- sag paneli yukle (AJAX) ----
    function loadDetails(id) {
        $.get($table.data('details-url'), { id: id })
            .done(function (html) {
                $panel.html(html);
                var $form = $panel.find('form');
                if ($.validator && $.validator.unobtrusive) { $.validator.unobtrusive.parse($form); }
                markSelected(id);
            })
            .fail(function () {
                $panel.html('<p class="panel-hint">Could not load this user. Try again.</p>');
            });
    }

    $body.on('click', 'tr[data-id]', function () {
        loadDetails($(this).data('id'));
    });
    $body.on('keydown', 'tr[data-id]', function (e) {
        if (e.key === 'Enter' || e.key === ' ') {
            e.preventDefault();
            loadDetails($(this).data('id'));
        }
    });

    // ---- arama: Ajax.BeginForm formunu 300 ms bekleyerek gönder ----
    $search.on('input', function () {
        clearTimeout(timer);
        timer = setTimeout(function () {
            $search.closest('form').trigger('submit');
        }, 300);
    });

    // AjaxOptions'taki OnSuccess / OnFailure bu iki fonksiyonu çağırır
    window.userSearchDone = function () {
        markSelected($panel.find('input[name="UserId"]').val());
    };
    window.userSearchFailed = function () {
        $body.html('<tr class="empty"><td colspan="4">Search failed. Try again.</td></tr>');
    };

    // ---- siralama (istemci tarafi) ----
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
            var r;
            if (type === 'num') { r = (parseFloat(x) || 0) - (parseFloat(y) || 0); }
            else { r = x.localeCompare(y); }
            return asc ? r : -r;
        });
        $.each(rows, function (_, row) { $body.append(row); });
    });

    // sayfa duzenleme paneliyle acildiysa (ornegin Save sonrasi) satiri isaretle
    markSelected($panel.find('input[name="UserId"]').val());
})(jQuery);
