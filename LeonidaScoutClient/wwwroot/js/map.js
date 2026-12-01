// Leaflet map with the game coords, y goes up so it's the lat and x is the lng
window.leonidaMap = {
    map: null,
    discoveryLayer: null,
    newMarker: null,

    // page is the Blazor page, map clicks get sent to its MapClicked method
    start: function (regions, places, discoveries, page) {
        if (this.map) {
            this.map.remove();
        }

        this.map = L.map("map", {
            crs: L.CRS.Simple,
            minZoom: -6,
            maxZoom: 1,
            zoomControl: false
        });
        this.map.attributionControl.setPrefix(false);
        L.control.zoom({ position: "bottomright" }).addTo(this.map);

        // community map from GTADB recoloured to match the site, the bounds are in the same coords as the places
        const bounds = [[-8000, -10600], [10000, 4000]];
        L.imageOverlay("images/leonida-map.webp", bounds, {
            attribution: "Map: Yanis v16 community map via <a href=\"https://gtadb.org\">GTADB</a>, CC BY 4.0"
        }).addTo(this.map);
        this.map.fitBounds(bounds);

        const colours = {};

        regions.forEach(region => {
            colours[region.slug] = region.colour;

            L.marker([region.centreY, region.centreX], {
                icon: diamond("region-marker", region.colour)
            }).bindTooltip(region.name, { direction: "top" }).addTo(this.map);
        });

        places.forEach(place => {
            L.circleMarker([place.y, place.x], {
                radius: 2,
                stroke: false,
                fillColor: colours[place.regionSlug],
                fillOpacity: 0.9
            }).bindTooltip(place.name).addTo(this.map);
        });

        this.discoveryLayer = L.layerGroup().addTo(this.map);
        this.showDiscoveries(discoveries);

        this.map.on("click", e => {
            page.invokeMethodAsync("MapClicked", e.latlng.lng, e.latlng.lat);
        });
    },

    showDiscoveries: function (discoveries) {
        this.discoveryLayer.clearLayers();

        discoveries.forEach(discovery => {
            // textContent so a title can't add html to the page
            const popup = document.createElement("div");
            const title = document.createElement("strong");
            title.textContent = discovery.title;
            const link = document.createElement("a");
            link.href = "discoveries/" + discovery.id;
            link.textContent = "Open";
            popup.append(title, document.createElement("br"), link);

            L.marker([discovery.y, discovery.x], {
                icon: diamond("discovery-marker", "#FF7A8A")
            }).bindPopup(popup).addTo(this.discoveryLayer);
        });
    },

    // orange diamond where the new post is going
    showNewMarker: function (x, y) {
        this.clearNewMarker();
        this.newMarker = L.marker([y, x], {
            icon: diamond("discovery-marker", "#FF9F43")
        }).addTo(this.map);
    },

    clearNewMarker: function () {
        if (this.newMarker) {
            this.newMarker.remove();
            this.newMarker = null;
        }
    }
};

// square turned 45 degrees, the colour comes from the region
function diamond(className, colour) {
    return L.divIcon({
        className: "",
        html: "<div class=\"" + className + "\" style=\"background:" + colour + "\"></div>",
        iconSize: [22, 22]
    });
}
