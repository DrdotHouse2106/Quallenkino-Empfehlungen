// Kleine ESLint-Konfiguration für das Web-Modul: nur echte Fehler (kaputte Syntax, unbekannte Namen, doppelte
// Schlüssel, unerreichbarer Code), keine Stilregeln. Läuft in .github/workflows/tests.yml.
const browser = [
    'window', 'document', 'console', 'navigator', 'location', 'history', 'localStorage', 'sessionStorage',
    'setTimeout', 'clearTimeout', 'setInterval', 'clearInterval', 'requestAnimationFrame', 'cancelAnimationFrame',
    'fetch', 'URL', 'URLSearchParams', 'Promise', 'MutationObserver', 'IntersectionObserver', 'ResizeObserver',
    'Event', 'CustomEvent', 'KeyboardEvent', 'MouseEvent', 'HTMLElement', 'Element', 'Node', 'Image', 'Blob', 'FileReader',
    'XMLHttpRequest', 'AbortController', 'getComputedStyle', 'matchMedia', 'screen', 'performance', 'crypto',
    'ApiClient', 'Dashboard', 'Emby'
];

export default [
    {
        files: ['Jellyfin.Plugin.LocalRecs/Web/*.js'],
        languageOptions: {
            ecmaVersion: 2020,
            sourceType: 'script',
            globals: Object.fromEntries(browser.map(name => [name, 'readonly']))
        },
        rules: {
            'no-undef': 'error',
            'no-dupe-keys': 'error',
            'no-dupe-args': 'error',
            'no-dupe-else-if': 'error',
            'no-duplicate-case': 'error',
            'no-unreachable': 'error',
            'no-func-assign': 'error',
            'no-const-assign': 'error',
            'no-import-assign': 'error',
            'no-obj-calls': 'error',
            'no-self-assign': 'error',
            'no-unsafe-negation': 'error',
            'use-isnan': 'error',
            'valid-typeof': 'error',
            'no-cond-assign': 'error'
        }
    }
];
