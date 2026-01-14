using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MunicipalServiceApp
{
    
        public class ServiceRequest
        {
            public int RequestId { get; set; } // Unique ID
            public string Location { get; set; }
            public string Category { get; set; }
            public string Description { get; set; }
            public string AttachmentPath { get; set; }

            public string Priority { get; set; } // Lower = higher priority
            public List<int> Dependencies { get; set; } = new List<int>(); 
            public string Status { get; set; } = "Pending"; 
        }

   

        public static class IssuesRepository
        {
            public static List<ServiceRequest> Issues { get; set; } = new List<ServiceRequest>();
        }
    }

