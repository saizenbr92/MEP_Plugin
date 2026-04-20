using System.Windows;
using MEP_Plugin.UI.Shared;
using System.Collections.ObjectModel;

namespace MEP_Plugin.UI
{
    public class PipePropertiesWindow : Window
    {
        public PipePropertiesWindow(object dataContext)
        {
            this.DataContext = dataContext;
        }
    }

    public class PipePropertiesViewModel : BaseViewModel
    {
        public ObservableCollection<string> SystemTypes { get; } = new ObservableCollection<string> { "Cold Water", "Hot Water", "Sewage", "Stormwater" };
        public ObservableCollection<string> Materials { get; } = new ObservableCollection<string> { "PVC", "CPVC", "PPR", "Copper" };
        public ObservableCollection<int> NominalDNs { get; } = new ObservableCollection<int> { 15, 20, 25, 32, 40, 50, 75, 100 };

        public string SelectedSystem { get; set; } = "Cold Water";
        public string SelectedMaterial { get; set; } = "PVC";
        public int SelectedDN { get; set; } = 25;
        public double ElevationOffset { get; set; } = 0.0;
    }
}
