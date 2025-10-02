using System.ComponentModel.Composition;
using System.Windows;

namespace NINAWeatherPlugin {
    [Export(typeof(ResourceDictionary))]
    public partial class WeatherDockableView : ResourceDictionary {
        public WeatherDockableView() {
            InitializeComponent();
        }
    }
}