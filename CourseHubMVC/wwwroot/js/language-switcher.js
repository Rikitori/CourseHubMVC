// Language Switcher - Vietnamese/English
// Note: Translator service handles the actual translation
// This file is kept for backward compatibility

document.addEventListener('DOMContentLoaded', function() {
    const languageToggleBtn = document.getElementById('languageToggleBtn');
    const languageSwitchText = document.getElementById('languageSwitchText');

    // Set initial language text
    const currentLanguage = localStorage.getItem('language') || 'vi';
    if (languageSwitchText) {
        languageSwitchText.textContent = currentLanguage === 'vi' ? 'Tiếng Việt' : 'English';
    }
});

