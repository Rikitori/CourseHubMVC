// Language Translation Service
class LanguageTranslator {
    constructor() {
        this.currentLanguage = localStorage.getItem('language') || 'vi';
        this.translations = {};
        this.observerElements = new Map();
    }

    // Load translation file
    async loadLanguage(language) {
        try {
            const response = await fetch(`/js/translations/${language}.json`);
            if (!response.ok) {
                throw new Error(`Failed to load translation for ${language}`);
            }
            this.translations = await response.json();
            this.currentLanguage = language;
            localStorage.setItem('language', language);
            return true;
        } catch (error) {
            console.error('Error loading translation:', error);
            return false;
        }
    }

    // Get translation by key (e.g., "nav.home")
    get(key, defaultValue = key) {
        const keys = key.split('.');
        let value = this.translations;
        
        for (const k of keys) {
            if (value && typeof value === 'object' && k in value) {
                value = value[k];
            } else {
                return defaultValue;
            }
        }
        
        return value || defaultValue;
    }

    // Translate element by data-i18n attribute
    translateElement(element) {
        const key = element.getAttribute('data-i18n');
        if (key) {
            const translation = this.get(key, element.textContent);
            element.textContent = translation;
        }

        // Translate placeholder
        const placeholderKey = element.getAttribute('data-i18n-placeholder');
        if (placeholderKey) {
            const translation = this.get(placeholderKey);
            if (translation) {
                element.placeholder = translation;
            }
        }

        // Translate title
        const titleKey = element.getAttribute('data-i18n-title');
        if (titleKey) {
            const translation = this.get(titleKey);
            if (translation) {
                element.title = translation;
            }
        }

        // Translate aria-label
        const ariaKey = element.getAttribute('data-i18n-aria');
        if (ariaKey) {
            const translation = this.get(ariaKey);
            if (translation) {
                element.setAttribute('aria-label', translation);
            }
        }
    }

    // Translate entire page
    translatePage() {
        const elements = document.querySelectorAll('[data-i18n], [data-i18n-placeholder], [data-i18n-title], [data-i18n-aria]');
        elements.forEach(element => this.translateElement(element));
    }

    // Observe and auto-translate new elements
    observeNewElements() {
        const observer = new MutationObserver((mutations) => {
            mutations.forEach((mutation) => {
                mutation.addedNodes.forEach((node) => {
                    if (node.nodeType === 1) { // Element node
                        if (node.hasAttribute && node.hasAttribute('data-i18n')) {
                            this.translateElement(node);
                        }
                        const children = node.querySelectorAll('[data-i18n], [data-i18n-placeholder]');
                        children.forEach(child => this.translateElement(child));
                    }
                });
            });
        });

        observer.observe(document.body, {
            childList: true,
            subtree: true
        });

        return observer;
    }
}

// Initialize translator
const translator = new LanguageTranslator();

// Initialize on page load
document.addEventListener('DOMContentLoaded', async function() {
    // Load initial language
    const language = localStorage.getItem('language') || 'vi';
    await translator.loadLanguage(language);
    translator.translatePage();
    
    // Observe new elements
    translator.observeNewElements();

    // Setup language toggle button
    const languageToggleBtn = document.getElementById('languageToggleBtn');
    if (languageToggleBtn) {
        languageToggleBtn.addEventListener('click', async function(e) {
            e.preventDefault();
            const newLanguage = translator.currentLanguage === 'vi' ? 'en' : 'vi';
            
            // Disable button during loading
            languageToggleBtn.disabled = true;
            languageToggleBtn.style.opacity = '0.5';
            
            // Load new language
            const success = await translator.loadLanguage(newLanguage);
            
            if (success) {
                // Translate page
                translator.translatePage();
                
                // Update button text
                const languageSwitchText = document.getElementById('languageSwitchText');
                if (languageSwitchText) {
                    languageSwitchText.textContent = newLanguage === 'vi' ? 'Tiếng Việt' : 'English';
                }
            } else {
                console.error('Failed to switch language');
            }
            
            // Re-enable button
            languageToggleBtn.disabled = false;
            languageToggleBtn.style.opacity = '1';
        });
    }
});
