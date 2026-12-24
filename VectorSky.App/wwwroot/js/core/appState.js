const vectorSkyState = (() => {
    const unitSystemStorageKey = "vectorSky.unitSystem";
    const activeLocationStorageKey = "vectorSky.activeLocation";
    
    let locationRequestId = 0;
    let locationInitializationPromise = null;
    
    const defaults = document.body.dataset;
    
    const defaultLocation = normalizeLocation({
        displayName: defaults.defaultName,
        administrativeArea: defaults.defaultAdministrativeArea,
        country: defaults.defaultCountry,
        countryCode: defaults.defaultCountryCode,
        latitude: Number(defaults.defaultLatitude),
        longitude: Number(defaults.defaultLongitude),
        timezone: defaults.defaultTimezone
    });
    
    let activeLocation = getStoredLocation();
    
    function normalizeLocation(location) {
        if (!location || !Number.isFinite(location.latitude) || !Number.isFinite(location.longitude) || location.latitude < -90 || location.latitude > 90 || location.longitude < -180 || location.longitude > 180 || !location.displayName) {
            return null;
        }
        
        return {
            id: String(location.id || `coordinates:${location.latitude.toFixed(4)}:${location.longitude.toFixed(4)}`),

            displayName: String(location.displayName),

            administrativeArea: location.administrativeArea ?? "",
            country: location.country ?? "",
            countryCode: location.countryCode ?? "",

            latitude: location.latitude,
            longitude: location.longitude,

            timezone: location.timezone ?? ""
        };
    }
    
    function getStoredLocation() {
        try {
            const stored = localStorage.getItem(activeLocationStorageKey);
            
            return stored ? normalizeLocation(JSON.parse(stored)) : null;
        } catch {
            return null;
        }
    }
    
    function getActiveLocation() {
        return activeLocation ?? defaultLocation;
    }
    
    function setActiveLocation(location) {
        const normalized = normalizeLocation(location);
        
        if (!normalized) {
            return;
        }
        
        locationRequestId++;
        
        activeLocation = normalized;
        
        localStorage.setItem(activeLocationStorageKey, JSON.stringify(normalized));
        
        document.dispatchEvent(new CustomEvent("vectorSky:locationChanged", {
            detail: {
                location: normalized,
            }
        }));
        
        return true;
    }
    
    function getLocationSubtitle(location) {
        return [
            location.administrativeArea,
            location.country,
        ].filter(Boolean).join(", ");
    }
    
    function useCurrentLocation(useFallback = false) {
        const requestId = ++locationRequestId;
        
        return new Promise(resolve => {
            function handleFailure() {
                if (requestId !== locationRequestId) {
                    resolve(null);
                    
                    return;
                }
                
                if (useFallback && defaultLocation) {
                    setActiveLocation(defaultLocation);
                }
                
                resolve(false);
            }
            
            if (!navigator.geolocation) {
                handleFailure();
                
                return;
            }
            
            navigator.geolocation.getCurrentPosition(position => {
                if (requestId !== locationRequestId) {
                    resolve(null);
                    
                    return;
                }
                
                setActiveLocation({
                    displayName: "Current Location",

                    latitude: position.coords.latitude,
                    longitude: position.coords.longitude
                });
                
                resolve(true);
            }, handleFailure, {
                enableHighAccuracy: false,
                timeout: 10000,
                maximumAge: 300000
            });
        });
    }

    function initializeLocation() {
        if (!locationInitializationPromise) {
            locationInitializationPromise = activeLocation ? Promise.resolve() : useCurrentLocation(true);
        }

        return locationInitializationPromise;
    }
    
    function getUnitSystem() {
        const storedUnitSystem = localStorage.getItem(unitSystemStorageKey);
        
        return storedUnitSystem === "metric" ? "metric" : "imperial";
    }
    
    function setUnitSystem(unitSystem) {
        const selectedUnitSystem = unitSystem === "metric" ? "metric" : "imperial";
        
        localStorage.setItem(unitSystemStorageKey, selectedUnitSystem);
        
        document.dispatchEvent(new CustomEvent("vectorSky:unitSystemChanged", {
            detail: {
                unitSystem: selectedUnitSystem
            }
        }));
    }
    
    function getUnitSystemDisplayName() {        
        return getUnitSystem() === "metric" ? "Metric" : "Imperial";
    }
    
    return {
        normalizeLocation,
        
        getActiveLocation,
        setActiveLocation,
        getLocationSubtitle,
        useCurrentLocation,
        initializeLocation,
        
        getUnitSystem,
        setUnitSystem,
        getUnitSystemDisplayName
    };
})();

function refreshUnitSystemControls() {
    const unitSystemSelect = document.getElementById("unitSystemSelect");
    
    if (unitSystemSelect) {
        unitSystemSelect.value = vectorSkyState.getUnitSystem();
    }
    
    document.querySelectorAll("[data-unit-system-label]").forEach(label => {
        label.textContent = vectorSkyState.getUnitSystemDisplayName();
    });
}

function refreshLocationControls() {
    const location = vectorSkyState.getActiveLocation();
    
    if (!location) {
        return;
    }
    
    document.querySelectorAll("[data-active-location]").forEach(element => {
        element.textContent = location.displayName;
    });
    
    document.querySelectorAll("[data-active-location-subtitle]").forEach(element => {
        element.textContent = vectorSkyState.getLocationSubtitle(location);
    });
}

document.addEventListener("DOMContentLoaded", async () => {
    const unitSystemSelect = document.getElementById("unitSystemSelect");    
    const locationButton = document.getElementById("useCurrentLocation");
    const locationStatus = document.querySelector("[data-location-status]");
    
    refreshUnitSystemControls();
    refreshLocationControls();
    
    unitSystemSelect?.addEventListener("change", () => {
        vectorSkyState.setUnitSystem(unitSystemSelect.value);
    });
    
    locationButton?.addEventListener("click", async () => {
        locationButton.disabled = true;
        
        if (locationStatus) {
            locationStatus.textContent = "Locating...";
        }
        
        try {
            const success = await vectorSkyState.useCurrentLocation();
            
            if (locationStatus) {
                locationStatus.textContent = success === false ? "Unable to access your location." : "";
            }
        } finally {
            locationButton.disabled = false;
        }
    });
    
    await vectorSkyState.initializeLocation();
});

document.addEventListener("vectorSky:unitSystemChanged", () => {
    refreshUnitSystemControls();
});

document.addEventListener("vectorSky:locationChanged", () => {
    refreshLocationControls();
});