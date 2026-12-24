export class RadarLayers {
    constructor(map, tileBaseUrl, maximumZoom, opacity) {
        this.map = map;

        this.tileBaseUrl = tileBaseUrl;

        this.maximumZoom = maximumZoom;

        this.opacity = opacity;

        this.visible = true;
        this.styleReady = false;

        this.current = null;
        this.pending = null;

        this.sequence = 0;
    }

    setStyleReady() {
        this.styleReady = true;
    }

    resetStyle() {
        this.clear();

        this.styleReady = false;
    }

    setVisible(visible) {
        this.visible = visible;

        if (!visible) {
            this.clear();
        }
    }

    setOpacity(opacity) {
        const value = Number(opacity);

        if (!Number.isFinite(value)) {
            return;
        }

        this.opacity = Math.max(0, Math.min(1, value));

        if (!this.current) {
            return;
        }

        const layer = this.map.getLayer(this.current.id);

        if (!layer || layer.type !== "raster") {
            return;
        }

        this.map.setPaintProperty(this.current.id, "raster-opacity", this.opacity);
    }
    
    async showFrame(frame) {
        if (!this.visible || !this.styleReady) {
            return false;
        }

        const revision = frame.isNowcast ? frame.generation : "observed";
        
        const key = `${frame.timestamp}:${revision}`;
        
        if (this.current?.key === key && this.map.getLayer(this.current.id)) {
            return true;
        }
        
        this.cancelPending();
        
        const entry = {
            id: `vectorsky-radar-${++this.sequence}`,
            key,
            frame,
            controller: new AbortController()
        };
        
        this.pending = entry;
        
        const kind = frame.isNowcast ? "nowcast" : "observed";
        
        const baseUrl = new URL(this.tileBaseUrl, window.location.origin).href;
        
        const tileUrl = `${baseUrl}${kind}/${frame.timestamp}/{z}/{x}/{y}.png` + (frame.isNowcast ? `?revision=${frame.generation}` : "");
        
        try {
            this.map.addSource(entry.id, {
                type: "raster",
                tiles: [tileUrl],
                tileSize: 256,
                scheme: "xyz",
                maxzoom: this.maximumZoom,
                attribution: '<a href="https://librewxr.net/" target="_blank" rel="noopener noreferrer">LibreWXR</a>'
            });
            
            const labelLayer = this.map.getStyle().layers.find(layer => layer.type === "symbol");

            this.map.addLayer({
                id: entry.id,
                type: "raster",
                source: entry.id,

                paint: {
                    "raster-opacity": 0.001,
                    "raster-fade-duration": 0,

                    "raster-opacity-transition": {
                        duration: 0,
                        delay: 0
                    }
                }
            }, labelLayer?.id);
            
            const loaded = await this.waitForSource(entry.id, entry.controller.signal);
            
            if (this.pending !== entry) {
                return false;
            }
            
            this.pending = null;
            
            if (!loaded || !this.visible || !this.styleReady) {
                this.removeFrame(entry);
                
                return false;
            }
            
            const layer = this.map.getLayer(entry.id);
            
            if (!layer || layer.type !== "raster") {
                this.removeFrame(entry);
                
                return false;           
            }

            this.map.setPaintProperty(entry.id, "raster-opacity", this.opacity);
            
            this.removeFrame(this.current);
            
            this.current = entry;
            
            return true;
        } catch (error) {
            console.error("Unable to Render Radar Frame:", error);
            
            this.removeFrame(entry);
            
            if (this.pending === entry) {
                this.pending = null;
            }
            
            return false;
        }
    }

    waitForSource(sourceId, signal) {
        return new Promise(resolve => {
            let completed = false;
            
            function finish(success) {
                if (completed) {
                    return;
                }
                
                completed = true;
                
                clearTimeout(timeout);

                map.off("sourcedata", onSourceData);
                map.off("idle", onIdle);
                map.off("error", onError);

                signal.removeEventListener("abort", onAbort);

                resolve(success);
            }

            const map = this.map;
            
            function checkLoaded() {
                if (map.getSource(sourceId) && map.isSourceLoaded(sourceId)) {
                    finish(true);
                }
            }
            
            function onSourceData(event) {
                if (event.sourceId === sourceId && event.sourceDataType !== "metadata") {
                    checkLoaded();
                }
            }
            
            function onIdle() {
                checkLoaded();
            }
            
            function onError(event) {
                if (event.sourceId === sourceId) {
                    finish(false);
                }
            }
            
            function onAbort() {
                finish(false);
            }
            
            const timeout = setTimeout(() => finish(false), 8000);

            map.on("sourcedata", onSourceData);
            map.on("idle", onIdle);
            map.on("error", onError);
            
            signal.addEventListener("abort", onAbort, {
                once: true
            });
            
            if (signal.aborted) {
                finish(false);
            }
        });
    }
    
    cancelPending() {
        if (!this.pending) {
            return;
        }
        
        const entry = this.pending;
        
        this.pending = null;
        
        entry.controller.abort();
        
        this.removeFrame(entry);
    }
    
    removeFrame(entry) {
        if (!entry) {
            return;
        }

        if (this.map.getLayer(entry.id)) {
            this.map.removeLayer(entry.id);
        }

        if (this.map.getSource(entry.id)) {
            this.map.removeSource(entry.id);
        }
    }
    
    clear() {
        this.cancelPending();
        
        this.removeFrame(this.current);
        
        this.current = null;
    }
}