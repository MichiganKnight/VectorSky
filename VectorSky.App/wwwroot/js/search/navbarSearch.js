document.addEventListener("DOMContentLoaded", () => {
    const search = document.querySelector("[data-navbar-search]");
    
    if (!search) {
        return;
    }
    
    const input = search.querySelector("[data-navbar-search-input]");
    const resultsContainer = search.querySelector("[data-navbar-search-results]");
    
    if (!input || !resultsContainer) {
        return;
    }
    
    let debounceTimer = null;
    let requestController = null;
    
    input.addEventListener("input", () => {
        cancelSearch();
        
        const query = input.value.trim();
        
        hideResults();
        
        if (query.length < 2) {
            return;
        }
        
        debounceTimer = setTimeout(() => loadSuggestions(query), 350);
    });
    
    search.addEventListener("submit", event => {
        event.preventDefault();
        
        cancelSearch();
        
        const query = input.value.trim();
        
        if (query.length >= 2) {
            loadSuggestions(query);
        }
    });
    
    document.addEventListener("click", event => {
        if (!search.contains(event.target)) {
            cancelSearch();
            hideResults();
        }
    });
    
    search.addEventListener("keydown", event => {
        if (event.key === "Escape") {
            cancelSearch();
            hideResults();
            input.focus();
        }
    });
    
    async function loadSuggestions(query) {
        cancelSearch();
        
        const controller = new AbortController();
        
        requestController = controller;
        
        renderMessage("Searching Locations...");
        
        try {
            const url = new URL(search.action);
            
            url.searchParams.set("q", query);
            
            const response = await fetch(url, {
                signal: controller.signal
            });
            
            if (!response.ok) {
                throw new Error(`Search Returned ${response.status}`);
            }
            
            const data = await response.json();
            
            if (controller.signal.aborted || input.value.trim() !== query) {
                return;
            }
            
            renderSuggestions(data.results ?? []);
        } catch (error) {
            if (error.name !== "AbortError" && !controller.signal.aborted) {
                console.error("Unable to Load Suggestions:", error);
                
                renderMessage("Location Search Is Temporarily Unavailable");
            }
        } finally {
            if (requestController === controller) {
                requestController = null;
            }
        }
    }
    
    function renderSuggestions(results) {
        resultsContainer.replaceChildren();
        
        if (results.length === 0) {
            renderMessage("No Matching Locations");
            
            return;
        }
        
        results.forEach(result => {
            resultsContainer.appendChild(createSuggestion(result));
        });
        
        resultsContainer.classList.remove("d-none");
    }
    
    function createSuggestion(location) {
        const button = document.createElement("button");
        button.type = "button";
        button.className = "navbar-search-result";
        
        const icon = document.createElement("i");
        icon.className = "bi bi-geo-alt-fill";
        
        const content = document.createElement("div");
        content.className = "navbar-search-result-content";
        
        const name = document.createElement("div");
        name.className = "navbar-search-result-name";
        name.textContent = location.displayName;
        
        const subtitle = document.createElement("div");
        subtitle.className = "navbar-search-result-meta";
        subtitle.textContent = vectorSkyState.getLocationSubtitle(location);
        
        content.append(name, subtitle);
        
        button.append(icon, content);
        
        button.addEventListener("click", () => {
            vectorSkyState.setActiveLocation(location);
            
            input.value = "";
            
            cancelSearch();
            hideResults();
        });
        
        return button;
    }
    
    function renderMessage(message) {
        const element = document.createElement("div");
        element.className = "navbar-search-empty";
        element.textContent = message;
        
        resultsContainer.replaceChildren(element);
        
        resultsContainer.classList.remove("d-none");
    }
    
    function hideResults() {
        resultsContainer.classList.add("d-none");
    }
    
    function cancelSearch() {
        clearTimeout(debounceTimer);
        
        requestController?.abort();
        
        requestController = null;
    }
});