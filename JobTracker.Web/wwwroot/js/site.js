document.addEventListener('DOMContentLoaded', function () {

    // ── Toast notifications from TempData ──────────────────────────
    const successEl = document.getElementById('swal-success');
    const errorEl = document.getElementById('swal-error');

    if (successEl) {
        Swal.fire({
            toast: true,
            position: 'top-end',
            icon: 'success',
            title: successEl.dataset.message,
            showConfirmButton: false,
            timer: 3000,
            timerProgressBar: true,
        });
    }

    if (errorEl) {
        Swal.fire({
            toast: true,
            position: 'top-end',
            icon: 'error',
            title: errorEl.dataset.message,
            showConfirmButton: false,
            timer: 4000,
            timerProgressBar: true,
        });
    }

    // ── Delete confirmations ───────────────────────────────────────
    document.querySelectorAll('form[data-confirm]').forEach(function (form) {
        form.addEventListener('submit', function (e) {
            e.preventDefault();

            Swal.fire({
                title: 'Are you sure?',
                text: form.dataset.confirm,
                icon: 'warning',
                showCancelButton: true,
                confirmButtonColor: '#dc3545',
                cancelButtonColor: '#6c757d',
                confirmButtonText: 'Yes, delete it',
                cancelButtonText: 'Cancel',
                borderRadius: '12px',
            }).then(function (result) {
                if (result.isConfirmed) form.submit();
            });
        });
    });

});