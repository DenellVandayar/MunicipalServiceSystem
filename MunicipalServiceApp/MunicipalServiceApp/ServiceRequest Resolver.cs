using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MunicipalServiceApp
{
    public static class ServiceRequestResolver
    {
        public static List<ServiceRequest> GetResolveOrder(Dictionary<int, ServiceRequest> allRequests)
        {
            List<ServiceRequest> result = new List<ServiceRequest>();
            HashSet<int> visited = new HashSet<int>();
            HashSet<int> tempMark = new HashSet<int>();

            bool Visit(int requestId)
            {
                if (tempMark.Contains(requestId))
                    throw new Exception("Cycle detected in dependencies!");

                if (!visited.Contains(requestId))
                {
                    tempMark.Add(requestId);

                    foreach (var depId in ServiceRequestManager.DependencyGraph.GetDependenciesForRequest(requestId))
                        Visit(depId);

                    tempMark.Remove(requestId);
                    visited.Add(requestId);
                    result.Add(allRequests[requestId]);
                }

                return true;
            }

            foreach (var reqId in allRequests.Keys)
                Visit(reqId);

            return result;
        }
    }

    // Extension for ServiceRequestGraph to get dependencies
    public static class ServiceRequestGraphExtensions
    {
        public static List<int> GetDependenciesForRequest(this ServiceRequestGraph graph, int requestId)
        {
            var field = typeof(ServiceRequestGraph).GetField("adjacencyList", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var adjacencyList = field.GetValue(graph) as Dictionary<int, List<int>>;
            if (adjacencyList.ContainsKey(requestId))
                return adjacencyList[requestId];
            return new List<int>();
        }
    }
}