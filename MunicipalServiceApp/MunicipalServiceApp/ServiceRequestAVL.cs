using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MunicipalServiceApp
{
    public class AVLNode
    {
        public ServiceRequest Data;
        public AVLNode Left;
        public AVLNode Right;
        public int Height;

        public AVLNode(ServiceRequest data)
        {
            Data = data;
            Height = 1;
        }
    }

    public class ServiceRequestAVL
    {
        private AVLNode root;

        private int Height(AVLNode node) => node?.Height ?? 0;

        private int GetBalance(AVLNode node) => node == null ? 0 : Height(node.Left) - Height(node.Right);

        private AVLNode RightRotate(AVLNode y)
        {
            AVLNode x = y.Left;
            AVLNode T2 = x.Right;

            x.Right = y;
            y.Left = T2;

            y.Height = Math.Max(Height(y.Left), Height(y.Right)) + 1;
            x.Height = Math.Max(Height(x.Left), Height(x.Right)) + 1;

            return x;
        }

        private AVLNode LeftRotate(AVLNode x)
        {
            AVLNode y = x.Right;
            AVLNode T2 = y.Left;

            y.Left = x;
            x.Right = T2;

            x.Height = Math.Max(Height(x.Left), Height(x.Right)) + 1;
            y.Height = Math.Max(Height(y.Left), Height(y.Right)) + 1;

            return y;
        }

        // --- Helper to define status ordering ---
        private int StatusOrder(ServiceRequest r)
        {
            switch (r.Status)
            {
                case "Pending": return 1;
                case "InProgress": return 2;
                case "Resolved": return 3;
                default: return 4;
            }
        }

        public void Insert(ServiceRequest request)
        {
            root = InsertRec(root, request);
        }

        private AVLNode InsertRec(AVLNode node, ServiceRequest request)
        {
            if (node == null) return new AVLNode(request);

            if (StatusOrder(request) < StatusOrder(node.Data) ||
                (StatusOrder(request) == StatusOrder(node.Data) && request.RequestId < node.Data.RequestId))
            {
                node.Left = InsertRec(node.Left, request);
            }
            else
            {
                node.Right = InsertRec(node.Right, request);
            }

            node.Height = 1 + Math.Max(Height(node.Left), Height(node.Right));
            int balance = GetBalance(node);

            // Left Left
            if (balance > 1 && StatusOrder(request) < StatusOrder(node.Left.Data))
                return RightRotate(node);

            // Right Right
            if (balance < -1 && StatusOrder(request) > StatusOrder(node.Right.Data))
                return LeftRotate(node);

            // Left Right
            if (balance > 1 && StatusOrder(request) > StatusOrder(node.Left.Data))
            {
                node.Left = LeftRotate(node.Left);
                return RightRotate(node);
            }

            // Right Left
            if (balance < -1 && StatusOrder(request) < StatusOrder(node.Right.Data))
            {
                node.Right = RightRotate(node.Right);
                return LeftRotate(node);
            }

            return node;
        }

        public List<ServiceRequest> InOrder()
        {
            List<ServiceRequest> list = new List<ServiceRequest>();
            InOrderRec(root, list);
            return list;
        }

        private void InOrderRec(AVLNode node, List<ServiceRequest> list)
        {
            if (node == null) return;
            InOrderRec(node.Left, list);
            list.Add(node.Data);
            InOrderRec(node.Right, list);
        }

        public void Remove(ServiceRequest request)
        {
            root = RemoveRec(root, request);
        }

        private AVLNode RemoveRec(AVLNode node, ServiceRequest request)
        {
            if (node == null) return null;

            if (StatusOrder(request) < StatusOrder(node.Data) ||
                (StatusOrder(request) == StatusOrder(node.Data) && request.RequestId < node.Data.RequestId))
            {
                node.Left = RemoveRec(node.Left, request);
            }
            else if (StatusOrder(request) > StatusOrder(node.Data) ||
                     (StatusOrder(request) == StatusOrder(node.Data) && request.RequestId > node.Data.RequestId))
            {
                node.Right = RemoveRec(node.Right, request);
            }
            else
            {
                // Node found
                if (node.Left == null || node.Right == null)
                {
                    node = node.Left ?? node.Right;
                }
                else
                {
                    // Node with two children: get inorder successor
                    AVLNode successor = MinValueNode(node.Right);
                    node.Data = successor.Data;
                    node.Right = RemoveRec(node.Right, successor.Data);
                }
            }

            if (node == null) return null;

            // Update height and balance
            node.Height = 1 + Math.Max(Height(node.Left), Height(node.Right));
            int balance = GetBalance(node);

            // Left Left
            if (balance > 1 && GetBalance(node.Left) >= 0)
                return RightRotate(node);

            // Left Right
            if (balance > 1 && GetBalance(node.Left) < 0)
            {
                node.Left = LeftRotate(node.Left);
                return RightRotate(node);
            }

            // Right Right
            if (balance < -1 && GetBalance(node.Right) <= 0)
                return LeftRotate(node);

            // Right Left
            if (balance < -1 && GetBalance(node.Right) > 0)
            {
                node.Right = RightRotate(node.Right);
                return LeftRotate(node);
            }

            return node;
        }


        public List<ServiceRequest> SearchByText(string query)
        {
            var results = new List<ServiceRequest>();
            query = query.ToLower();

            void Traverse(AVLNode node)
            {
                if (node == null) return;

                // Check if any field contains the search text
                if ((node.Data.Category != null && node.Data.Category.ToLower().Contains(query)) ||
                    (node.Data.Location != null && node.Data.Location.ToLower().Contains(query)) ||
                    (node.Data.Description != null && node.Data.Description.ToLower().Contains(query)))
                {
                    results.Add(node.Data);
                }

                Traverse(node.Left);
                Traverse(node.Right);
            }

            Traverse(root);
            return results;
        }



        private AVLNode MinValueNode(AVLNode node)
        {
            AVLNode current = node;
            while (current.Left != null)
                current = current.Left;
            return current;
        }

    }
}
