// AJAX helpers (jQuery)
$(function () {
    // ===== Admin: update ticket status via AJAX =====
    $(document).on('submit', 'form.ajax-status-form', function (e) {
        e.preventDefault();
        var $form = $(this);
        var $row = $form.closest('tr');
        var token = $form.find('input[name="__RequestVerificationToken"]').val();
        var id = $form.find('input[name="id"]').val();
        var status = $form.find('select[name="status"]').val();
        var $msg = $('#ajax-msg');

        $.ajax({
            url: '/Admin/UpdateStatusAjax',
            type: 'POST',
            data: { id: id, status: status, __RequestVerificationToken: token },
            success: function (res) {
                if (res.success) {
                    var $badge = $row.find('span.status');
                    $badge.removeClass('open inprogress closed')
                          .addClass(status.toLowerCase())
                          .text(status);
                    $msg.text('✓ Ticket #' + id + ' updated to ' + status)
                        .css('color', 'green').show().delay(2000).fadeOut();
                } else {
                    $msg.text('✗ Failed to update ticket #' + id)
                        .css('color', 'red').show();
                }
            },
            error: function () {
                $msg.text('✗ AJAX request failed').css('color', 'red').show();
            }
        });
    });

    // ===== Customer: refresh my tickets via AJAX =====
    $('#refresh-tickets').on('click', function (e) {
        e.preventDefault();
        var $tbody = $('#tickets-tbody');
        $tbody.html('<tr><td colspan="5">Loading…</td></tr>');
        $.getJSON('/Tickets/ListJson', function (data) {
            if (!data || data.length === 0) {
                $tbody.html('<tr><td colspan="5">No tickets.</td></tr>');
                return;
            }
            var rows = data.map(function (t) {
                var created = new Date(t.createdDate).toLocaleString();
                return '<tr>' +
                    '<td>' + t.ticketId + '</td>' +
                    '<td>' + $('<div>').text(t.title).html() + '</td>' +
                    '<td><span class="status ' + t.status.toLowerCase() + '">' + t.status + '</span></td>' +
                    '<td>' + created + '</td>' +
                    '<td><a href="/Tickets/Details/' + t.ticketId + '">View</a></td>' +
                    '</tr>';
            }).join('');
            $tbody.html(rows);
        }).fail(function () {
            $tbody.html('<tr><td colspan="5" style="color:red">Failed to load tickets.</td></tr>');
        });
    });
});
