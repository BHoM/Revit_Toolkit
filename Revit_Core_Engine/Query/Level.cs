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
using BH.oM.Base.Attributes;
using System.ComponentModel;
using System.Linq;

namespace BH.Revit.Engine.Core
{
    public static partial class Query
    {
        /***************************************************/
        /****              Public methods               ****/
        /***************************************************/

        [Description("Returns the level that the element is assigned to. Checks LevelId property first, then level parameters, and finally work plane-based host level for family instances.")]
        [Input("element", "Element to get the level from.")]
        [Output("level", "Level that the element is assigned to, or null if not found.")]
        public static Level Level(this Element element)
        {
            // Null check
            if (element == null)
                return null;

            Level level = null;
            Document doc = element.Document;
            ElementId levelId = element.LevelId;

            // First priority: Check LevelId property (most direct way to get level)
            if (levelId.Value() != -1)
                level = doc.GetElement(levelId) as Level;
            if (level != null)
                return level;

            // Second priority: Check level parameters (LevelParameter or BaseLevelParameter)
            Parameter levelParameter = element.LevelParameter() ?? element.BaseLevelParameter();
            if (levelParameter != null)
                level = doc.GetElement(levelParameter?.AsElementId()) as Level;
            if (level != null)
                return level;

            // Third priority: Check if element is work plane-based and hosted on a level
            if (element.IsWorkPlaneLevelBased())
                level = (element as FamilyInstance)?.Host as Level;
            if (level != null)
                return level;

            // Fourth priority: Use the LevelBelow method to find the level below the element's location point
            level = element.Document.LevelBelow(element.LocationPoint());

            return level;
        }

        /***************************************************/
        /****              Private methods               ****/
        /***************************************************/

        [Description("True if element level is work plane based on the level and cannot be changed.")]
        [Input("element", "Element to check if it's work plane level based.")]
        [Output("isWorkPlaneLevelBased", "True if element is work plane based on a level.")]
        private static bool IsWorkPlaneLevelBased(this Element element)
        {
            FamilyInstance familyInstance = element as FamilyInstance;

            if (familyInstance == null || familyInstance.Symbol.Family.FamilyPlacementType != FamilyPlacementType.WorkPlaneBased)
                return false;

            return (familyInstance.Host as Level) != null;
        }

        /***************************************************/
    }
}

