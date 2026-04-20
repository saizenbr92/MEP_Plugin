using System.Windows;
using MEP_Plugin.UI.Shared;
using System.Collections.ObjectModel;
using MEP_Plugin.Models;
using System;

namespace MEP_Plugin.UI
{
    public class HydroSizingWindow : Window
    {
        public HydroSizingWindow(object dataContext)
        {
            this.DataContext = dataContext;
        }
    }

    public class HydroSizingViewModel : BaseViewModel
    {
        public ObservableCollection<HydroResult> Results { get; } = new ObservableCollection<HydroResult>();
        public RelayCommand ApplyCommand { get; }

        public HydroSizingViewModel(Action onApply)
        {
            ApplyCommand = new RelayCommand(_ => onApply());
        }
    }
}
