// Theme Switcher - Dark/Light Mode Toggle
document.addEventListener('DOMContentLoaded', function() {
    const htmlElement = document.documentElement;
    const themeToggleBtn = document.getElementById('themeToggleBtn');
    const themeSwitchIcon = document.getElementById('themeSwitchIcon');
    
    // Lấy theme từ localStorage hoặc mặc định là light
    const currentTheme = localStorage.getItem('theme') || 'light';
    
    // Áp dụng theme khi tải trang
    applyTheme(currentTheme);
    
    // Thêm event listener cho nút toggle
    if (themeToggleBtn) {
        themeToggleBtn.addEventListener('click', function() {
            const newTheme = htmlElement.getAttribute('data-bs-theme') === 'dark' ? 'light' : 'dark';
            applyTheme(newTheme);
            localStorage.setItem('theme', newTheme);
        });
    }
    
    function applyTheme(theme) {
        if (theme === 'dark') {
            htmlElement.setAttribute('data-bs-theme', 'dark');
            if (themeSwitchIcon) {
                themeSwitchIcon.classList.remove('bi-moon-fill');
                themeSwitchIcon.classList.add('bi-sun-fill');
            }
        } else {
            htmlElement.removeAttribute('data-bs-theme');
            if (themeSwitchIcon) {
                themeSwitchIcon.classList.remove('bi-sun-fill');
                themeSwitchIcon.classList.add('bi-moon-fill');
            }
        }
    }
});
