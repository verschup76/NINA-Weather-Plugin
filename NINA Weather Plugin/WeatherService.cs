using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;

namespace NINAWeatherPlugin {
    public class WeatherService {
        private static readonly HttpClient httpClient = new HttpClient();

        public async Task<WeatherData> GetWeatherAsync(string apiKey, double latitude, double longitude, string units = "metric") {
            try {
                if (string.IsNullOrWhiteSpace(apiKey)) {
                    throw new InvalidOperationException("API key is not configured");
                }

                string url = $"https://api.openweathermap.org/data/2.5/weather?lat={latitude.ToString(CultureInfo.InvariantCulture)}&lon={longitude.ToString(CultureInfo.InvariantCulture)}&appid={apiKey}&units={units}";

                var response = await httpClient.GetStringAsync(url);
                var weatherResponse = JsonConvert.DeserializeObject<OpenWeatherMapResponse>(response);

                if (weatherResponse == null || weatherResponse.Weather.Length == 0) {
                    throw new Exception("Invalid weather data received");
                }

                double dewPoint = CalculateDewPoint(weatherResponse.Main.Temp, weatherResponse.Main.Humidity);

                return new WeatherData {
                    Temperature = weatherResponse.Main.Temp,
                    FeelsLike = weatherResponse.Main.FeelsLike,
                    Humidity = weatherResponse.Main.Humidity,
                    Pressure = weatherResponse.Main.Pressure,
                    WindSpeed = weatherResponse.Wind.Speed,
                    WindDirection = weatherResponse.Wind.Deg,
                    CloudCoverage = weatherResponse.Clouds.All,
                    Description = weatherResponse.Weather[0].Description,
                    Icon = weatherResponse.Weather[0].Icon,
                    Visibility = weatherResponse.Visibility / 1000.0,
                    DewPoint = dewPoint,
                    LastUpdated = DateTime.Now
                };
            } catch (Exception ex) {
                throw new Exception($"Failed to fetch weather data: {ex.Message}", ex);
            }
        }

        public async Task<List<ForecastData>> GetForecastAsync(string apiKey, double latitude, double longitude, string units = "metric") {
            try {
                if (string.IsNullOrWhiteSpace(apiKey)) {
                    throw new InvalidOperationException("API key is not configured");
                }

                string url = $"https://api.openweathermap.org/data/2.5/forecast?lat={latitude.ToString(CultureInfo.InvariantCulture)}&lon={longitude.ToString(CultureInfo.InvariantCulture)}&appid={apiKey}&units={units}";

                var response = await httpClient.GetStringAsync(url);
                var forecastResponse = JsonConvert.DeserializeObject<OpenWeatherMapForecastResponse>(response);

                if (forecastResponse == null || forecastResponse.List == null) {
                    throw new Exception("Invalid forecast data received");
                }

                var forecasts = new List<ForecastData>();

                foreach (var item in forecastResponse.List.Take(8)) {
                    forecasts.Add(new ForecastData {
                        DateTime = DateTimeOffset.FromUnixTimeSeconds(item.Dt).LocalDateTime,
                        Temperature = item.Main.Temp,
                        Humidity = item.Main.Humidity,
                        CloudCoverage = item.Clouds.All,
                        Description = item.Weather[0].Description,
                        Icon = item.Weather[0].Icon,
                        WindSpeed = item.Wind.Speed
                    });
                }

                return forecasts;
            } catch (Exception ex) {
                throw new Exception($"Failed to fetch forecast data: {ex.Message}", ex);
            }
        }

        private double CalculateDewPoint(double temperature, int humidity) {
            double a = 17.27;
            double b = 237.7;

            double alpha = ((a * temperature) / (b + temperature)) + Math.Log(humidity / 100.0);
            double dewPoint = (b * alpha) / (a - alpha);

            return dewPoint;
        }

        private class OpenWeatherMapResponse {
            public MainData Main { get; set; } = new MainData();
            public WindData Wind { get; set; } = new WindData();
            public CloudsData Clouds { get; set; } = new CloudsData();
            public WeatherDescription[] Weather { get; set; } = Array.Empty<WeatherDescription>();
            public int Visibility { get; set; }
        }

        private class OpenWeatherMapForecastResponse {
            public List<ForecastItem> List { get; set; } = new List<ForecastItem>();
        }

        private class ForecastItem {
            public long Dt { get; set; }
            public MainData Main { get; set; } = new MainData();
            public WindData Wind { get; set; } = new WindData();
            public CloudsData Clouds { get; set; } = new CloudsData();
            public WeatherDescription[] Weather { get; set; } = Array.Empty<WeatherDescription>();
        }

        private class MainData {
            public double Temp { get; set; }
            [JsonProperty("feels_like")]
            public double FeelsLike { get; set; }
            public int Humidity { get; set; }
            public double Pressure { get; set; }
        }

        private class WindData {
            public double Speed { get; set; }
            public int Deg { get; set; }
        }

        private class CloudsData {
            public int All { get; set; }
        }

        private class WeatherDescription {
            public string Description { get; set; } = string.Empty;
            public string Icon { get; set; } = string.Empty;
        }
    }

    public class WeatherData {
        public double Temperature { get; set; }
        public double FeelsLike { get; set; }
        public int Humidity { get; set; }
        public double Pressure { get; set; }
        public double WindSpeed { get; set; }
        public int WindDirection { get; set; }
        public int CloudCoverage { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public double Visibility { get; set; }
        public double DewPoint { get; set; }
        public DateTime LastUpdated { get; set; }

        public string IconUrl => $"https://openweathermap.org/img/wn/{Icon}@2x.png";
        public double DewPointDelta => Temperature - DewPoint;

        public string ImagingConditionsSummary {
            get {
                int score = 0;
                var issues = new List<string>();

                if (CloudCoverage < 10) score += 3;
                else if (CloudCoverage < 30) score += 2;
                else if (CloudCoverage < 60) score += 1;
                else issues.Add("High clouds");

                double dewPointDelta = Temperature - DewPoint;
                if (dewPointDelta > 5) score += 2;
                else if (dewPointDelta > 3) score += 1;
                else issues.Add("Dew risk");

                if (WindSpeed < 5) score += 1;
                else if (WindSpeed > 15) issues.Add("High wind");

                if (Visibility > 10) score += 1;
                else if (Visibility < 5) issues.Add("Poor visibility");

                if (score >= 6) return "Excellent" + (issues.Count > 0 ? " (watch: " + string.Join(", ", issues) + ")" : "");
                if (score >= 4) return "Good" + (issues.Count > 0 ? " (watch: " + string.Join(", ", issues) + ")" : "");
                if (score >= 2) return "Fair - " + string.Join(", ", issues);
                return "Poor - " + string.Join(", ", issues);
            }
        }
    }

    public class ForecastData {
        public DateTime DateTime { get; set; }
        public double Temperature { get; set; }
        public int Humidity { get; set; }
        public int CloudCoverage { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public double WindSpeed { get; set; }

        public string IconUrl => $"https://openweathermap.org/img/wn/{Icon}.png";
        public string TimeDisplay => DateTime.ToString("HH:mm");
    }
}