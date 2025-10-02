using NINA.Core.Utility;
using NINA.Equipment.Interfaces.ViewModel;
using NINA.Plugin.Interfaces;
using NINA.Profile.Interfaces;
using NINA.WPF.Base.ViewModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;

namespace NINAWeatherPlugin {
    [Export(typeof(IDockableVM))]
    public class WeatherDockableVM : DockableVM {
        private readonly WeatherService weatherService;
        private Timer? updateTimer;
        private WeatherData? currentWeather;
        private ObservableCollection<ForecastData> forecast;
        private string statusMessage = "Not configured";
        private bool isLoading;

        [ImportingConstructor]
        public WeatherDockableVM(IProfileService profileService) : base(profileService) {
            Title = "Weather Conditions";
            ImageGeometry = (System.Windows.Media.GeometryGroup?)System.Windows.Application.Current?.Resources["CloudSVG"];

            weatherService = new WeatherService();
            forecast = new ObservableCollection<ForecastData>();

            RefreshWeatherCommand = new NINA.Core.Utility.RelayCommand(async _ => await RefreshWeatherAsync());

            StartAutoUpdate();
        }

        public override bool IsTool => true;

        public ICommand RefreshWeatherCommand { get; }

        public WeatherData? CurrentWeather {
            get => currentWeather;
            set {
                if (currentWeather != value) {
                    currentWeather = value;
                    RaisePropertyChanged(nameof(CurrentWeather));
                    RaisePropertyChanged(nameof(HasWeatherData));
                }
            }
        }

        public ObservableCollection<ForecastData> Forecast {
            get => forecast;
            set {
                if (forecast != value) {
                    forecast = value;
                    RaisePropertyChanged(nameof(Forecast));
                }
            }
        }

        public bool HasWeatherData => CurrentWeather != null;

        public string StatusMessage {
            get => statusMessage;
            set {
                if (statusMessage != value) {
                    statusMessage = value;
                    RaisePropertyChanged(nameof(StatusMessage));
                }
            }
        }

        public bool IsLoading {
            get => isLoading;
            set {
                if (isLoading != value) {
                    isLoading = value;
                    RaisePropertyChanged(nameof(IsLoading));
                }
            }
        }

        private async Task RefreshWeatherAsync() {
            if (IsLoading) return;

            try {
                IsLoading = true;
                StatusMessage = "Fetching weather data...";

                var settings = Properties.Settings.Default;

                if (string.IsNullOrWhiteSpace(settings.ApiKey)) {
                    StatusMessage = "Please configure API key in plugin settings";
                    return;
                }

                if (settings.Latitude == 0 && settings.Longitude == 0) {
                    StatusMessage = "Please configure location in plugin settings";
                    return;
                }

                string units = settings.TemperatureUnit == "Fahrenheit" ? "imperial" : "metric";

                // Get current weather
                CurrentWeather = await weatherService.GetWeatherAsync(
                    settings.ApiKey,
                    settings.Latitude,
                    settings.Longitude,
                    units
                );

                // Get forecast
                var forecastData = await weatherService.GetForecastAsync(
                    settings.ApiKey,
                    settings.Latitude,
                    settings.Longitude,
                    units
                );

                Forecast.Clear();
                foreach (var item in forecastData) {
                    Forecast.Add(item);
                }

                StatusMessage = $"Last updated: {CurrentWeather.LastUpdated:HH:mm:ss}";
            } catch (Exception ex) {
                StatusMessage = $"Error: {ex.Message}";
                CurrentWeather = null;
                Forecast.Clear();
            } finally {
                IsLoading = false;
            }
        }

        private void StartAutoUpdate() {
            // Update every hour (3600 seconds)
            updateTimer = new Timer(async _ => await RefreshWeatherAsync(),
                null,
                TimeSpan.Zero,  // Start immediately
                TimeSpan.FromHours(1));  // Then every hour
        }
    }
}