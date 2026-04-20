using System.Windows;
using MEP_Plugin.UI.Shared;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System;

namespace MEP_Plugin.UI
{
    public class BOMItem
    {
        public string Code { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public double Quantity { get; set; }
        public string DN_Section { get; set; } = string.Empty;
    }

    public class BOMWindow : Window
    {
        public BOMWindow(object dataContext)
        {
            this.DataContext = dataContext;
        }
    }

    public class BOMViewModel : BaseViewModel
    {
        public ObservableCollection<BOMItem> Items { get; } = new ObservableCollection<BOMItem>();
        public RelayCommand ExportExcelCommand { get; }
        public RelayCommand ExportPdfCommand { get; }

        public BOMViewModel(Action exportExcel, Action exportPdf)
        {
            ExportExcelCommand = new RelayCommand(_ => exportExcel());
            ExportPdfCommand = new RelayCommand(_ => exportPdf());
        }
        
        public void LoadData(IEnumerable<BOMItem> data)
        {
            Items.Clear();
            foreach (var d in data) Items.Add(d);
        }
    }
}
