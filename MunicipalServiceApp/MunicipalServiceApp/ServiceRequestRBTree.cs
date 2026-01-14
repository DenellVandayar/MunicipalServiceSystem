using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MunicipalServiceApp
{
    public class ServiceRequestRBTree
    {
        
            private SortedDictionary<string, List<ServiceRequest>> rbTree = new SortedDictionary<string, List<ServiceRequest>>(new PriorityComparer());

            public void Insert(ServiceRequest request)
            {
                if (!rbTree.ContainsKey(request.Priority))
                    rbTree[request.Priority] = new List<ServiceRequest>();
                rbTree[request.Priority].Add(request);
            }

            public List<ServiceRequest> GetAllByPriorityDesc()
            {
                var result = new List<ServiceRequest>();
                foreach (var key in rbTree.Keys.Reverse()) 
                {
                    result.AddRange(rbTree[key]);
                }
                return result;
            }
        }

        public class PriorityComparer : IComparer<string>
        {
            private static readonly Dictionary<string, int> order = new Dictionary<string, int>
    {
        { "Low", 1 },
        { "Medium", 2 },
        { "High", 3 }
    };

            public int Compare(string x, string y) => order[x].CompareTo(order[y]);
        }
    }

