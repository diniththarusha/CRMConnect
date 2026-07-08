// CRMConnect — client-side helpers

document.addEventListener('DOMContentLoaded', function () {
    // Auto-dismiss success alerts after a few seconds
    document.querySelectorAll('.alert.success').forEach(function (el) {
        setTimeout(function () {
            el.style.transition = 'opacity 0.4s';
            el.style.opacity = '0';
            setTimeout(function () { el.remove(); }, 400);
        }, 3500);
    });

    // Basic required-field highlight on submit (extra UX layer on top of native HTML5 validation)
    document.querySelectorAll('form.form-card, form[asp-action="Login"]').forEach(function (form) {
        form.addEventListener('submit', function () {
            form.querySelectorAll('input[required]').forEach(function (input) {
                if (!input.value.trim()) {
                    input.style.borderColor = '#b3261e';
                } else {
                    input.style.borderColor = '#d9dfe0';
                }
            });
        });
    });

    // Close the notification bell dropdown when clicking outside of it
    document.addEventListener('click', function (e) {
        document.querySelectorAll('details.notif[open]').forEach(function (details) {
            if (!details.contains(e.target)) {
                details.removeAttribute('open');
            }
        });
    });
});
