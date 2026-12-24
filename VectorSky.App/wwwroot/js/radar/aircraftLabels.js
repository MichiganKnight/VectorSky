export function getAirlineLogoUrl(container, filename) {
    if (!filename || !/^[A-Z]{3}\.png$/.test(filename)) {
        return null;
    }

    const base = new URL(container.dataset.airlineLogoBase, window.location.origin);

    return new URL(filename, base).href;
}

function createBadgeImage(code, logo = null) {
    const canvas = document.createElement("canvas");

    canvas.width = 64;
    canvas.height = 64;

    const context = canvas.getContext("2d");

    context.beginPath();
    context.roundRect(2, 2, 60, 60, 10);

    context.fillStyle = "#FFFFFF";
    context.fill();

    context.strokeStyle = "#AAB4C0";
    context.lineWidth = 2;
    context.stroke();

    if (logo) {
        const scale = Math.min(54 / logo.naturalWidth, 48 / logo.naturalHeight);

        const width = logo.naturalWidth * scale;
        const height = logo.naturalHeight * scale;

        context.drawImage(logo, (64 - width) / 2, (64 - height) / 2, width, height);
    } else {
        context.font = "bold 19px Arial";
        context.fillStyle = "#26364A";
        context.textAlign = "center";
        context.textBaseline = "middle";

        context.fillText(code || "—", 32, 33);
    }

    return context.getImageData(0, 0, 64, 64);
}

export class AircraftLabels {
    constructor(map, container, sourceId) {
        this.map = map;
        this.container = container;
        this.sourceId = sourceId;

        this.layerId = "vectorsky-aircraft-labels";

        this.ready = false;
        this.aircraftEnabled = false;
        this.styleVersion = 0;

        this.registered = new Set();
        this.logoCache = new Map();

        this.checkbox = container.querySelector("[data-aircraft-labels]");

        this.checkbox.checked = localStorage.getItem("vectorSky.aircraftLabels") !== "false";

        this.checkbox.addEventListener("change", () => {
            localStorage.setItem("vectorSky.aircraftLabels", String(this.checkbox.checked));

            this.updateVisibility();
        });
    }

    onStyleReady(aircraftEnabled) {
        this.ready = true;
        this.styleVersion++;

        this.aircraftEnabled = aircraftEnabled;
        this.registered.clear();

        const dark = document.documentElement.dataset.theme === "dark";

        const layers = this.map.getStyle().layers;

        const fontLayer = layers.find(layer => layer.type === "symbol" && Array.isArray(layer.layout?.["text-font"]) && layer.layout["text-font"].every(font => typeof font === "string"));

        const fonts = fontLayer?.layout["text-font"] ?? ["Noto Sans Regular"];

        this.map.addLayer({
            id: this.layerId,
            type: "symbol",
            source: this.sourceId,

            // Hide labels at continental and worldwide zoom levels.
            minzoom: 7,

            filter: [
                "any",
                ["!=", ["get", "callsign"], ""],
                ["!=", ["get", "registration"], ""]
            ],

            layout: {
                "icon-image": [
                    "concat",
                    "vectorsky-airline-",

                    [
                        "case",
                        ["==", ["get", "airlineCode"], ""],
                        "unknown",
                        ["get", "airlineCode"]
                    ]
                ],

                "icon-size": 0.65,
                "icon-anchor": "left",
                "icon-offset": [26, 0],
                "icon-rotation-alignment": "viewport",

                "text-field": [
                    "case",

                    ["!=", ["get", "airlineName"], ""],

                    [
                        "concat",
                        ["get", "airlineShortName"],
                        "\n",
                        ["get", "callsign"]
                    ],

                    [
                        "case",
                        ["!=", ["get", "callsign"], ""],
                        ["get", "callsign"],
                        ["get", "registration"]
                    ]
                ],

                "text-font": fonts,
                "text-size": 11,
                "text-anchor": "left",
                "text-offset": [3.6, 0],
                "text-justify": "left",
                "text-rotation-alignment": "viewport",

                "icon-allow-overlap": false,
                "text-allow-overlap": false,

                "icon-optional": true,
                "text-optional": false
            },

            paint: {
                "text-color": dark ? "#EDF4FC" : "#182536",

                "text-halo-color": dark ? "#111820" : "#FFFFFF",

                "text-halo-width": 1.5,
                "text-halo-blur": 0
            }
        });

        this.updateVisibility();
    }

    onStyleChanging() {
        this.ready = false;
        this.styleVersion++;
    }

    setAircraftEnabled(enabled) {
        this.aircraftEnabled = enabled;

        this.updateVisibility();
    }

    updateVisibility() {
        if (!this.ready || !this.map.getLayer(this.layerId)) {
            return;
        }

        const visible = this.aircraftEnabled && this.checkbox.checked;

        this.map.setLayoutProperty(this.layerId, "visibility", visible ? "visible" : "none");
    }

    loadLogo(filename) {
        if (this.logoCache.has(filename)) {
            return this.logoCache.get(filename);
        }

        const promise = new Promise(resolve => {
            const url = getAirlineLogoUrl(this.container, filename);

            if (!url) {
                resolve(null);
                return;
            }

            const image = new Image();

            image.onload = () => resolve(image);
            image.onerror = () => resolve(null);

            image.src = url;
        });

        this.logoCache.set(filename, promise);

        return promise;
    }

    prepare(features) {
        if (!this.ready) {
            return;
        }

        const version = this.styleVersion;

        for (const feature of features) {
            const properties = feature.properties;

            const code = properties.airlineCode || "";
            const id = `vectorsky-airline-${code || "unknown"}`;

            if (this.registered.has(id)) {
                continue;
            }

            this.registered.add(id);

            if (!this.map.hasImage(id)) {
                this.map.addImage(id, createBadgeImage(code), {
                    pixelRatio: 2
                });
            }

            if (!properties.airlineLogoFile) {
                continue;
            }

            this.loadLogo(properties.airlineLogoFile).then(image => {
                if (!image || !this.ready || this.styleVersion !== version || !this.map.hasImage(id)) {
                    return;
                }

                this.map.updateImage(id, createBadgeImage(code, image));
            });
        }
    }
}