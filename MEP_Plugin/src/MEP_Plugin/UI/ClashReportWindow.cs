using System.Windows;
using MEP_Plugin.UI.Shared;
using System.Collections.ObjectModel;
using MEP_Plugin.Models;
using System;

namespace MEP_Plugin.UI
{
    public class ClashReportWindow : Window
    {
        public ClashReportWindow(object dataContext)
        {
            this.DataContext = dataContext;
        }
    }

    public class ClashReportViewModel : BaseViewModel
    {
        public ObservableCollection<ClashResult> Clashes { get; } = new ObservableCollection<ClashResult>();
        public RelayCommand ExportCommand { get; }
        public RelayCommand ClearHighlightsCommand { get; }

        public ClashReportViewModel(Action onExport, Action onClear)
        {
            ExportCommand = new RelayCommand(_ => onExport());
            ClearHighlightsCommand = new RelayCommand(_ => onClear());
        }
    }
}
