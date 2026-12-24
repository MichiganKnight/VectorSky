import {registerAircraftIcons} from "./aircraftIcons.js";
import {AircraftLabels, getAirlineLogoUrl} from "./aircraftLabels.js";

export class AircraftLayer {
    constructor(map, container, Popup) {
        this.map = map;
        this.container = container;

        this.sourceId = "vectorsky-aircraft";
        this.layerId = "vectorsky-aircraft-symbols";

        this.features = [];
        this.selectedHex = null;

        this.ready = false;
        this.timer = null;
        this.request = null;

        this.refreshMilliseconds = Number(container.dataset.aircraftRefreshMs || 20000);

        this.enabled = localStorage.getItem("vectorSky.aircraftEnabled") === "true";

        this.visibility = container.querySelector("[data-aircraft-visibility]");

        this.controls = container.querySelector("[data-aircraft-controls]");

        this.search = container.querySelector("[data-aircraft-search]");

        this.category = container.querySelector("[data-aircraft-category]");

        this.status = container.querySelector("[data-aircraft-status]");

        this.labels = new AircraftLabels(map, container, this.sourceId);

        this.popup = new Popup({
            offset: 15,
            closeButton: true,
            closeOnClick: true,
            className: "aircraft-popup"
        });

        this.popup.on("close", () => {
            this.selectedHex = null;
        });

        this.visibility.checked = this.enabled;

        this.bindEvents();
        this.updateControls();
    }

    bindEvents() {
        this.visibility.addEventListener("change", () => {
            this.setEnabled(this.visibility.checked);
        });

        this.search.addEventListener("input", () => {
            this.render();
        });

        this.category.addEventListener("change", () => {
            this.render();
        });

        this.map.on("moveend", () => {
            if (this.enabled && this.ready) {
                this.stopRequests();
                this.schedule(800);
            }
        });

        this.map.on("click", [this.layerId, this.labels.layerId], event => {
            const feature = event.features?.[0];

            if (!feature) {
                return;
            }

            this.selectedHex = feature.properties.hex;

            this.updatePopup();
        });

        this.map.on("mouseenter", this.layerId, () => {
            this.map.getCanvas().style.cursor = "pointer";
        });

        this.map.on("mouseleave", this.layerId, () => {
            this.map.getCanvas().style.cursor = "";
        });

        document.addEventListener("visibilitychange", () => {
            if (document.hidden) {
                this.stopRequests();
            } else if (this.ready && this.enabled) {
                this.refresh();
            }
        });

        document.addEventListener("vectorSky:unitSystemChanged", () => {
            this.updatePopup();
        });
    }

    setEnabled(enabled) {
        this.enabled = enabled;

        localStorage.setItem("vectorSky.aircraftEnabled", String(enabled));

        this.updateControls();

        if (enabled && this.ready) {
            this.refresh();
        } else {
            this.stopRequests();

            this.features = [];

            this.popup.remove();

            this.render();
        }
    }

    updateControls() {
        this.controls.classList.toggle("d-none", !this.enabled);

        if (this.map.getLayer(this.layerId)) {
            this.map.setLayoutProperty(this.layerId, "visibility", this.enabled ? "visible" : "none");
        }

        this.labels.setAircraftEnabled(this.enabled);
    }

    onStyleReady() {
        this.ready = true;

        registerAircraftIcons(this.map);

        if (!this.map.getSource(this.sourceId)) {
            this.map.addSource(this.sourceId, {
                type: "geojson",

                data: {
                    type: "FeatureCollection",
                    features: []
                },

                attribution: '<a href="https://adsb.lol/" target="_blank" rel="noopener noreferrer">adsb.lol</a>'
            });
        }

        if (!this.map.getLayer(this.layerId)) {
            this.map.addLayer({
                id: this.layerId,
                type: "symbol",
                source: this.sourceId,

                layout: {
                    "icon-image": [
                        "concat",
                        "vectorsky-aircraft-",
                        ["get", "icon"]
                    ],

                    "icon-size": [
                        "interpolate",
                        ["linear"],
                        ["zoom"],
                        6, 0.65,
                        10, 0.9,
                        14, 1.15
                    ],

                    "icon-rotate": [
                        "coalesce",
                        ["get", "heading"],
                        0
                    ],

                    "icon-rotation-alignment": "map",
                    "icon-allow-overlap": true,
                    "icon-ignore-placement": true
                }
            });
        }

        this.labels.onStyleReady(this.enabled);

        this.updateControls();
        this.render();

        if (this.enabled) {
            this.refresh();
        }
    }

    onStyleChanging() {
        this.ready = false;

        this.labels.onStyleChanging();

        this.stopRequests();

        this.popup.remove();
    }

    getViewport() {
        const center = this.map.getCenter().wrap();
        const bounds = this.map.getBounds();

        const distance = Math.max(
            center.distanceTo(bounds.getNorthEast()),
            center.distanceTo(bounds.getNorthWest()),
            center.distanceTo(bounds.getSouthEast()),
            center.distanceTo(bounds.getSouthWest())
        );

        const radius = Math.ceil(distance / 1852);

        return {
            latitude: center.lat,
            longitude: center.lng,
            radius: Math.max(25, Math.min(250, radius)),
            limited: radius > 235
        };
    }

    async refresh() {
        this.stopRequests();

        if (!this.ready || !this.enabled || document.hidden) {
            return;
        }

        if (this.map.getZoom() < 6) {
            this.features = [];

            this.render();

            this.status.textContent = "Zoom in to Load Nearby Aircraft";

            return;
        }

        const request = new AbortController();

        this.request = request;

        let nextDelay = this.refreshMilliseconds;

        try {
            const viewport = this.getViewport();

            const url = new URL(this.container.dataset.aircraftUrl, window.location.origin);

            url.searchParams.set("latitude", viewport.latitude);
            url.searchParams.set("longitude", viewport.longitude);
            url.searchParams.set("radius", viewport.radius);

            const response = await fetch(url, {
                signal: request.signal,
                cache: "no-store"
            });

            if (!response.ok) {
                throw new Error(`Aircraft API Returned ${response.status}`);
            }

            const result = await response.json();

            if (this.request !== request) {
                return;
            }

            this.features = result.features ?? [];

            this.render();

            const matching = this.getFilteredFeatures().length;

            const coverage = viewport.limited ? " - Coverage Limited to 250 NM" : "";

            this.status.textContent = result.isStale ? `${result.message ?? "Cached Aircraft Data"} - ${matching} Aircraft Found${coverage}` : `${matching} of ${this.features.length} Aircraft${coverage}`;

            if (result.retryAfterSeconds > 0) {
                nextDelay = Math.max(nextDelay, result.retryAfterSeconds * 1000);

                if (result.isStale && result.updatedAt) {
                    nextDelay = Math.min(nextDelay, 60000);
                }
            }
        } catch (error) {
            if (error.name !== "AbortError") {
                console.error("Unable to Load Aircraft:", error);

                this.features = [];

                this.render();

                this.status.textContent = "Aircraft Feed Temporarily Unavailable";
            }
        } finally {
            if (this.request === request) {
                this.request = null;

                this.schedule(nextDelay);
            }
        }
    }

    getFilteredFeatures() {
        const category = this.category.value;

        const search = this.search.value.trim().toUpperCase();

        return this.features.filter(feature => {
            const properties = feature.properties;

            if (category !== "all" && properties.role !== category) {
                return false;
            }

            if (!search) {
                return true;
            }

            return [
                properties.callsign,
                properties.hex,
                properties.registration,
                properties.aircraftType,
                properties.description,
                properties.airlineCode,
                properties.airlineName,
                properties.airlineShortName
            ].some(value => String(value ?? "").toUpperCase().includes(search));
        });
    }

    render() {
        const source = this.map.getSource(this.sourceId);

        if (!source) {
            return;
        }

        const features = this.enabled ? this.getFilteredFeatures() : [];

        this.labels.prepare(features);

        source.setData({
            type: "FeatureCollection",
            features
        });

        this.updatePopup();
    }

    updatePopup() {
        if (!this.selectedHex) {
            return;
        }

        const feature = this.getFilteredFeatures().find(item => item.properties.hex === this.selectedHex);

        if (!feature) {
            this.popup.remove();

            return;
        }

        const properties = feature.properties;

        const metric = vectorSkyState.getUnitSystem() === "metric";

        const altitude = properties.onGround ? "On Ground" : properties.altitudeFeet == null ? "Unavailable" : metric ? `${Math.round(properties.altitudeFeet * 0.3048).toLocaleString()} m` : `${Math.round(properties.altitudeFeet).toLocaleString()} ft`;

        const speed = properties.groundSpeedKnots == null ? "Unavailable" : metric ? `${Math.round(properties.groundSpeedKnots * 1.852)} km/h` : `${Math.round(properties.groundSpeedKnots)} kts`;

        const content = document.createElement("div");
        content.className = "aircraft-popup-content";

        const header = document.createElement("div");

        header.className = "aircraft-popup-header";

        const badge = document.createElement("div");

        badge.className = "aircraft-airline-badge";

        const fallback = document.createElement("span");

        fallback.textContent = properties.airlineCode || "—";

        badge.appendChild(fallback);

        const logoUrl = getAirlineLogoUrl(this.container, properties.airlineLogoFile);

        if (logoUrl) {
            const image = new Image();

            image.alt = properties.airlineName;

            image.onload = () => {
                badge.replaceChildren(image);
            };

            image.src = logoUrl;
        }

        const identity = document.createElement("div");

        identity.className = "aircraft-popup-identity";

        const airline = document.createElement("div");

        airline.className = "aircraft-popup-airline";

        airline.textContent = properties.airlineName || "Operator Unavailable";

        const title = document.createElement("h6");

        title.textContent = properties.callsign || properties.registration || properties.hex;

        identity.append(airline, title);

        if (properties.airlineCode) {
            const subtitle = document.createElement("div");

            subtitle.className = "aircraft-popup-subtitle";
            subtitle.textContent = "Callsign-based operator match";

            identity.appendChild(subtitle);
        }

        header.append(badge, identity);

        content.appendChild(header);

        const fields = {
            "Aircraft": properties.description || properties.aircraftType || "Unknown",

            "Type Code": properties.aircraftType || "Unknown",
            
            "Registration": properties.registration || "Unknown",
            "ICAO": properties.hex,
            "Category": properties.role,
            "Altitude": altitude,
            "Ground Speed": speed,

            "Track / Heading": properties.heading == null ? "Unavailable" : `${Math.round(properties.heading)}°`,
        };

        for (const [name, value] of Object.entries(fields)) {
            const row = document.createElement("div");
            const label = document.createElement("span");
            const detail = document.createElement("strong");

            row.className = "aircraft-popup-row";

            label.textContent = name;
            detail.textContent = value;

            row.append(label, detail);

            content.appendChild(row);
        }

        this.popup.setLngLat(feature.geometry.coordinates).setDOMContent(content);

        if (!this.popup.isOpen()) {
            this.popup.addTo(this.map);
        }
    }

    schedule(delay) {
        clearTimeout(this.timer);

        if (!this.enabled || !this.ready || document.hidden) {
            return;
        }

        this.timer = setTimeout(() => {
            this.refresh();
        }, delay);
    }

    stopRequests() {
        clearTimeout(this.timer);

        this.request?.abort();

        this.request = null;
    }
}