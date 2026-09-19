# Inventory Maintenance Assignment 3

Opey Obute

## Open and run

Extract the ZIP first, then open InventoryMaintenance.sln in Visual Studio with the .NET desktop development workload and .NET 8 support. Set InventoryMaintenance as the startup project and run it.

From a terminal in this folder:

    dotnet build InventoryMaintenance.sln
    dotnet run --project InventoryMaintenance/InventoryMaintenance.csproj

The starter inventory XML is copied to the build output folder. Adds and deletes are saved to that output copy and survive restarting the app. The project includes the four original sample items; screenshots in the assignment document show the separate test run.

## Completed changes

- Virtual InvItem.GetDisplayText method.
- Plant and Supply subclasses with default and four-parameter constructors, base constructor calls, extra properties, and display overrides.
- Save creates the selected subclass after validation.
- Opey Obute in the main form title and above method signatures.
- Inheritance explanation above Plant.
- A default combo-box selection, corrected New Item dialog size, and reliable XML file location.

## Verification

Build: zero errors and zero warnings.
Automated checks: constructors, virtual dispatch, default properties, XML round trips for both types, locale-safe decimal serialization, and collection change notifications.
Live checks: added Lavender (5551001) and Bayer Rose food (5551002); deleted Rose food; restarted to verify saved data; checked blank-input rejection and Cancel.

## Submission

Upload the contents of this folder to your GitHub repository. Keep the repository public or give your instructor and TA access. Submit obute_opey_assignment3.doc and your repository URL to the Practice Inheritance assignment in Canvas.
