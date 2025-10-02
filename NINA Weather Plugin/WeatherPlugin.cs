using NINA.Plugin;
using NINA.Plugin.Interfaces;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Threading.Tasks;
using static NINA.Equipment.SDK.CameraSDKs.PlayerOneSDK.PlayerOneFilterWheelSDK;

namespace NINAWeatherPlugin {
    /// <summary>
    /// Main plugin class that implements the IPluginManifest interface
    /// This is required for NINA to recognize the plugin
    /// </summary>
    [Export(typeof(IPluginManifest))]
    public class WeatherPlugin : PluginBase {

        [ImportingConstructor]
        public WeatherPlugin() {
            // Load settings when plugin is initialized
            if (Properties.Settings.Default.UpgradeSettings) {
                Properties.Settings.Default.Upgrade();
                Properties.Settings.Default.UpgradeSettings = false;
                Properties.Settings.Default.Save();
            }
        }

        public override Task Initialize() {
            // Add any initialization logic here if needed
            return Task.CompletedTask;
        }

        public override Task Teardown() {
            // Clean up resources when plugin is unloaded
            return Task.CompletedTask;
        }
    }
}