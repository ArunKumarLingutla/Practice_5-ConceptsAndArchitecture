using ConceptsAndArchitecture5;
using NXOpen;
using NXOpen.UF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NXOpenSetUPCSharp
{
    public class ConceptsAndArchitecture5
    {
        //class members
        private static NXOpen.Session theSession = null;
        private static NXOpen.UF.UFSession theUFSession = null;
        private static NXOpen.UI theUI = null;
        public static void Main(string[] args)
        {
            try
            {
                theSession = Session.GetSession();
                theUFSession = NXOpen.UF.UFSession.GetUFSession();
                theUI = NXOpen.UI.GetUI();
                NXOpen.Part workPart = theSession.Parts.Work;
                NXOpen.Part displayPart = theSession.Parts.Display;
                ToolSetup.InitializeTool();

                //Annotations add text to a part
                string[] text = { "NXOpen Note", "Line 2" };
                Point3d origin = new Point3d(10, 10, 0);

                var note = workPart.Annotations.CreateNote(
                    text,
                    origin,
                    AxisOrientation.Horizontal,
                    null, null);

                //Sphere Builder Pattern Example
                BuilderExample.SphereBuilderExample();
            }
            catch (Exception)
            {
                NXLogger.Instance.Dispose();
            }
        }

        public static int GetUnloadOption(string arg)
        {
            //return System.Convert.ToInt32(Session.LibraryUnloadOption.Explicitly);
            return System.Convert.ToInt32(Session.LibraryUnloadOption.Immediately);
            // return System.Convert.ToInt32(Session.LibraryUnloadOption.AtTermination);
        }

        //------------------------------------------------------------------------------
        // Following method cleanup any housekeeping chores that may be needed.
        // This method is automatically called by NX.
        //------------------------------------------------------------------------------
        public static void UnloadLibrary(string arg)
        {
            try
            {
                //---- Enter your code here -----
            }
            catch (Exception ex)
            {
                //---- Enter your exception handling code here -----
                theUI.NXMessageBox.Show("Main", NXMessageBox.DialogType.Error, ex.ToString());
            }
        }
    }
}
/* 
 * conversion tag to object
 
 * Annotations add text to a part
 
 * Builder Parrern -- visit BuilderExample.cs for a complete example
    * Create builder object -- 
    * Modify its properties --
    * Commit the builder to create the object --
    * Destroy the builder --
 
 * 
*/

