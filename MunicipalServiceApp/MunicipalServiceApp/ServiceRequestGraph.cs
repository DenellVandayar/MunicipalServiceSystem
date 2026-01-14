using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MunicipalServiceApp
{
    public class ServiceRequestGraph
    {
        
        private Dictionary<int, List<(int toRequestId, int weight)>> adjacencyList
            = new Dictionary<int, List<(int, int)>>();

        public void AddRequest(ServiceRequest request)
        {
            if (!adjacencyList.ContainsKey(request.RequestId))
                adjacencyList[request.RequestId] = new List<(int, int)>();
        }

        // Add a dependency with optional weight (default = 1)
        public void AddDependency(int fromRequestId, int toRequestId, int weight = 1)
        {
            if (!adjacencyList.ContainsKey(fromRequestId))
                adjacencyList[fromRequestId] = new List<(int, int)>();

            if (!adjacencyList[fromRequestId].Any(e => e.toRequestId == toRequestId))
                adjacencyList[fromRequestId].Add((toRequestId, weight));

            // Undirected graph: add reverse edge
            if (!adjacencyList.ContainsKey(toRequestId))
                adjacencyList[toRequestId] = new List<(int, int)>();
            if (!adjacencyList[toRequestId].Any(e => e.toRequestId == fromRequestId))
                adjacencyList[toRequestId].Add((fromRequestId, weight));
        }

        // Existing method: keep for backward compatibility
        public List<string> GetGraphRepresentation(Dictionary<int, ServiceRequest> allRequests)
        {
            var result = new List<string>();
            foreach (var kvp in adjacencyList)
            {
                int id = kvp.Key;
                var request = allRequests.ContainsKey(id) ? allRequests[id] : null;
                string line = request != null
                    ? $"Request {id} ({request.Category}, {request.Status}) -> "
                    : $"Request {id} -> ";

                if (kvp.Value.Count > 0)
                    line += string.Join(", ", kvp.Value.Select(e => $"{e.toRequestId} (w:{e.weight})"));
                else
                    line += "No dependencies";

                result.Add(line);
            }
            return result;
        }

        // --- MST using Prim's Algorithm ---
        public List<(int from, int to, int weight)> GetMST()
        {
            var mstEdges = new List<(int, int, int)>();
            if (adjacencyList.Count == 0) return mstEdges;

            var visited = new HashSet<int>();
            var pq = new SortedSet<(int weight, int from, int to)>();

            int start = adjacencyList.Keys.First();
            visited.Add(start);

            foreach (var edge in adjacencyList[start])
                pq.Add((edge.weight, start, edge.toRequestId));

            while (pq.Count > 0)
            {
                var smallest = pq.Min;
                pq.Remove(smallest);

                int w = smallest.weight;
                int from = smallest.from;
                int to = smallest.to;

                if (visited.Contains(to)) continue;

                visited.Add(to);
                mstEdges.Add((from, to, w));

                foreach (var edge in adjacencyList[to])
                    if (!visited.Contains(edge.toRequestId))
                        pq.Add((edge.weight, to, edge.toRequestId));
            }

            return mstEdges;
        }

        // Get MST order for displaying in the ListBox
        public List<int> GetMSTOrder()
        {
            var mstEdges = GetMST();
            var order = new List<int>();
            var added = new HashSet<int>();

            foreach (var edge in mstEdges)
            {
                if (!added.Contains(edge.from)) { order.Add(edge.from); added.Add(edge.from); }
                if (!added.Contains(edge.to)) { order.Add(edge.to); added.Add(edge.to); }
            }

            // Add any remaining nodes not connected
            foreach (var node in adjacencyList.Keys)
                if (!added.Contains(node)) order.Add(node);

            return order;
        }

        // Display MST in ListBox-friendly format
        public List<string> GetMSTDisplay(Dictionary<int, ServiceRequest> allRequests)
        {
            var order = GetMSTOrder();
            var display = new List<string>();

            foreach (var id in order)
            {
                if (!allRequests.TryGetValue(id, out var req)) continue;
                var unresolvedDeps = req.Dependencies
                                        .Where(d => allRequests.ContainsKey(d) && allRequests[d].Status != "Resolved")
                                        .ToList();
                string deps = unresolvedDeps.Count > 0 ? $" | Depends on: {string.Join(",", unresolvedDeps)}" : "";
                display.Add($"ID: {req.RequestId} | Location: {req.Location} | Category: {req.Category} | Status: {req.Status} | Priority: {req.Priority}{deps}");
            }

            return display;
        }

    }
}
