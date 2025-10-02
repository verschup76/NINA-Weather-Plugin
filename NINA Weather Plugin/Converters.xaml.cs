using System.ComponentModel.Composition;
using System.Windows;

namespace NINAWeatherPlugin {
    [Export(typeof(ResourceDictionary))]
    public partial class Converters : ResourceDictionary {
        public Converters() {
            // Converters.xaml doesn't need InitializeComponent
        }
    }
}