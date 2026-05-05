// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Site JavaScript - Minimal version without theme and language switching

// Dropdown hover functionality
document.addEventListener('DOMContentLoaded', function() {
    const dropdowns = document.querySelectorAll('.nav-item.dropdown');

    dropdowns.forEach(dropdown => {
        const toggle = dropdown.querySelector('[data-bs-toggle="dropdown"]');
        const menu = dropdown.querySelector('.dropdown-menu');

        if (toggle && menu) {
            // Prevent default bootstrap dropdown click behavior
            toggle.removeAttribute('data-bs-toggle');

            // Show menu on hover
            dropdown.addEventListener('mouseenter', function() {
                menu.classList.add('show');
                toggle.setAttribute('aria-expanded', 'true');
            });

            // Hide menu on mouse leave
            dropdown.addEventListener('mouseleave', function() {
                menu.classList.remove('show');
                toggle.setAttribute('aria-expanded', 'false');
            });
        }
    });
});
