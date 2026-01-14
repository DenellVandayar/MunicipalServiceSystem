using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MunicipalServiceApp
{
    public static class ServiceRequestHelper
    {
        // Hardcoded categories
        public static List<string> Categories = new List<string>
{
    "Road Damage",
    "Garbage",
    "Electricity",
    "Water Supply",
    "Plumbing",
    "Street Lighting",
    "Parks & Recreation",
    "Traffic Signals",
    "Sewage",
    "Building Inspection",
    "Other"
};

        private static Dictionary<string, List<string>> CategoryDependencies = new Dictionary<string, List<string>>
{
    { "Road Damage", new List<string>{ "Electricity", "Water Supply" } },
    { "Street Lighting", new List<string>{ "Electricity" } },
    { "Traffic Signals", new List<string>{ "Electricity" } },
    { "Plumbing", new List<string>{ "Water Supply" } },
    { "Parks & Recreation", new List<string>{ "Water Supply" } },
    { "Building Inspection", new List<string>{ "Public Safety" } },
    { "Garbage", new List<string>{ "Road Damage" } },
    { "Electricity", new List<string>() },
    { "Water Supply", new List<string>() },
    { "Sewage", new List<string>() },
    { "Other", new List<string>() }
};


        // Hardcoded priorities (1 = highest)
        private static Dictionary<string, string> CategoryPriority = new Dictionary<string, string>
{
    { "Road Damage", "Medium" },
    { "Electricity", "High" },
    { "Water Supply", "High" },
    { "Plumbing", "Medium" },
    { "Street Lighting", "High" },
    { "Parks & Recreation", "Low" },
    { "Traffic Signals", "High" },
    { "Sewage", "High" },
    { "Building Inspection", "Medium" },
    { "Garbage", "Low" },
    { "Other", "Medium" }
};


        // Get priority as text
        public static string GetPriority(string category)
        {
            return CategoryPriority.ContainsKey(category) ? CategoryPriority[category] : "Medium";
        }


        

       

        public static string GetPriorityText(string category)
        {
            switch (category)
            {
                
                case "Road Damage": return "Medium";
                case "Electricity": return "High";
                case "Water Supply": return "High";
                case "Garbage": return "Low";
                default: return "Medium";
            }
        }



        // Get dependencies as IDs
        public static List<int> GetDependencies(string category)
        {
            List<int> deps = new List<int>();
            if (CategoryDependencies.ContainsKey(category))
            {
                foreach (var depCategory in CategoryDependencies[category])
                {
                    foreach (var existing in ServiceRequestManager.AllRequests.Values)
                    {
                        if (existing.Category == depCategory && existing.Status != "Resolved")
                            deps.Add(existing.RequestId);
                    }
                }
            }
            return deps;
        }
    }
}
