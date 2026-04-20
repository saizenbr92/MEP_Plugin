using System.Windows;
using MEP_Plugin.UI.Shared;
using System.Collections.ObjectModel;
using System;

namespace MEP_Plugin.UI
{
    public class ElevationItem : BaseViewModel
    {
        public string ElementId { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public double CurrentElevation { get; set; }
        
        private double _newElevation;
        public double NewElevation
        {
            get => _newElevation;
            set
            {
                if (SetProperty(ref _newElevation, value))
                {
                    OnPropertyChanged(nameof(Delta));
                }
            }
        }
        
        public double Delta => NewElevation - CurrentElevation;
    }

    public class ElevationWindow : Window
    {
        public ElevationWindow(object dataContext)
        {
            this.DataContext = dataContext;
        }
    }

    public class ElevationViewModel : BaseViewModel
    {
        public ObservableCollection<ElevationItem> Elements { get; } = new ObservableCollection<ElevationItem>();
        public RelayCommand ApplySelectionCommand { get; }
        public RelayCommand ApplySystemCommand { get; }

        public ElevationViewModel(Action applySelection, Action applySystem)
        {
            ApplySelectionCommand = new RelayCommand(_ => applySelection());
            ApplySystemCommand = new RelayCommand(_ => applySystem());
        }
    }
}
