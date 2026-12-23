const vectorSkyFavorites = (() => {
    const locationStorageKey = "vectorSky.savedLocations";
    
    function getStoredItems() {
        try {
            const stored = localStorage.getItem(locationStorageKey);
            
            const parsed = stored ? JSON.parse(stored) : [];
            
            return parsed.map(location => vectorSkyState.normalizeLocation(location)).filter(Boolean);
        } catch {
            return [];
        }
    }
    
    function saveStoredItems(items) {
        localStorage.setItem(locationStorageKey, JSON.stringify(items));
        
        document.dispatchEvent(new CustomEvent("vectorSky:favoritesChanged"));
    }
    
    const locations = {
        getAll() {
            return getStoredItems();
        },
        
        isFavorite(locationId) {
            return this.getAll().some(location => location.id === String(locationId));
        },
        
        add(location) {
            const normalized = vectorSkyState.normalizeLocation(location);
            
            if (!normalized || this.isFavorite(normalized.id)) {
                return;
            }
            
            const favorites = this.getAll();
            
            favorites.push(normalized);
            
            saveStoredItems(favorites);
        },
        
        remove(locationId) {
            const favorites = this.getAll().filter(location => location.id !== String(locationId));
            
            saveStoredItems(favorites);
        },
        
        toggle(location) {
            const normalized = vectorSkyState.normalizeLocation(location);
            
            if (!normalized) {
                return false;
            }
            
            if (this.isFavorite(normalized.id)) {
                this.remove(normalized.id);
                
                return false;
            }
            
            this.add(normalized);
            
            return true;
        }
    };
    
    return {
        locations
    }
})();