using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Markup;
using System.Windows.Media.Media3D;
using MunicipalServiceApp;

namespace MunicipalServiceApp
{
    // Node class for BST
    public class ServiceRequestBSTNode
    {
        public ServiceRequest Data;
        public ServiceRequestBSTNode Left;
        public ServiceRequestBSTNode Right;

        public ServiceRequestBSTNode(ServiceRequest data)
        {
            Data = data;
            Left = null;
            Right = null;
        }
    }

    // BST class for ordering by Category
    public class ServiceRequestBST
    {
        private ServiceRequestBSTNode root;

        public void Insert(ServiceRequest request)
        {
            root = InsertRec(root, request);
        }

        private ServiceRequestBSTNode InsertRec(ServiceRequestBSTNode node, ServiceRequest request)
        {
            if (node == null)
                return new ServiceRequestBSTNode(request);

            // Compare by Category, then by RequestId as tie-breaker
            int compare = string.Compare(request.Category, node.Data.Category, StringComparison.OrdinalIgnoreCase);
            if (compare < 0 || (compare == 0 && request.RequestId < node.Data.RequestId))
            {
                node.Left = InsertRec(node.Left, request);
            }
            else
            {
                node.Right = InsertRec(node.Right, request);
            }

            return node;
        }

        public List<ServiceRequest> InOrder()
        {
            List<ServiceRequest> list = new List<ServiceRequest>();
            InOrderRec(root, list);
            return list;
        }

        private void InOrderRec(ServiceRequestBSTNode node, List<ServiceRequest> list)
        {
            if (node == null) return;
            InOrderRec(node.Left, list);
            list.Add(node.Data);
            InOrderRec(node.Right, list);
        }
    }
}
