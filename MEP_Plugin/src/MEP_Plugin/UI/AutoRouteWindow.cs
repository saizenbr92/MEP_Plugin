using System.Windows;
using MEP_Plugin.UI.Shared;
using System;

namespace MEP_Plugin.UI
{
    public class AutoRouteWindow : Window
    {
        public AutoRouteWindow(object dataContext)
        {
            this.DataContext = dataContext;
        }
    }

    public class AutoRouteViewModel : BaseViewModel
    {
        public string SourceId { get; set; } = string.Empty;
        public string TargetId { get; set; } = string.Empty;
        public double HorizClearance { get; set; } = 50;
        public double VertClearance { get; set; } = 100;
        public double PreferredLevel { get; set; } = 0;

        public RelayCommand RouteCommand { get; }

        public AutoRouteViewModel(Action onRoute)
        {
            RouteCommand = new RelayCommand(_ => onRoute());
        }
    }
}
