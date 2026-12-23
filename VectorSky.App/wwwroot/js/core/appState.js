const vectorSkyState = (() => {
    const unitSystemStorageKey = "vectorSky.unitSystem";
    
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
    
    const labels = document.querySelectorAll("[data-unit-system-label]");
    
    labels.forEach(label => {
        label.textContent = vectorSkyState.getUnitSystemDisplayName();
    });
}

document.addEventListener("DOMContentLoaded", () => {
    const unitSystemSelect = document.getElementById("unitSystemSelect");
    
    refreshUnitSystemControls();
    
    unitSystemSelect?.addEventListener("change", () => {
        vectorSkyState.setUnitSystem(unitSystemSelect.value);
    });
});

document.addEventListener("vectorSky:unitSystemChanged", () => {
    refreshUnitSystemControls();
});