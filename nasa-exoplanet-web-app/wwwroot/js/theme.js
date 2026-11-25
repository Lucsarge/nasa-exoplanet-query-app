window.setTheme = function (theme) {
    const link = document.getElementById('theme-link');
    link.href = `/css/${theme}.css`;
    localStorage.setItem('theme', theme);
};

window.getPreferredTheme = function () {
    if (window.matchMedia && window.matchMedia('(prefers-color-scheme: dark)').matches) {
        return "dark-mode";
    }
    return localStorage.getItem('theme');
};
