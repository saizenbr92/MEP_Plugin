namespace Autodesk.Revit.Attributes
{
    public class TransactionAttribute : System.Attribute { public TransactionAttribute(TransactionMode mode) {} }
    public enum TransactionMode { Manual, Automatic, ReadOnly }
}
