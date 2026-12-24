import * as maplibregl from "https://unpkg.com/maplibre-gl@6.23.1/dist/maplibre-gl.mjs";

import {RadarTimeline} from "./radarTimeline.js";
import {AircraftLayer} from "./aircraftLayer.js";

document.addEventListener("DOMContentLoaded", async () => {
    const container = document.getElementById("radarMapContainer");

    if (!container) {
        return;
    }

    const mapStatus = document.getElementById("radarMapStatus");

    const savedLocations = document.getElementById("radarSavedLocations");

    const centerLocationButton = document.getElementById("radarCenterLocation");

    await vectorSkyState.initializeLocation();

    const activeLocation = vectorSkyState.getActiveLocation();

    if (!activeLocation) {
        mapStatus.textContent = "No Active Location Available";

        return;
    }

    const defaultZoom = Number(container.dataset.defaultZoom || 7);

    function getStyleUrl() {
        const theme = document.documentElement.dataset.theme;

        return theme === "light" ? container.dataset.lightStyle : container.dataset.darkStyle;
    }

    function getCoordinates(location) {
        return [
            location.longitude,
            Math.max(-85.051129, Math.min(85.051129, location.latitude))
        ];
    }

    function getMapUnits() {
        return vectorSkyState.getUnitSystem() === "metric" ? "metric" : "imperial";
    }

    let activeStyle = getStyleUrl();

    let map;

    try {
        map = new maplibregl.Map({
            container: "radarMap",

            style: activeStyle,

            center: getCoordinates(activeLocation),

            zoom: defaultZoom,

            minZoom: 2,
            maxZoom: 18,

            pixelRatio: Math.max(2, window.devicePixelRatio || 1),

            dragRotate: false,
            pitchWithRotate: false
        });
    } catch (error) {
        console.error("Unable to Initialize Map:", error);

        mapStatus.textContent = "Unable to Initialize the Map";

        return;
    }

    map.setMissingStyleImageResolver(id => {
        if (id !== "circle-11" || map.hasImage(id)) {
            return;
        }

        const canvas = document.createElement("canvas");

        canvas.width = 22;
        canvas.height = 22;

        const context = canvas.getContext("2d");

        if (!context) {
            return;
        }

        const isDark = document.documentElement.dataset.theme === "dark";

        context.beginPath();

        context.arc(11, 11, 6, 0, Math.PI * 2);

        context.fillStyle = isDark ? "#A7ADB5" : "#666D76";

        context.fill();

        context.lineWidth = 2;

        context.strokeStyle = isDark ? "#17181A" : "#FAFAFB";

        context.stroke();

        map.addImage(id, context.getImageData(0, 0, 22, 22),
            {
                pixelRatio: 2
            });
    });

    map.addControl(new maplibregl.NavigationControl({
        showCompass: false
    }), "top-right");

    const scaleControl = new maplibregl.ScaleControl({
        unit: getMapUnits()
    });

    map.addControl(scaleControl, "bottom-left");

    const marker = new maplibregl.Marker({color: "#4C8DFF"}).setLngLat(getCoordinates(activeLocation)).addTo(map);

    const radarTimeline = new RadarTimeline(map, container);
    
    const aircraftLayer = new AircraftLayer(map, container, maplibregl.Popup);

    let timeZoneVersion = 0;

    async function refreshRadarTimeZone() {
        const version = ++timeZoneVersion;

        const location = vectorSkyState.getActiveLocation();

        if (!location) {
            radarTimeline.setTimeZone("UTC");

            return;
        }

        const existingTimeZone = location.timeZone ?? location.timezone;

        if (existingTimeZone && radarTimeline.setTimeZone(existingTimeZone)) {
            return;
        }

        radarTimeline.setTimeZone("UTC");

        try {
            const url = new URL(container.dataset.timeZoneUrl, window.location.origin);

            url.searchParams.set("latitude", location.latitude);
            url.searchParams.set("longitude", location.longitude);

            const response = await fetch(url);

            if (!response.ok) {
                throw new Error(`Time Zone Lookup Returned ${response.status}`);
            }

            const result = await response.json();

            if (version !== timeZoneVersion) {
                return;
            }

            radarTimeline.setTimeZone(result.timeZone);
        } catch (error) {
            if (version === timeZoneVersion) {
                console.warn("Unable to Resolve Radar Time Zone:", error);
            }
        }
    }

    await refreshRadarTimeZone();

    const mapWrapper = container.querySelector(".radar-map-wrapper");

    const resizeObserver = new ResizeObserver(() => {
        map.resize();
    });

    if (mapWrapper) {
        resizeObserver.observe(mapWrapper);
    }

    map.on("remove", () => {
        resizeObserver.disconnect();
    });

    map.on("style.load", () => {
        mapStatus.classList.add("d-none");

        improveMapLabels();

        radarTimeline.onStyleReady();

        aircraftLayer.onStyleReady();
    });

    map.on("error", event => {
        console.warn("MapLibre Error:", event.error);

        if (!radarTimeline.layers.styleReady) {
            mapStatus.textContent = "Unable to Load Map Style";
        }
    });

    function centerOnActiveLocation(animate = true) {
        const location = vectorSkyState.getActiveLocation();

        if (!location) {
            return;
        }

        const coordinates = getCoordinates(location);

        marker.setLngLat(coordinates);

        const camera = {
            center: coordinates,
            zoom: defaultZoom
        };

        if (animate) {
            map.flyTo(camera);
        } else {
            map.jumpTo(camera);
        }
    }

    function refreshSavedLocations() {
        const locations = vectorSkyFavorites.locations.getAll().sort((a, b) => a.displayName.localeCompare(b.displayName));

        savedLocations.replaceChildren();

        const placeholder = document.createElement("option");

        placeholder.value = "";

        placeholder.textContent = locations.length > 0 ? "Saved Locations" : "No Saved Locations";

        savedLocations.appendChild(placeholder);

        savedLocations.disabled = locations.length === 0;

        locations.forEach(location => {
            const option = document.createElement("option");

            option.value = location.id;

            option.textContent = location.displayName;

            savedLocations.appendChild(option);
        });

        savedLocations.value = "";
    }

    function improveMapLabels() {
        const layers = map.getStyle()?.layers ?? [];

        for (const layer of layers) {
            if (layer.type !== "symbol") {
                continue;
            }

            if (layer["source-layer"] !== "place") {
                continue;
            }

            if (!layer.layout?.["text-field"]) {
                continue;
            }

            map.setPaintProperty(layer.id, "text-halo-blur", 0);
        }
    }

    savedLocations.addEventListener("change", () => {
        const location = vectorSkyFavorites.locations.getAll().find(location => location.id === savedLocations.value);

        if (location) {
            vectorSkyState.setActiveLocation(location);
        }
    });

    centerLocationButton.addEventListener("click", () => {
        centerOnActiveLocation();
    });

    document.addEventListener("vectorSky:locationChanged", () => {
        centerOnActiveLocation();

        refreshSavedLocations();

        refreshRadarTimeZone();
    });

    document.addEventListener("vectorSky:favoritesChanged", refreshSavedLocations);

    document.addEventListener("vectorSky:unitSystemChanged", () => {
        scaleControl.setUnit(getMapUnits());
    });

    document.addEventListener("vectorSky:themeChanged", () => {
        const style = getStyleUrl();

        if (style === activeStyle) {
            return;
        }

        activeStyle = style;

        radarTimeline.onStyleChanging();

        aircraftLayer.onStyleChanging();

        mapStatus.textContent = "Loading Map Style...";

        mapStatus.classList.remove("d-none");

        map.setStyle(style, {
            diff: false
        });
    });

    refreshSavedLocations();
});