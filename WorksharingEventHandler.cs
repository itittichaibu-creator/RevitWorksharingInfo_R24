using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace RevitWorksharingInfo_R24
{
    public class WorksharingResultData
    {
        public bool HasValidSelection { get; set; }
        public string HeaderMessage { get; set; }
        public string ElementId { get; set; }
        public string ElementName { get; set; }
        public string Creator { get; set; }
        public string LastChangedBy { get; set; }
        public string CurrentOwner { get; set; }
    }

    public class WorksharingEventHandler : IExternalEventHandler
    {
        public Action<WorksharingResultData> OnResultReady { get; set; }
        
        // Cache the last selected IDs so we only process when it changes
        private List<ElementId> _lastSelectedIds = new List<ElementId>();

        public void Execute(UIApplication app)
        {
            if (OnResultReady == null) return;

            UIDocument uidoc = app.ActiveUIDocument;
            if (uidoc == null) return;

            Document doc = uidoc.Document;
            
            if (!doc.IsWorkshared)
            {
                OnResultReady(new WorksharingResultData 
                { 
                    HasValidSelection = false, 
                    HeaderMessage = "Document is not workshared." 
                });
                return;
            }

            ICollection<ElementId> selectedIds = uidoc.Selection.GetElementIds();

            // Check if selection changed
            bool selectionChanged = selectedIds.Count != _lastSelectedIds.Count || selectedIds.Any(elemId => !_lastSelectedIds.Contains(elemId));
            
            if (!selectionChanged)
            {
                // No change, do nothing to save resources
                return;
            }

            // Update cache
            _lastSelectedIds = selectedIds.ToList();

            if (selectedIds.Count == 0)
            {
                OnResultReady(new WorksharingResultData 
                { 
                    HasValidSelection = false, 
                    HeaderMessage = "No element selected. Please select an element." 
                });
                return;
            }

            if (selectedIds.Count > 1)
            {
                OnResultReady(new WorksharingResultData 
                { 
                    HasValidSelection = false, 
                    HeaderMessage = "Multiple elements selected. Please select only one." 
                });
                return;
            }

            ElementId id = selectedIds.First();
            Element elem = doc.GetElement(id);

            if (elem == null)
            {
                OnResultReady(new WorksharingResultData 
                { 
                    HasValidSelection = false, 
                    HeaderMessage = "Selected element is invalid." 
                });
                return;
            }

            WorksharingTooltipInfo info = WorksharingUtils.GetWorksharingTooltipInfo(doc, id);

            WorksharingResultData result = new WorksharingResultData
            {
                HasValidSelection = true,
                HeaderMessage = "Element details found.",
                ElementId = id.Value.ToString(),
                ElementName = elem.Name,
                Creator = info.Creator,
                LastChangedBy = info.LastChangedBy,
                CurrentOwner = info.Owner
            };

            OnResultReady(result);
        }

        public string GetName()
        {
            return "Worksharing Info Event Handler";
        }
    }
}
