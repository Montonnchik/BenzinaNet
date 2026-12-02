
let map = null;
let markers = new Map();

// Координаты центра Воронежа: [долгота, широта]
const VORONEZH_CENTER = [39.2003, 51.6608];

function showError(message) {
    const errorElement = document.getElementById("map-error");

    errorElement.textContent = message;
    errorElement.hidden = false;
}

function hideError() {
    document.getElementById("map-error").hidden = true;
}

function initializeMap() {
    try {
        const apiKey = window.MAP_CONFIG?.apiKey;

        if (!apiKey || apiKey === "ВСТАВЬ_СЮДА_СВОЙ_API_КЛЮЧ_2ГИС") {
            showError("Не указан API-ключ 2ГИС.");
            return;
        }

        map = new mapgl.Map("map", {
            center: VORONEZH_CENTER,
            zoom: 12,
            key: apiKey
        });

        hideError();

        // Сообщаем C#, что карта готова.
        if (window.chrome?.webview) {
            window.chrome.webview.postMessage({
                type: "mapReady"
            });
        }

    } catch (error) {
        console.error("Ошибка создания карты:", error);
        showError("Не удалось создать карту 2ГИС.");
    }
}

function updateStations(stations) {
    if (!map) {
        console.error("Карта ещё не загружена.");
        return;
    }

    // Удаляем старые маркеры.
    for (const marker of markers.values()) {
        marker.destroy();
    }

    markers.clear();

    // Добавляем актуальные АЗС.
    for (const station of stations) {
        const latitude = Number(station.latitude);
        const longitude = Number(station.longitude);

        if (
            !Number.isInteger(Number(station.id)) ||
            !Number.isFinite(latitude) ||
            !Number.isFinite(longitude) ||
            latitude < -90 ||
            latitude > 90 ||
            longitude < -180 ||
            longitude > 180
        ) {
            console.warn("Пропущена АЗС с некорректными координатами:", station);
            continue;
        }

        if (station.isActive === false) {
            continue;
        }

        const marker = new mapgl.Marker(map, {
            coordinates: [longitude, latitude]
        });

        marker.on("click", () => {
            if (window.chrome?.webview) {
                window.chrome.webview.postMessage({
                    type: "stationSelected",
                    stationId: Number(station.id)
                });
            }
        });

        markers.set(Number(station.id), marker);
    }
}

// Принимаем сообщения от C#.
if (window.chrome?.webview) {
    window.chrome.webview.addEventListener("message", (event) => {
        const message = event.data;

        if (message.type === "updateStations") {
            updateStations(message.stations);
        }
    });
}

window.addEventListener("load", initializeMap);
