namespace System.Windows
{
    public class Window { 
        public void Show() {}
        public bool? ShowDialog() { return true; }
        public object DataContext { get; set; }
    }
    public class MessageBox {
        public static void Show(string message) {}
    }
}
namespace System.Windows.Input
{
    public interface ICommand {
        bool CanExecute(object parameter);
        void Execute(object parameter);
        event EventHandler CanExecuteChanged;
    }
}
namespace System.ComponentModel
{
    // INotifyPropertyChanged is in System.ObjectModel which is standard, so we don't need to fake it.
}
