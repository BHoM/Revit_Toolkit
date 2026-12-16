/*
 * This file is part of the Buildings and Habitats object Model (BHoM)
 * Copyright (c) 2015 - 2027, the respective contributors. All rights reserved.
 *
 * Each contributor holds copyright over their respective contributions.
 * The project versioning (Git) records all such contribution source information.
 *                                           
 *                                                                              
 * The BHoM is free software: you can redistribute it and/or modify         
 * it under the terms of the GNU Lesser General Public License as published by  
 * the Free Software Foundation, either version 3.0 of the License, or          
 * (at your option) any later version.                                          
 *                                                                              
 * The BHoM is distributed in the hope that it will be useful,              
 * but WITHOUT ANY WARRANTY; without even the implied warranty of               
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the                 
 * GNU Lesser General Public License for more details.                          
 *                                                                            
 * You should have received a copy of the GNU Lesser General Public License     
 * along with this code. If not, see <https://www.gnu.org/licenses/lgpl-3.0.html>.      
 */

using Autodesk.Revit.DB;
using BH.Engine.Adapters.Revit;
using BH.Engine.Geometry;
using BH.oM.Adapters.Revit.Settings;
using BH.oM.Base;
using BH.oM.Base.Attributes;
using BH.oM.Geometry;
using BH.oM.Physical.Elements;
using System.Collections.Generic;
using System.ComponentModel;

namespace BH.Revit.Engine.Core
{
    public static partial class Convert
    {
        /***************************************************/
        /****               Public Methods              ****/
        /***************************************************/

        [Description("Converts a Revit FamilyInstance to BH.oM.Physical.Elements.PileFoundation.")]
        [Input("familyInstance", "Revit FamilyInstance to be converted.")]
        [Input("settings", "Revit adapter settings to be used while performing the convert.")]
        [Input("refObjects", "Optional, a collection of objects already processed in the current adapter action, stored to avoid processing the same object more than once.")]
        [Output("pileFoundation", "BH.oM.Physical.Elements.PileFoundation resulting from converting the input Revit FamilyInstance.")]
        public static PileFoundation PileFoundationFromRevit(this FamilyInstance familyInstance, RevitSettings settings = null, Dictionary<string, List<IBHoMObject>> refObjects = null)
        {
            settings = settings.DefaultIfNull();

            PileFoundation pileFoundation = refObjects.GetValue<PileFoundation>(familyInstance.Id);
            if (pileFoundation != null)
                return pileFoundation;

            PlanarSurface location = familyInstance.LocationSurfacePadFoundation(settings);
            oM.Physical.Constructions.Construction construction = familyInstance.ConstructionPadFoundation(settings, refObjects);
            PadFoundation pileCap = BH.Engine.Physical.Create.PadFoundation(location, construction, familyInstance.FamilyTypeFullName());

            oM.Geometry.Plane padPlane = location.FitPlane();
            List<Pile> piles = new List<Pile>();
            foreach (ElementId pileId in familyInstance.GetSubComponentIds())
            {
                FamilyInstance pileInstance = familyInstance.Document.GetElement(pileId) as FamilyInstance;
                Pile pile = pileInstance.PileFromRevit(settings, refObjects);

                if (pile.Location is oM.Geometry.Line line)
                    line.End = line.End.ProjectAlong(padPlane, line.Direction());
                else
                    BH.Engine.Base.Compute.RecordWarning($"Could not extend the pile to the top of the cap because the pile is not linear. ElementId: {familyInstance.Id.Value()}");

                piles.Add(pile);
            }

            pileFoundation = BH.Engine.Physical.Create.PileFoundation(pileCap, piles, familyInstance.FamilyTypeFullName());

            //Set identifiers, parameters & custom data
            pileFoundation.SetIdentifiers(familyInstance);
            pileFoundation.CopyParameters(familyInstance, settings.MappingSettings);
            pileFoundation.SetProperties(familyInstance, settings.MappingSettings);

            refObjects.AddOrReplace(familyInstance.Id, pileFoundation);
            return pileFoundation;
        }

        /***************************************************/
    }
}

