// Leaflet map with the game coords, y goes up so it's the lat and x is the lng
// based on the Leaflet tutorial for maps that aren't of the real world
// https://leafletjs.com/examples/crs-simple/crs-simple.html

// community map from GTADB recoloured to match the site, the bounds are in the same coords as the places
const mapBounds = [[-8000, -10600], [10000, 4000]];
const mapCredit = "Map: Yanis v16 community map via <a href=\"https://gtadb.org\">GTADB</a>, CC BY 4.0";

window.leonidaMap = {
    map: null,
    miniMap: null,
    discoveryLayer: null,
    newMarker: null,
    colours: {},
    markers: {},

    // page is the Blazor page, map clicks get sent to its MapClicked method
    start: function (regions, places, discoveries, page) {
        if (this.map) {
            this.map.remove();
        }

        // maxBounds stops you dragging the map away from Leonida
        this.map = L.map("map", {
            crs: L.CRS.Simple,
            minZoom: -6,
            maxZoom: 1,
            zoomControl: false,
            maxBounds: mapBounds,
            maxBoundsViscosity: 1.0
        });
        this.map.attributionControl.setPrefix(false);
        L.control.zoom({ position: "bottomright" }).addTo(this.map);

        L.imageOverlay("images/leonida-map.webp", mapBounds, { attribution: mapCredit }).addTo(this.map);
        this.map.fitBounds(mapBounds);

        // can't zoom out more than the whole map
        this.map.setMinZoom(this.map.getZoom());

        this.colours = {};

        regions.forEach(region => {
            this.colours[region.slug] = region.colour;

            L.marker([region.centreY, region.centreX], {
                icon: diamond("region-marker", region.colour)
            }).bindTooltip(region.name, { direction: "top" }).addTo(this.map);
        });

        // the invisible border makes the small dots easier to hover
        places.forEach(place => {
            L.circleMarker([place.y, place.x], {
                radius: 3,
                weight: 8,
                opacity: 0,
                fillColor: this.colours[place.regionSlug],
                fillOpacity: 0.9
            }).bindTooltip(place.name).addTo(this.map);
        });

        this.discoveryLayer = L.layerGroup().addTo(this.map);
        this.showDiscoveries(discoveries);

        // only clicks on the map itself can be a new post
        this.map.on("click", e => {
            if (L.latLngBounds(mapBounds).contains(e.latlng)) {
                page.invokeMethodAsync("MapClicked", e.latlng.lng, e.latlng.lat);
            }
        });
    },

    showDiscoveries: function (discoveries) {
        this.discoveryLayer.clearLayers();
        this.markers = {};

        discoveries.forEach(discovery => {
            // textContent so a title can't add html to the page
            const popup = document.createElement("div");
            popup.className = "map-popup";

            if (discovery.photoUrl) {
                const photo = document.createElement("img");
                photo.src = discovery.photoUrl;
                photo.alt = discovery.title;
                popup.append(photo);
            }

            const title = document.createElement("strong");
            title.textContent = discovery.title;
            const link = document.createElement("a");
            link.href = "discoveries/" + discovery.id;
            link.textContent = "Open";
            popup.append(title, document.createElement("br"), link);

            // same colour as its region
            const marker = L.marker([discovery.y, discovery.x], {
                icon: diamond("discovery-marker", this.colours[discovery.regionSlug])
            }).bindPopup(popup).addTo(this.discoveryLayer);

            // kept by id so On the map can find it
            this.markers[discovery.id] = marker;
        });
    },

    // On the map from a card, zooms in and opens the popup
    focus: function (id) {
        const marker = this.markers[id];

        if (marker) {
            this.map.setView(marker.getLatLng(), -2);
            marker.openPopup();
        }
    },

    // from the region list on the map page
    goTo: function (x, y) {
        this.map.flyTo([y, x], -3);
    },

    // orange diamond where the new post is going, the map moves so the form doesn't cover it
    showNewMarker: function (x, y) {
        this.clearNewMarker();
        this.newMarker = L.marker([y, x], {
            icon: diamond("discovery-marker", "#FF9F43")
        }).addTo(this.map);
        this.map.panTo([y, x]);
    },

    clearNewMarker: function () {
        if (this.newMarker) {
            this.newMarker.remove();
            this.newMarker = null;
        }
    },

    // small map on the discovery page with only that one on it
    showMini: function (x, y, colour) {
        if (this.miniMap) {
            this.miniMap.remove();
        }

        this.miniMap = L.map("mini-map", {
            crs: L.CRS.Simple,
            minZoom: -6,
            maxZoom: 1,
            zoomControl: false,
            dragging: false,
            scrollWheelZoom: false,
            doubleClickZoom: false
        });
        this.miniMap.attributionControl.setPrefix(false);

        L.imageOverlay("images/leonida-map.webp", mapBounds, { attribution: mapCredit }).addTo(this.miniMap);
        this.miniMap.setView([y, x], -3);

        L.marker([y, x], {
            icon: diamond("discovery-marker", colour)
        }).addTo(this.miniMap);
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
