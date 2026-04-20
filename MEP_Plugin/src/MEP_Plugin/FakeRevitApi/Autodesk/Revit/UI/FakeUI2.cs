namespace Autodesk.Revit.UI
{
    public interface IDockablePaneProvider {
        void SetupDockablePane(DockablePaneProviderData data);
    }
    public class DockablePaneProviderData {
        public object FrameworkElement { get; set; }
        public DockablePaneState InitialState { get; set; }
    }
    public class DockablePaneState {
        public DockPosition DockPosition { get; set; }
    }
    public enum DockPosition { Right, Left, Top, Bottom, Tabbed, Floating }
    
    public class DockablePaneId {
        public DockablePaneId(System.Guid id) {}
    }
    
    public class UIControlledApplication {
        public void RegisterDockablePane(DockablePaneId id, string title, IDockablePaneProvider provider) {}
        public RibbonPanel CreateRibbonPanel(string tabName, string panelName) { return new RibbonPanel(); }
        public void CreateRibbonTab(string tabName) {}
    }
    
    public class RibbonPanel {
        public RibbonItem AddItem(RibbonItemData data) { return new RibbonItem(); }
    }
    public class RibbonItemData {}
    public class PushButtonData : RibbonItemData {
        public PushButtonData(string name, string text, string assemblyName, string className) {}
        public object LargeImage { get; set; }
        public object Image { get; set; }
    }
    public class RibbonItem {}
    public class PushButton : RibbonItem {}
}
