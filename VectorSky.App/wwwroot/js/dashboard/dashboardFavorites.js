window.dashboardFavorites = (() => {
    function render() {
        const container = document.getElementById("dashboard-saved-locations-list");
        const emptyState = document.getElementById("dashboard-saved-locations-empty");
        
        updateFavoriteButton();
        
        if (!container || !emptyState) {
            return;
        }
        
        const favorites = vectorSkyFavorites.locations.getAll().sort((a, b) => a.displayName.localeCompare(b.displayName));
        
        container.replaceChildren();
        
        favorites.forEach(location => {
            container.appendChild(createLocationCard(location));
        });
        
        emptyState.classList.toggle("d-none", favorites.length > 0);
    }
    
    function createLocationCard(location) {
        const card = document.createElement("div");
        card.className = "dashboard-saved-location";
        
        const activeLocation = vectorSkyState.getActiveLocation();
        
        card.classList.toggle("is-active", activeLocation?.id === location.id);
        
        const link = document.createElement("button");
        link.type = "button";
        link.className = "dashboard-saved-location-link";
        
        const icon = document.createElement("i");
        icon.className = "bi bi-geo-alt-fill";
        
        const info = document.createElement("div");
        info.className = "dashboard-saved-location-info";
        
        const name = document.createElement("div");
        name.className = "dashboard-saved-location-name";
        name.textContent = location.displayName;
        
        const subtitle = document.createElement("div");
        subtitle.className = "dashboard-saved-location-subtitle";
        subtitle.textContent = vectorSkyState.getLocationSubtitle(location);
        
        info.append(name, subtitle);
        
        link.append(icon, info);
        
        link.addEventListener("click", () => {
            vectorSkyState.setActiveLocation(location);
        });
        
        const removeButton = document.createElement("button");
        removeButton.type = "button";
        removeButton.className = "dashboard-saved-location-remove";
        removeButton.setAttribute("aria-label", `Remove ${location.displayName}`);
        
        const removeIcon = document.createElement("i");
        removeIcon.className = "bi bi-star-fill";
        
        removeButton.append(removeIcon);
        
        removeButton.addEventListener("click", event => {            
            vectorSkyFavorites.locations.remove(location.id);
        });
        
        card.append(link, removeButton);
        
        return card;
    }
    
    function updateFavoriteButton() {
        const button = document.querySelector("[data-favorite-location]");
        
        if (!button) {
            return;
        }
        
        const location = vectorSkyState.getActiveLocation();
        
        if (!location) {
            return;
        }
        
        const isFavorite = vectorSkyFavorites.locations.isFavorite(location.id);
        
        const icon = button.querySelector("i");
        const label = button.querySelector("span");
        
        button.classList.toggle("is-active", isFavorite);        
        button.setAttribute("aria-pressed", String(isFavorite));
        button.title = isFavorite ? "Remove Saved Location" : "Save Location";
        
        if (icon) {
            icon.className = isFavorite ? "bi bi-star-fill me-1" : "bi bi-star me-1";
        }
        
        if (label) {
            label.textContent = isFavorite ? "Saved" : "Save Location";
        }
    }
    
    return {
        render
    };
})();

document.addEventListener("DOMContentLoaded", () => {
    const favoriteButton = document.querySelector("[data-favorite-location]");
    
    favoriteButton?.addEventListener("click", () => {
        const location = vectorSkyState.getActiveLocation();
        
        if (location) {
            vectorSkyFavorites.locations.toggle(location);
        }
    });
    
    dashboardFavorites.render();
});

document.addEventListener("vectorSky:favoritesChanged", () => {
    dashboardFavorites.render();
});

document.addEventListener("vectorSky:locationChanged", () => {
    dashboardFavorites.render();
});