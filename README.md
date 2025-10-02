# NINA Weather Plugin

A plugin for NINA (Nighttime Imaging 'N' Astronomy) that displays real-time weather conditions in the imaging tab to help you make informed decisions about your astrophotography sessions.

## Features

- **Real-time Weather Data**: Current temperature, humidity, cloud coverage, wind speed, dew point, and more
- **Weather Icons**: Visual weather condition indicators from OpenWeatherMap
- **Dew Point Calculation**: Critical information for preventing condensation on optics
- **Imaging Conditions Assessment**: Smart scoring system evaluates conditions for astrophotography
- **24-Hour Forecast**: 3-hour interval forecasts with icons, temperature, clouds, and humidity
- **Animated Wind Compass**: Visual compass showing real-time wind direction
- **Customizable Display**: Toggle which metrics to show via checkboxes
- **Automatic Updates**: Refreshes every hour automatically
- **Flexible Layout**: Metrics flow dynamically with no empty spaces

## Installation

### From Source

1. **Prerequisites**:
   - Visual Studio 2022 or later
   - .NET 8.0 SDK
   - NINA 3.0 or later

2. **Build the Plugin**:
   - Clone or download this repository
   - Open `NINA Weather Plugin.csproj` in Visual Studio
   - Build → Rebuild Solution
   - The plugin will automatically copy to `%localappdata%\NINA\Plugins\NINA Weather Plugin\`

3. **Restart NINA**: Close and restart NINA to load the plugin

## Configuration

### Step 1: Get Your API Key

1. Sign up for a free account at [OpenWeatherMap](https://openweathermap.org/api)
2. Navigate to API Keys section
3. Copy your API key

### Step 2: Configure the Plugin

1. Open NINA
2. Go to **Options → Plugins → NINA Weather Plugin**
3. Enter your **API Key**
4. Enter your **Latitude** and **Longitude**
   - Find coordinates using Google Maps (right-click → click coordinates)
   - Or use [LatLong.net](https://www.latlong.net/)
5. Choose **Temperature Unit** (Celsius or Fahrenheit)
6. Selec# NINA Weather Conditions Plugin

A plugin for NINA (Nighttime Imaging 'N' Astronomy) that displays real-time weather conditions in the imaging tab to help you make informed decisions about your astrophotography sessions.

## Features

- **Real-time Weather Data**: Current temperature, humidity, pressure, wind speed, cloud coverage, and visibility
- **Imaging Conditions Assessment**: Quick visual indicators for cloud coverage and humidity levels
- **Configurable Updates**: Set your preferred update interval (60-3600 seconds)
- **Temperature Units**: Choose between Celsius and Fahrenheit
- **Dockable Panel**: Integrates seamlessly into NINA's imaging tab
- **Multiple API Support**: Currently supports OpenWeatherMap (easy to extend)

## Prerequisites

1. **NINA 3.0 or later** installed
2. **Visual Studio 2022** or later with .NET 8.0 SDK
3. **OpenWeatherMap API Key** (free at https://openweathermap.org/api)

## Building the Plugin

### Step 1: Clone or Create the Project

1. Create a new folder for your plugin, e.g., `C:\Dev\WeatherConditions`
2. Add all the provided source files to your project folder

### Step 2: Project Structure

Your project should have this structure:

```
WeatherConditions/
├── WeatherConditions.csproj
├── AssemblyInfo.cs
├── WeatherPlugin.cs
├── WeatherService.cs
├── WeatherDockableVM.cs
├── ValueConverters.cs
├── Options.xaml
├── Options.xaml.cs
├── WeatherDockableView.xaml
├── WeatherDockableView.xaml.cs
├── Converters.xaml
├── Converters.xaml.cs
└── Properties/
    ├── Settings.settings
    └── Settings.Designer.cs
```

### Step 3: Generate Settings.Designer.cs

1. Open Visual Studio
2. Right-click on `Settings.settings` in Solution Explorer
3. Select **Open** to open the settings designer
4. The Settings.Designer.cs file will be automatically generated
5. Alternatively, you can manually generate it using the ResXFileCodeGenerator

### Step 4: Build the Plugin

1. Open the solution in Visual Studio
2. Right-click on the project and select **Restore NuGet Packages**
3. Build the solution (Build → Build Solution or Ctrl+Shift+B)
4. The post-build event will automatically copy the plugin to: `%LOCALAPPDATA%\NINA\Plugins\WeatherConditions\`

## Configuration

### Step 1: Get Your API Key

1. Go to https://openweathermap.org/api
2. Sign up for a free account
3. Navigate to API Keys section
4. Copy your API key

### Step 2: Configure the Plugin in NINA

1. Open NINA
2. Go to **Options → Plugins**
3. Find **Weather Conditions** in the plugin list
4. Enter your **API Key**
5. Enter your **Latitude** and **Longitude** (e.g., 51.5074, -0.1278 for London)
6. Choose your preferred **Temperature Unit** (Celsius or Fahrenheit)
7. Set your **Update Interval** (default: 300 seconds / 5 minutes)
8. Click **Save Settings**

### Step 3: Enable the Weather Panel

1. Switch to the **Imaging** tab in NINA
2. Click on the panel manager (usually on the right side)
3. Enable **Weather Conditions** panel
4. The weather data will start displaying automatically

## Finding Your Coordinates

You can find your latitude and longitude using:
- Google Maps: Right-click on your location → Click the coordinates
- https://www.latlong.net/
- GPS device or smartphone

## Usage

Once configured, the Weather Conditions panel will display:

- **Current Conditions**: Temperature, feels-like temperature, and description
- **Weather Details**: 
  - Humidity percentage
  - Cloud coverage percentage
  - Wind speed and direction
  - Atmospheric pressure
  - Visibility in kilometers
- **Imaging Conditions Assessment**:
  - Cloud Coverage: Excellent (< 20%), Fair (20-60%), Poor (> 60%)
  - Humidity: Good (< 60%), Moderate (60-80%), High/Dew Risk (> 80%)

### Manual Refresh

Click the **↻ Refresh** button to manually update weather data.

## Customization

### Changing Weather API Provider

To add support for other weather APIs:

1. Modify `WeatherService.cs`
2. Add a new method for the API provider
3. Update the `GetWeatherAsync` method to switch between providers
4. Add the provider to the ComboBox in `Options.xaml`

### Adjusting UI Layout

- Edit `WeatherDockableView.xaml` to customize the display
- Modify colors, fonts, and layout as needed
- All NINA styling is inherited automatically

### Adding More Weather Data

1. Add properties to `WeatherData` class in `WeatherService.cs`
2. Parse the additional data in the API response
3. Add UI elements in `WeatherDockableView.xaml` to display the data
4. Bind to the new properties in the ViewModel

## Troubleshooting

### Plugin Doesn't Appear in NINA

- Check that the plugin DLL is in `%LOCALAPPDATA%\NINA\Plugins\WeatherConditions\`
- Ensure all dependencies are copied (check the output folder)
- Restart NINA completely
- Check NINA's log file for errors

### "Please configure API key" Message

- Verify your API key is correct
- Check that you clicked "Save Settings"
- Restart NINA after configuring

### Weather Data Not Updating

- Check your internet connection
- Verify the API key is valid (test at https://openweathermap.org)
- Check that latitude/longitude are correct
- Look at NINA's log file for error messages

### Build Errors

- Ensure .NET 8.0 SDK is installed
- Restore NuGet packages (right-click solution → Restore NuGet Packages)
- Clean and rebuild the solution
- Check that NINA.Plugin package version matches your NINA version

## API Rate Limits

OpenWeatherMap free tier includes:
- 1,000 API calls per day
- 60 calls per minute

With a 5-minute (300 second) update interval, you'll use approximately:
- 288 calls per day (well within limits)

## Contributing

Feel free to fork this project and submit pull requests for:
- Additional weather API providers
- UI improvements
- New weather metrics
- Bug fixes

## License

This plugin template is provided under the MPL-2.0 License.

## Credits

- Built for NINA (Nighttime Imaging 'N' Astronomy)
- Weather data provided by OpenWeatherMap

## Support

For issues and questions:
- Check the NINA Discord community
- Open an issue on the GitHub repository
- Consult NINA's plugin development documentation

## Version History

### 1.0.0 (2025)
- Initial release
- OpenWeatherMap integration
- Real-time weather display
- Configurable settings page
- Imaging conditions assessment
