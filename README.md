# MEP-BR PRO Plugin for Autodesk Revit

This plugin provides Brazilian standard (NBR) calculation and automation tools for MEP routing, drawing, and clash detection inside Revit.

- Developed for Autodesk Revit 2026/2027
- .NET 8, C# 12
- Uses NBR 5626, NBR 8160, NBR 10844, and NBR 5410.

## Modules:
1. `App.cs` - Registration of 10 Revit UI buttons.
2. `DrawPipe / DrawConduit` - Fast drawing utilities via selection.
3. `AdjustElevation` - Bulk adjustment of pipe/conduit elevations in a graph.
4. `AutoRoute` - A* pathfinding automation for pipes avoiding structure elements.
5. `Calculations` - Core logic separated from Revit API for 100% unit-testability, including Hazen-Williams, Darcy-Weisbach, and NBR tables.
6. `Reports` - Exports BOM to Excel (ClosedXML) and hydraulic/electrical details to PDF (QuestPDF).
7. `ClashDetector` - BoundingBox and Solid intersection validation.

Run tests:
`dotnet test tests/Calculations.Tests`
