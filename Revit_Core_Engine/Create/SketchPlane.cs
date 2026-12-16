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
using BH.oM.Adapters.Revit;
using BH.oM.Base.Attributes;
using System;
using System.ComponentModel;
using System.Linq;

namespace BH.Revit.Engine.Core
{
    public static partial class Create
    {
        /***************************************************/
        /****              Public methods               ****/
        /***************************************************/

        [Description("Creates SketchPlane based on the input plane. If a sketchplane in this plane already exists, it is returned without creating a new object.")]
        [Input("document", "Revit document, in which the new SketchPlane will be created.")]
        [Input("plane", "Plane, in which SketchPlane will be created.")]
        [Input("tolerance", "Tolerance used when checking whether a plane with same geometry already exists.")]
        [Output("sketchPlane", "SketchPlane created based on the input plane.")]
        public static SketchPlane SketchPlane(Document document, Plane plane, double tolerance = Tolerance.Angle)
        {
            SketchPlane existing = new FilteredElementCollector(document).OfClass(typeof(SketchPlane)).OfType<SketchPlane>().FirstOrDefault(x => 1 - Math.Abs(x.GetPlane().Normal.DotProduct(plane.Normal)) <= tolerance && x.GetPlane().Distance(plane.Origin) <= tolerance);
            if (existing != null)
            {
                BH.Engine.Base.Compute.RecordNote("Sketch plane with matching geometry already exists in the model, it has been reused.");
                return existing;
            }

            return Autodesk.Revit.DB.SketchPlane.Create(document, plane);
        }

        /***************************************************/
    }
}


