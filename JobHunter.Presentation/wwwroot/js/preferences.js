(() => {
    const keys = {
        sidebar: "jobhunter.sidebar",
        theme: "jobhunter.theme"
    };

    const memory = {};

    function read(key, fallback) {
        try {
            return localStorage.getItem(key)
                ?? memory[key]
                ?? fallback;
        } catch {
            return memory[key] ?? fallback;
        }
    }

    function write(key, value) {
        memory[key] = value;

        try {
            localStorage.setItem(key, value);
        } catch {
            // Fall back to the current session.
        }
    }

    function getTheme() {
        return read(keys.theme, "light") === "dark"
            ? "dark"
            : "light";
    }

    function isHungarian() {
        return document.documentElement.lang
            .toLowerCase()
            .startsWith("hu");
    }

    function applyTheme() {
        const dark = getTheme() === "dark";

        document.documentElement.dataset.theme =
            dark ? "dark" : "light";

        document.documentElement.setAttribute(
            "data-bs-theme",
            dark ? "dark" : "light"
        );

        const button = document.getElementById("theme-toggle");
        const symbol = document.getElementById("theme-symbol");

        if (button) {
            button.setAttribute(
                "aria-pressed",
                String(dark)
            );

            button.title = dark
                ? (isHungarian() ? "Világos téma" : "Light theme")
                : (isHungarian() ? "Sötét téma" : "Dark theme");
        }

        if (symbol) {
            const nextSymbol = dark ? "☀" : "☾";

            if (symbol.textContent !== nextSymbol) {
                symbol.textContent = nextSymbol;
            }
        }
    }

    function restoreControls() {
        const sidebar =
            document.getElementById("sidebar-toggle");

        if (sidebar) {
            sidebar.checked =
                read(keys.sidebar, "expanded") === "collapsed";
        }

        const language =
            document.getElementById("language-select");

        if (language) {
            language.value = isHungarian() ? "hu" : "en";
        }

        applyTheme();
    }

    function changeLanguage(language) {
        if (language !== "en" && language !== "hu") {
            return;
        }

        const culture = language === "hu"
            ? "hu-HU"
            : "en-US";

        const cookieValue = `c=${culture}|uic=${culture}`;

        document.cookie =
            ".AspNetCore.Culture=" +
            encodeURIComponent(cookieValue) +
            "; Path=/" +
            "; Max-Age=31536000" +
            "; SameSite=Lax" +
            (location.protocol === "https:" ? "; Secure" : "");

        location.reload();
    }

    document.addEventListener("change", event => {
        if (event.target.id === "sidebar-toggle") {
            write(
                keys.sidebar,
                event.target.checked
                    ? "collapsed"
                    : "expanded"
            );
        }

        if (event.target.id === "language-select") {
            changeLanguage(event.target.value);
        }
    });

    document.addEventListener("click", event => {
        const button = event.target.closest("#theme-toggle");

        if (!button) {
            return;
        }

        const theme = getTheme() === "dark"
            ? "light"
            : "dark";

        write(keys.theme, theme);
        applyTheme();
    });

    function initialize() {
        restoreControls();

        if (window.Blazor?.addEventListener) {
            window.Blazor.addEventListener(
                "enhancedload",
                restoreControls
            );
        }

        const selector =
            "#sidebar-toggle, #language-select, #theme-toggle";

        const observer = new MutationObserver(records => {
            const changed = records.some(record =>
                Array.from(record.addedNodes).some(node =>
                    node.nodeType === 1 &&
                    (
                        node.matches?.(selector) ||
                        node.querySelector?.(selector)
                    )
                )
            );

            if (changed) {
                restoreControls();
            }
        });

        observer.observe(document.body, {
            childList: true,
            subtree: true
        });
    }

    applyTheme();

    if (document.readyState === "loading") {
        document.addEventListener(
            "DOMContentLoaded",
            initialize,
            { once: true }
        );
    } else {
        initialize();
    }

    window.addEventListener(
        "pageshow",
        restoreControls
    );
})();