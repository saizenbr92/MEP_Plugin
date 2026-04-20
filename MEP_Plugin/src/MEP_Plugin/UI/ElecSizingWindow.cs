using System.Windows;
using MEP_Plugin.UI.Shared;
using System.Collections.ObjectModel;
using MEP_Plugin.Models;
using System;

namespace MEP_Plugin.UI
{
    public class ElecSizingWindow : Window
    {
        public ElecSizingWindow(object dataContext)
        {
            this.DataContext = dataContext;
        }
    }

    public class ElecSizingViewModel : BaseViewModel
    {
        public ObservableCollection<ElecResult> Results { get; } = new ObservableCollection<ElecResult>();
        public RelayCommand ApplyCommand { get; }

        public ElecSizingViewModel(Action onApply)
        {
            ApplyCommand = new RelayCommand(_ => onApply());
        }
    }
}
