// Set the theme and save it in the local memory
document.addEventListener("DOMContentLoaded", function () {
    const themeSwitch = document.getElementById('themeSwitch');
    const rootElement = document.documentElement;

    // Check storage and apply saved theme on load
    if (localStorage.getItem('theme') === 'dark') {
        rootElement.setAttribute('data-theme', 'dark');
        themeSwitch.checked = true;
    }

    // Toggle theme on switch click
    themeSwitch.addEventListener('change', function () {
        if (this.checked) {
            rootElement.setAttribute('data-theme', 'dark');
            localStorage.setItem('theme', 'dark');
        } else {
            rootElement.removeAttribute('data-theme');
            localStorage.setItem('theme', 'light');
        }
    });
});