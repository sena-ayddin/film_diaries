/* admin_content.js - Content Management formu:
   sezon/bolum secici (gizli EpisodeStructure alani "5,7,3" gibi), Movie/Series gecisi, poster dosya adi */
(function ($) {
    'use strict';

    function parse(v) {
        return $.map((v || '').split(','), function (x) {
            var n = parseInt(x, 10);
            return n > 0 ? n : null;
        });
    }

    function initBuilder($b) {
        if ($b.data('ready')) { return; }
        $b.data('ready', true);

        var $hidden = $b.find('.episode-structure');
        var $seasons = $b.find('.season-chips');
        var $episodes = $b.find('.episode-chips');
        var counts = parse($hidden.val());
        var sel = counts.length ? counts.length - 1 : -1;
        var selEp = -1;

        function chip(text, cls, attrs) {
            return $('<button type="button" class="chip-btn"></button>').text(text).addClass(cls || '').attr(attrs || {});
        }

        function render() {
            $seasons.empty();
            $episodes.empty();
            $.each(counts, function (i) {
                $seasons.append(chip('Season ' + (i + 1), i === sel ? 'on' : '', { 'data-season': i }));
            });
            $seasons.append(chip('Add Season', 'add', { 'data-act': 'add-season' }));
            if (sel >= 0) {
                for (var n = 1; n <= counts[sel]; n++) {
                    $episodes.append(chip('Episode ' + n, n === selEp ? 'on' : '', { 'data-episode': n }));
                }
                $episodes.append(chip('Add Episode', 'add', { 'data-act': 'add-episode' }));
            }
            $hidden.val(counts.join(','));
        }

        $b.on('click', 'button', function () {
            var $t = $(this);
            if ($t.is('[data-season]')) { sel = parseInt($t.attr('data-season'), 10); selEp = -1; }
            else if ($t.is('[data-episode]')) { selEp = parseInt($t.attr('data-episode'), 10); }
            else if ($t.attr('data-act') === 'add-season' && counts.length < 30) { counts.push(1); sel = counts.length - 1; selEp = -1; }
            else if ($t.attr('data-act') === 'add-episode' && sel >= 0 && counts[sel] < 99) { counts[sel]++; selEp = counts[sel]; }
            render();
        });

        render();
    }

    function toggleSeries(radio) {
        $(radio).closest('form').find('.series-only').toggle(radio.value === 'Series');
    }

    function initAll($root) {
        $root.find('.season-builder').each(function () { initBuilder($(this)); });
        $root.find('input[type="radio"][name$="ContentType"]:checked').each(function () { toggleSeries(this); });
    }

    $(document).on('change', 'input[type="radio"][name$="ContentType"]', function () { toggleSeries(this); });

    $(document).on('change', 'input.poster-file', function () {
        var f = this.files && this.files[0];
        $(this).siblings('.poster-name').text(f ? f.name : 'Click to import an image.');
    });

    $(document).on('admin:panel-loaded', function (e, $panel) { initAll($panel); });
    $(function () { initAll($(document)); });

    // ---- tur onerileri: JsonResult + $.ajax ----
    $(function () {
        var $input = $('#genreNameInput');
        if (!$input.length) { return; }
        var $list = $('#genreNames');

        $input.on('input', function () {
            $.ajax({
                type: 'get',
                url: $input.data('suggest-url'),
                dataType: 'json',
                data: { term: $.trim($input.val()) },
                success: function (names) {
                    $list.empty();
                    $.each(names, function (i, name) {
                        $list.append($('<option>').val(name));
                    });
                },
                error: function (error) {
                    console.log('Error:', error);
                }
            });
        });
    });

})(jQuery);
