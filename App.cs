using System;
using System.Reflection;
using Autodesk.Revit.UI;

namespace RevitWorksharingInfo_R24
{
    public class App : IExternalApplication
    {
        public Result OnStartup(UIControlledApplication application)
        {
            string tabName = "MTC Tools";
            string panelName = "Worksharing";

            // Create a custom ribbon tab
            try
            {
                application.CreateRibbonTab(tabName);
            }
            catch (Exception)
            {
                // Tab might already exist
            }

            // Create a ribbon panel
            RibbonPanel panel = null;
            try
            {
                panel = application.CreateRibbonPanel(tabName, panelName);
            }
            catch (Exception)
            {
                // Panel might already exist, find it
                foreach (RibbonPanel p in application.GetRibbonPanels(tabName))
                {
                    if (p.Name == panelName)
                    {
                        panel = p;
                        break;
                    }
                }
            }

            // Get dll assembly path
            string assemblyPath = Assembly.GetExecutingAssembly().Location;

            // Create push button for the command
            PushButtonData buttonData = new PushButtonData(
                "cmdWorksharingInfo",
                "Worksharing\nInfo",
                assemblyPath,
                "RevitWorksharingInfo_R24.Command");

            buttonData.ToolTip = "Real-time viewer for element worksharing information (Creator, Last Modifier, Owner).";

            // Add button to the panel
            if (panel != null)
            {
                PushButton button = panel.AddItem(buttonData) as PushButton;
            }

            return Result.Succeeded;
        }

        public Result OnShutdown(UIControlledApplication application)
        {
            return Result.Succeeded;
        }
    }
}
