#region Namespaces
using System;
using System.Collections.Generic;
using System.Diagnostics;
using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;

#endregion

namespace CommandCenter.Commands
{
    [Transaction(TransactionMode.Manual)]
    public class ColorRef : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIApplication uiapp = commandData.Application;
            UIDocument uidoc = uiapp.ActiveUIDocument;
            Document doc = uidoc.Document;

            try
            {
                // URL for the image color picker tool
                string url = "https://imagecolorpicker.com/";

                // Create a TaskDialog
                TaskDialog dialog = new TaskDialog("Color Reference");
                dialog.MainContent = "Open the Image Color Picker to identify and reference colors from an image.";
                dialog.MainInstruction = "Open Color Reference Tool";
                dialog.AddCommandLink(TaskDialogCommandLinkId.CommandLink1, "Yes, open the tool");
                dialog.AddCommandLink(TaskDialogCommandLinkId.CommandLink2, "No, cancel");
                dialog.CommonButtons = TaskDialogCommonButtons.None;

                // Show the dialog and process the result
                TaskDialogResult result = dialog.Show();

                if (result == TaskDialogResult.CommandLink1)
                {
                    ProcessStartInfo psi = new ProcessStartInfo
                    {
                        FileName = url,
                        UseShellExecute = true
                    };
                    Process.Start(psi);
                }

                return Result.Succeeded;
            }
            catch (Autodesk.Revit.Exceptions.OperationCanceledException)
            {
                return Result.Cancelled;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return Result.Failed;
            }
        }
    }
}
