// Şifreyi göster / gizle
document.querySelectorAll('.password-toggle').forEach(function (button) {
    button.addEventListener('click', function () {
        /** @type {HTMLInputElement} */
        var input = document.getElementById(button.getAttribute('data-target'));
        /** @type {HTMLElement} */
        var icon = button.querySelector('i');
        var isHidden = input.type === 'password';

        input.type = isHidden ? 'text' : 'password';
        icon.classList.toggle('bi-eye', !isHidden);
        icon.classList.toggle('bi-eye-slash', isHidden);
        button.setAttribute('aria-label', isHidden ? 'Şifreyi gizle' : 'Şifreyi göster');
    });
});