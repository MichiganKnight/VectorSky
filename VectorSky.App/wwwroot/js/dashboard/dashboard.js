document.addEventListener("DOMContentLoaded", async () => {
    const weatherContent = document.getElementById("dashboard-weather-content");
    const weatherError = document.querySelector("[data-weather-error]");
    
    if (!weatherContent) {
        return;
    }

    let requestController = null;
    let lastRequestedAt = 0;
    let lastLocationKey = null;
    let initialized = false;
    
    const configuredMinutes = Number(weatherContent.dataset.refreshMinutes);
    
    const refreshInterval = (configuredMinutes > 0 ? configuredMinutes : 20) * 60 * 1000;
    
    async function loadWeather(force = false) {
        const location = vectorSkyState.getActiveLocation();
        
        if (!location) {
            return;
        }
        
        const locationKey = `${location.latitude}:${location.longitude}`;
        
        const locationChanged = lastLocationKey !== locationKey;
        
        if (requestController && !locationChanged && !force) {
            return;
        }
        
        requestController?.abort();
        
        const controller = new AbortController();
        
        requestController = controller;

        lastLocationKey = locationKey;
        lastRequestedAt = Date.now();
        
        const showLoading = locationChanged || !weatherContent.querySelector("[data-weather-measurement]");
        
        if (showLoading) {
            renderLoading();
        }
        
        weatherContent.setAttribute("aria-busy", "true");

        weatherError?.classList.add("d-none");
        
        try {
            const url = new URL(weatherContent.dataset.weatherUrl, window.location.origin);
            
            url.searchParams.set("latitude", location.latitude.toString());
            url.searchParams.set("longitude", location.longitude.toString());
            
            const response = await fetch(url, {
                signal: controller.signal,
                cache: "no-store"
            });
            
            if (!response.ok) {
                throw new Error(`Weather Returned ${response.status}`);
            }
            
            const html = await response.text();
            
            if (controller.signal.aborted) {
                return;
            }
            
            weatherContent.innerHTML = html;
            
            refreshWeatherUnits();
            
            lastRequestedAt = Date.now();
        } catch (error) {
            if (error.name !== "AbortError" && !controller.signal.aborted) {
                console.error("Unable to Load Weather:", error);
                
                if (showLoading) {
                    weatherContent.replaceChildren();
                }
                
                weatherError?.classList.remove("d-none");
            }
        } finally {
            if (requestController === controller) {
                requestController = null;

                weatherContent.setAttribute("aria-busy", "false");
            }
        }
    }
    
    function renderLoading() {
        weatherContent.innerHTML = `
            <div class="card shadow-sm">
                <div class="card-body py-5 text-center">
                    <div class="spinner-border text-primary"
                         role="status">
                        <span class="visually-hidden">
                            Loading Weather
                        </span>
                    </div>

                    <div class="text-secondary mt-3">
                        Loading Weather...
                    </div>
                </div>
            </div>
        `;
    }
    
    function refreshWeatherUnits() {
        const unitSystem = vectorSkyState.getUnitSystem();
        
        weatherContent.querySelectorAll("[data-weather-measurement]").forEach(element => {
            element.textContent = element.dataset[unitSystem] ?? "-";
        });
    }
    
    function checkRefresh() {
        if (!initialized || document.hidden || requestController) {
            return;
        }
        
        if (Date.now() - lastRequestedAt >= refreshInterval) {
            loadWeather();
        }
    }
    
    document.addEventListener("vectorSky:locationChanged", () => {
        initialized = true;
        
        const location = vectorSkyState.getActiveLocation();
        
        const key = `${location.latitude}:${location.longitude}`;
        
        if (key !== lastLocationKey) {
            loadWeather();
        }
    });
    
    document.addEventListener("vectorSky:unitSystemChanged", () => {
        refreshWeatherUnits();
    });
    
    document.addEventListener("click", event => {
        const button = event.target.closest("[data-weather-retry]");
        
        if (button) {
            loadWeather(true);
        }
    });
    
    document.addEventListener("visibilitychange", checkRefresh);
    
    setInterval(checkRefresh, 60000);
    
    await vectorSkyState.initializeLocation();
    
    initialized = true;
    
    if (lastLocationKey === null) {
        await loadWeather();
    }
});