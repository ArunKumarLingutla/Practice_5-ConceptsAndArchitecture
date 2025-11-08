using NXOpen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConceptsAndArchitecture5
{
    public class BuilderExample
    {
        public static void SphereBuilderExample()
        {
            Part workPart = NXOpen.Session.GetSession().Parts.Work;

            //create sphere builder
            NXOpen.Features.SphereBuilder sphereBuilder =workPart.Features.CreateSphereBuilder(null);

            //modify properties
            sphereBuilder.Type =NXOpen.Features.SphereBuilder.Types.CenterPointAndDiameter;
            sphereBuilder.CenterPoint = workPart.Points.CreatePoint(new Point3d(0, 0, 0));
            sphereBuilder.Diameter.RightHandSide = "40";

            // Commit
           //NXOpen.Features.Sphere sphere = (NXOpen.Features.Sphere)sphereBuilder.Commit();
           NXOpen.Features.Sphere sphere = (NXOpen.Features.Sphere)sphereBuilder.CommitFeature();

            // Always destroy builders
            sphereBuilder.Destroy();
        }
    }
}
