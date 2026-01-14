using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MunicipalServiceApp
{
    public static class ServiceRequestManager
    {
        public static ServiceRequestRBTree RBTree = new ServiceRequestRBTree();
        public static ServiceRequestBST RequestBST = new ServiceRequestBST();
        public static ServiceRequestAVL RequestAVL = new ServiceRequestAVL(); 
            public static MaxHeap PriorityHeap = new MaxHeap();
            public static ServiceRequestGraph DependencyGraph = new ServiceRequestGraph();
            public static int NextRequestId = 1;
            public static Dictionary<int, ServiceRequest> AllRequests = new Dictionary<int, ServiceRequest>();

            public static event Action<ServiceRequest> OnRequestAdded;

        public static ServiceRequest AddNewRequest(Issue issue)
        {
            var request = new ServiceRequest
            {
                RequestId = NextRequestId++,
                Location = issue.Location,
                Category = issue.Category,
                Description = issue.Description,
                AttachmentPath = issue.AttachmentPath,
                Status = "Pending",
                Priority = ServiceRequestHelper.GetPriority(issue.Category),
                Dependencies = ServiceRequestHelper.GetDependencies(issue.Category)
            };

            // Insert into all relevant data structures
            RBTree.Insert(request);          // For RBTree-based searches
            RequestBST.Insert(request);      // For alphabetical sorting by category
            RequestAVL.Insert(request);      // For AVL-based sorting by status
            PriorityHeap.Insert(request);    // For priority-based ordering
            DependencyGraph.AddRequest(request); // Add to dependency graph

            // Add dependencies to the graph
            foreach (var depId in request.Dependencies)
                DependencyGraph.AddDependency(depId, request.RequestId);

            // Add to main dictionary
            AllRequests[request.RequestId] = request;

            // Notify any subscribers/UI
            OnRequestAdded?.Invoke(request);

            return request;
        }



    }
}