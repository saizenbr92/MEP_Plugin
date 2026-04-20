using System;

namespace MEP_Plugin.Helpers
{
    public static class ExtensibleStorageSchema
    {
        public static readonly Guid PipeSchemaGuid = new Guid("1A2B3C4D-5E6F-7A8B-9C0D-1E2F3A4B5C6D");
        public static readonly Guid ConduitSchemaGuid = new Guid("2B3C4D5E-6F7A-8B9C-0D1E-2F3A4B5C6D7E");

        // Faking the schema initialization for now. In real Revit we'd use ExtensibleStorage.SchemaBuilder.
        public static void InitializeSchemas()
        {
            // Implementation for building schema
        }
    }
}
