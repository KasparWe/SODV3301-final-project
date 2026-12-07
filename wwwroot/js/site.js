$(function () {
    $('.data-table').DataTable({ order: [] });

    $(document).on('submit', '.confirm-form', function (e) {
        var form = this;
        if (form.dataset.confirmed) return;
        e.preventDefault();
        bootbox.confirm(form.dataset.message || 'Are you sure?', function (result) {
            if (result) {
                form.dataset.confirmed = 'true';
                form.submit();
            }
        });
    });
});
