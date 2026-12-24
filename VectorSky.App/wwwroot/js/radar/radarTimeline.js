import { RadarLayers } from "./radarLayers.js";

export class RadarTimeline {

    constructor(map, container) {
        this.container = container;

        this.frames = [];

        this.index = 0;

        this.playing = false;
        this.followLatest = true;

        this.timer = null;
        this.request = null;

        this.frameVersion = 0;
        this.lastFetchedAt = 0;

        this.refreshMilliseconds = Number(container.dataset.refreshMinutes || 3) * 60 * 1000;

        this.animationMilliseconds = Number(container.dataset.animationInterval || 700);

        this.visibility = container.querySelector("[data-radar-visibility]");

        this.playButton = container.querySelector("[data-radar-play]");

        this.latestButton = container.querySelector("[data-radar-latest]");

        this.slider = container.querySelector("[data-radar-slider]");

        this.opacitySlider = container.querySelector("[data-radar-opacity]");

        this.opacityValue = container.querySelector("[data-radar-opacity-value]");

        this.timeLabel = container.querySelector("[data-radar-time]");

        this.kindLabel = container.querySelector("[data-radar-kind]");

        this.nowcastLabel = container.querySelector("[data-radar-nowcast-label]");

        this.status = container.querySelector("[data-radar-status]");

        this.visible = localStorage.getItem("vectorSky.radarEnabled") !== "false";

        this.opacity = Number(container.dataset.defaultOpacity);

        this.layers = new RadarLayers(map, container.dataset.tileBaseUrl, Number(container.dataset.maxRadarZoom), this.opacity);

        this.visibility.checked = this.visible;

        this.opacitySlider.value = Math.round(this.opacity * 100);

        this.updateOpacity();

        this.layers.setVisible(this.visible);

        this.bindEvents();

        this.updateControls();

        if (!this.visible) {
            this.status.textContent = "Weather Radar Disabled";
        }

        this.timeZone = "UTC";
    }

    bindEvents() {
        this.visibility.addEventListener("change", () => {
            this.setVisible(this.visibility.checked);
        });

        this.opacitySlider.addEventListener("input", () => {
            this.updateOpacity();
        });

        this.slider.addEventListener("input", () => {
            this.pause();

            this.followLatest = false;

            this.showFrame(Number(this.slider.value));
        });

        this.latestButton.addEventListener("click", () => {
            this.pause();

            this.followLatest = true;

            this.showFrame(this.getLatestObservedIndex());
        });

        this.playButton.addEventListener("click", () => {
            if (this.playing) {
                this.pause();
            } else {
                this.play();
            }
        });

        document.addEventListener("visibilitychange", () => {
            if (document.hidden) {
                this.pause();
            } else {
                this.checkRefresh();
            }
        });

        setInterval(() => {
            this.checkRefresh();
        }, 30000);
    }

    setVisible(visible) {
        this.visible = visible;

        localStorage.setItem("vectorSky.radarEnabled", String(visible));

        this.layers.setVisible(visible);

        if (!visible) {
            this.frameVersion++;

            this.pause();

            this.request?.abort();

            this.request = null;

            this.timeLabel.textContent = "--";
            this.kindLabel.textContent = "";

            this.status.textContent = "Weather Radar Disabled";
        } else {
            this.refreshMetadata();
        }

        this.updateControls();
    }

    updateOpacity() {
        this.opacity = Number(this.opacitySlider.value) / 100;

        this.opacityValue.textContent = `${this.opacitySlider.value}%`;

        this.layers.setOpacity(this.opacity);
    }

    async refreshMetadata() {
        if (!this.visible || document.hidden || this.request) {
            return;
        }

        const request = new AbortController();

        this.request = request;

        try {
            const response = await fetch(this.container.dataset.framesUrl,
                {
                    signal: request.signal,
                    cache: "no-store"
                });

            if (!response.ok) {
                throw new Error(`Radar Metadata Returned ${response.status}`);
            }

            const result = await response.json();

            if (request.signal.aborted) {
                return;
            }

            const previous = this.frames[this.index];

            const generation = result.catalog.generatedTimestamp;

            this.frames = result.catalog.frames.map(frame => ({
                ...frame,
                generation
            }));

            if (this.frames.length === 0) {
                throw new Error("No Radar Frames Available");
            }

            this.lastFetchedAt = Date.now();

            let nextIndex = this.getLatestObservedIndex();

            if (!this.followLatest && previous) {
                const index = this.frames.findIndex(frame => frame.timestamp === previous.timestamp && frame.isNowcast === previous.isNowcast);

                if (index >= 0) {
                    nextIndex = index;
                }
            }

            const observedCount = this.frames.filter(frame => !frame.isNowcast).length;

            const nowcastCount = this.frames.length - observedCount;

            const observedPercentage = nowcastCount > 0 && this.frames.length > 1 ? ((observedCount - 0.5) / (this.frames.length - 1)) * 100 : 100;

            this.slider.style.setProperty("--radar-observed-end", `${Math.max(0, Math.min(100, observedPercentage))}%`);

            this.slider.max = String(this.frames.length - 1);

            this.nowcastLabel.textContent = nowcastCount > 0 ? `${nowcastCount} Nowcast Frames` : "Nowcast Unavailable";

            this.status.textContent = result.isStale ? "Showing Cached Radar Metadata" : `${observedCount} Observed · ${nowcastCount} Nowcast`;

            this.metadataStatus = this.status.textContent;

            this.updateControls();

            await this.showFrame(nextIndex);
        } catch (error) {
            if (error.name !== "AbortError" && !request.signal.aborted) {
                console.error("Unable to Load Radar Metadata:", error);

                this.lastFetchedAt = Date.now();

                this.status.textContent = "Radar Metadata Temporarily Unavailable";

                this.metadataStatus = this.status.textContent;
            }
        } finally {
            if (this.request === request) {
                this.request = null;
            }
        }
    }

    getLatestObservedIndex() {
        return Math.max(0, this.frames.findLastIndex(frame => !frame.isNowcast));
    }

    async showFrame(index) {
        clearTimeout(this.timer);

        const version = ++this.frameVersion;

        const frame = this.frames[index];

        if (!frame || !this.visible) {
            return;
        }

        this.index = index;

        this.slider.value = String(index);

        if (!this.layers.styleReady) {
            return;
        }

        this.status.textContent = "Loading Radar Frame...";

        const loaded = await this.layers.showFrame(frame);

        if (version !== this.frameVersion) {
            return;
        }

        if (!loaded) {
            this.pause();

            const previous = this.layers.current?.frame;

            this.timeLabel.textContent = previous ? this.formatTime(previous.timestamp) : "--";

            this.kindLabel.textContent = previous ? (previous.isNowcast ? "Nowcast" : "Observed") : "";

            this.status.textContent = "Selected Frame Could Not Be Loaded";

            return;
        }

        this.timeLabel.textContent = this.formatTime(frame.timestamp);

        this.kindLabel.textContent = frame.isNowcast ? "Nowcast (Forecast)" : "Observed Radar";

        this.kindLabel.classList.toggle("is-nowcast", frame.isNowcast);

        this.status.textContent = this.metadataStatus ?? "";

        if (this.playing) {
            this.timer = setTimeout(() => {
                this.showFrame((this.index + 1) % this.frames.length);
            }, this.animationMilliseconds);
        }
    }

    formatTime(timestamp) {
        return new Date(timestamp * 1000).toLocaleString("en-US", {
            month: "short",
            day: "numeric",
            hour: "numeric",
            minute: "2-digit",
            timeZone: this.timeZone,
            timeZoneName: "short"
        });
    }

    play() {
        if (!this.visible || this.frames.length < 2) {
            return;
        }

        const startIndex = this.followLatest ? 0 : this.index;

        this.followLatest = false;

        this.playing = true;

        this.updateControls();

        this.showFrame(startIndex);
    }

    pause() {
        this.playing = false;

        clearTimeout(this.timer);

        this.updateControls();
    }

    updateControls() {
        this.container.dataset.radarEnabled = String(this.visible);
        
        const available = this.visible && this.frames.length > 0;

        this.playButton.disabled = !available || this.frames.length < 2;

        this.latestButton.disabled = !available;

        this.slider.disabled = !available;

        this.opacitySlider.disabled = !this.visible;

        const icon = this.playButton.querySelector("i");

        icon.className = this.playing ? "bi bi-pause-fill" : "bi bi-play-fill";

        this.playButton.setAttribute("aria-label", this.playing ? "Pause Radar Animation" : "Play Radar Animation");
    }

    onStyleChanging() {
        this.frameVersion++;

        clearTimeout(this.timer);

        this.layers.resetStyle();
    }

    onStyleReady() {
        this.layers.setStyleReady();

        if (!this.visible) {
            return;
        }

        if (this.frames.length > 0) {
            this.showFrame(this.index);
        } else {
            this.refreshMetadata();
        }
    }

    checkRefresh() {
        if (!this.visible || document.hidden || this.request) {
            return;
        }

        if (Date.now() - this.lastFetchedAt >= this.refreshMilliseconds) {
            this.refreshMetadata();
        }
    }

    setTimeZone(timeZone) {
        if (!timeZone || typeof timeZone !== "string") {
            return false;
        }

        try {
            new Intl.DateTimeFormat("en-US", {
                timeZone
            });
        } catch {
            return false;
        }

        this.timeZone = timeZone;

        const frame = this.layers.current?.frame;

        if (frame) {
            this.timeLabel.textContent = this.formatTime(frame.timestamp);
        }

        return true;
    }
}