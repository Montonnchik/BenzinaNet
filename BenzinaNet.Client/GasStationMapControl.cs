
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using BenzinaNet.Client.Models;

namespace BenzinaNet.Client {
    public class GasStationMapControl : UserControl {
        private readonly WebView2 _webView;
        private List<GasStationResponse> _pendingStations = new();
        private bool _isMapReady;
        private bool _initializationStarted;

        public event Action<int>? StationSelected;
        public event Action<string>? ErrorOccurred;

        public GasStationMapControl() {
            _webView = new WebView2
            {
                Dock = DockStyle.Fill
            };

            Controls.Add(_webView);
            Dock = DockStyle.Fill;
            Load += async (_, _) =>
            {
                if (_initializationStarted) return;
                _initializationStarted = true;
                await InitializeAsync();
            };
        }


        private async Task InitializeAsync() {
            try {
                string mapFolder = Path.Combine(
                    AppContext.BaseDirectory,
                    "Map"
                );

                string indexFile = Path.Combine(
                    mapFolder,
                    "index.html"
                );

                if (!File.Exists(indexFile)) {
                    throw new FileNotFoundException(
                        "Не найден файл Map/index.html",
                        indexFile
                    );
                }

                await _webView.EnsureCoreWebView2Async();

                _webView.CoreWebView2.WebMessageReceived +=
                    CoreWebView2_WebMessageReceived;

                _webView.CoreWebView2.NavigationCompleted +=
                    (sender, e) => {
                        if (!e.IsSuccess) {
                            ReportError(
                                "Не удалось загрузить страницу карты. " +
                                "Проверьте наличие файлов карты и подключение к интернету."
                            );
                        }
                    };

                _webView.CoreWebView2
                    .SetVirtualHostNameToFolderMapping(
                        "appassets.example",
                        mapFolder,
                        CoreWebView2HostResourceAccessKind.Allow
                    );

                _webView.CoreWebView2.Navigate(
                    "https://appassets.example/index.html"
                );
            }
            catch (Exception ex) {
                ReportError(
                    "Не удалось запустить карту: " + ex.Message
                );
            }
        }


        public void SetStations(IEnumerable<GasStationResponse> stations) {
            _pendingStations = stations
                .Where(s =>
                    s != null &&
                    double.IsFinite(s.Latitude) &&
                    double.IsFinite(s.Longitude) &&
                    s.Latitude >= -90 &&
                    s.Latitude <= 90 &&
                    s.Longitude >= -180 &&
                    s.Longitude <= 180
                )
                .ToList();

            if (_isMapReady) {
                SendStationsToMap();
            }
        }

        private void SendStationsToMap() {
            try {
                var message = new
                {
                    type = "updateStations",
                    stations = _pendingStations.Select(s => new
                    {
                        id = s.Id,
                        name = s.Name,
                        address = s.Address,
                        latitude = s.Latitude,
                        longitude = s.Longitude,
                        isActive = s.IsActive
                    })
                };

                string json = JsonSerializer.Serialize(message);

                _webView.CoreWebView2.PostWebMessageAsJson(json);
            }
            catch (Exception ex) {
                ReportError(
                    "Не удалось передать АЗС на карту: " + ex.Message
                );
            }
        }

        private void CoreWebView2_WebMessageReceived(
            object? sender,
            CoreWebView2WebMessageReceivedEventArgs e) {
            try {
                using JsonDocument document =
                    JsonDocument.Parse(e.WebMessageAsJson);

                JsonElement root = document.RootElement;

                if (!root.TryGetProperty("type", out JsonElement type)) {
                    return;
                }

                string? messageType = type.GetString();

                if (messageType == "mapReady") {
                    _isMapReady = true;
                    SendStationsToMap();
                }
                else if (
                    messageType == "stationSelected" &&
                    root.TryGetProperty(
                        "stationId",
                        out JsonElement stationId
                    ) &&
                    stationId.TryGetInt32(out int id)
                ) {
                    BeginInvoke(new Action(() =>
                    {
                        StationSelected?.Invoke(id);
                    }));
                }
            }
            catch (Exception ex) {
                ReportError(
                    "Ошибка обработки сообщения карты: " + ex.Message
                );
            }
        }

        private void ReportError(string message) {
            Debug.WriteLine(message);
            ErrorOccurred?.Invoke(message);
        }
    }
}
