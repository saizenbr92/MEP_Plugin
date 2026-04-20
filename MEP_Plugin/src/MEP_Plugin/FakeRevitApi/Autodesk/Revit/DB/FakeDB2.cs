namespace Autodesk.Revit.DB
{
    public class FilteredElementCollector {
        public FilteredElementCollector(Document d) {}
        public FilteredElementCollector OfClass(System.Type t) { return this; }
        public FilteredElementCollector OfCategory(BuiltInCategory c) { return this; }
        public System.Collections.Generic.IList<Element> ToElements() { return new System.Collections.Generic.List<Element>(); }
    }
    public enum BuiltInCategory { OST_StructuralFraming, OST_StructuralColumns, OST_Floors, OST_Walls, OST_DuctCurves }
    
    public class ConnectorManager {
        public ConnectorSet Connectors { get; set; } = new ConnectorSet();
    }
    public class ConnectorSet : System.Collections.IEnumerable {
        public System.Collections.IEnumerator GetEnumerator() { yield break; }
    }
    public class Connector {
        public XYZ Origin { get; set; }
        public bool IsConnected { get; set; }
        public void ConnectTo(Connector c) {}
    }
    public class FamilyInstance : Element {
        public MEPSystem MEPSystem { get; set; }
    }
    public class MEPSystem : Element {}
    public class LocationCurve {
        public Curve Curve { get; set; }
    }
    public class Curve {
        public XYZ GetEndPoint(int index) { return new XYZ(); }
    }
    public class BoundingBoxXYZ {
        public XYZ Min { get; set; }
        public XYZ Max { get; set; }
    }
    public class Solid {}
    public class Level : Element {
        public double Elevation { get; set; }
    }
}
namespace Autodesk.Revit.DB
{
    public class ElementSet {}
}
