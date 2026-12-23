function getTheme() {
    const theme = document.documentElement.getAttribute("data-theme");
    
    return theme === "light" ? "light" : "dark";
}

function setTheme(theme) {
    const selectedTheme = theme === "light" ? "light" : "dark";
    
    document.documentElement.setAttribute("data-theme", selectedTheme);
    document.documentElement.setAttribute("data-bs-theme", selectedTheme);
    
    localStorage.setItem("theme", selectedTheme);
    
    updateThemeToggle();
    
    document.dispatchEvent(new CustomEvent("vectorSky:themeChanged", {
        detail: {
            theme: selectedTheme
        }
    }));
}

function loadTheme() {
    const savedTheme = localStorage.getItem("theme");
    
    setTheme(savedTheme ?? "dark");
}

function updateThemeToggle() {
    const themeToggle = document.getElementById("themeToggle");
    
    if (!themeToggle) {
        return;
    }
    
    const theme = getTheme();
    
    const icon = themeToggle.querySelector("i");
    
    const label = theme === "dark" ? "Switch to Light Mode" : "Switch to Dark Mode";
    
    themeToggle.title = label;
    themeToggle.setAttribute("aria-label", label);
    
    if (icon) {
        icon.className = theme === "dark" ? "bi bi-sun-fill" : "bi bi-moon-stars-fill";
    }
}

loadTheme();

document.addEventListener("DOMContentLoaded", () => {
    const themeToggle = document.getElementById("themeToggle");
    
    updateThemeToggle();
    
    themeToggle.addEventListener("click", () => {
        setTheme(getTheme() === "dark" ? "light" : "dark");
    });
});