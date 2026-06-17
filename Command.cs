using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace RevitWorksharingInfo_R24
{
    [Transaction(TransactionMode.Manual)]
    public class Command : IExternalCommand
    {
        // Keep a static reference so we don't open multiple windows
        private static UI.WorksharingWindow _window = null;

        public Result Execute(
            ExternalCommandData commandData, 
            ref string message, 
            ElementSet elements)
        {
            UIApplication uiapp = commandData.Application;
            UIDocument uidoc = uiapp.ActiveUIDocument;
            Document doc = uidoc.Document;

            try
            {
                if (!doc.IsWorkshared)
                {
                    TaskDialog.Show("Worksharing Info", "The current document is not a workshared model. Please open a workshared model to use this tool.");
                    return Result.Cancelled;
                }

                if (_window != null && _window.IsLoaded)
                {
                    _window.Activate();
                    return Result.Succeeded;
                }

                // Set up the event handler and external event
                WorksharingEventHandler handler = new WorksharingEventHandler();
                ExternalEvent exEvent = ExternalEvent.Create(handler);

                // Show the modeless window
                _window = new UI.WorksharingWindow(doc, exEvent, handler);
                _window.Show();

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return Result.Failed;
            }
        }
    }
}
