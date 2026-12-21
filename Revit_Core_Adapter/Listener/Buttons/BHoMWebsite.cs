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

using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using BH.Engine.UI;
using BH.oM.UI;
using System.Diagnostics;

namespace BH.Revit.Adapter.Core
{
    [Transaction(TransactionMode.Manual)]
    [Regeneration(RegenerationOption.Manual)]
    public class BHoMWebsite : IExternalCommand
    {
        /***************************************************/
        /****              Public methods               ****/
        /***************************************************/

        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            BHoMInformation bHoMInformation = Query.Information();

            ProcessStartInfo processInfo = new ProcessStartInfo
            {
                UseShellExecute = true,
                FileName = bHoMInformation.BHoMWebsite,
            };

            Process.Start(processInfo);
            return Result.Succeeded;
        }

        /***************************************************/
    }
}







