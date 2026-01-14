using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MunicipalServiceApp
{
    public class MaxHeap
    {
        private List<ServiceRequest> heap = new List<ServiceRequest>();

        // Helper to map text priority to numeric value for comparison
        private int PriorityValue(string priority)
        {
            switch (priority)
            {
                case "Low":
                    return 1;
                case "Medium":
                    return 2;
                case "High":
                    return 3;
                default:
                    return 2; // default Medium
            }
        }


        public void Insert(ServiceRequest req)
        {
            heap.Add(req);
            int i = heap.Count - 1;

            while (i > 0)
            {
                int parent = (i - 1) / 2;
                if (PriorityValue(heap[i].Priority) <= PriorityValue(heap[parent].Priority))
                    break;

                // Swap
                var temp = heap[i];
                heap[i] = heap[parent];
                heap[parent] = temp;

                i = parent;
            }
        }

        // Returns a list sorted from High → Medium → Low
        public List<ServiceRequest> GetAll()
        {
            // Create a copy so we don’t modify the internal heap
            var sortedList = new List<ServiceRequest>(heap);
            sortedList.Sort((a, b) => PriorityValue(b.Priority).CompareTo(PriorityValue(a.Priority)));
            return sortedList;
        }
    }
}
