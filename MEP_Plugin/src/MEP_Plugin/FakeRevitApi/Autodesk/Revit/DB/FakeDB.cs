namespace Autodesk.Revit.DB
{
    public class Document {}
    public class Element { public ElementId Id { get; set; } }
    public class ElementId { }
    public class XYZ { public double X, Y, Z; }
    public class ExtensibleStorage { }
    public class MEPCurve : Element {}
    public class Pipe : MEPCurve {}
    public class Conduit : MEPCurve {}
    public class Transaction : System.IDisposable { 
        public Transaction(Document d, string name) {} 
        public void Start() {} 
        public void Commit() {} 
        public void RollBack() {} 
        public void Dispose() {} 
    }
}
