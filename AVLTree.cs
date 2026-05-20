using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _180526_AVL_Tree
{
    public class AVLTree
    {
        public AVLNode root;
        public int GetHeight(AVLNode node)
        {
            if (node == null)
            {
                return 0;
            }
            return node.height;
        }

        public void UpdateHeight(AVLNode node)
        {
            if (node == null)
            {
                return;
            }
            int leftH = GetHeight(node.left);
            int rightH = GetHeight(node.right);
            node.height = 1 + Math.Max(leftH, rightH);
        }

        public int GetBalance(AVLNode node)
        {
            if (node == null)
            {
                return 0;
            }
            return GetHeight(node.left) - GetHeight(node.right);
        }
        public AVLNode RotateRight(AVLNode y)
        {
            AVLNode x = y.left;
            AVLNode T2 = x.right;

            x.right = y;
            y.left = T2;

            UpdateHeight(y);
            UpdateHeight(x);
            return x;
        }

        public AVLNode RotateLeft(AVLNode x)
        {
            AVLNode y = x.right;
            AVLNode T2 = y.left;

            y.left = x;
            x.right = T2;

            UpdateHeight(x);
            UpdateHeight(y);
            return y;
        }
        public AVLNode BalanceNode(AVLNode node, ref long opCount)
        {
            if (node == null)
            {
                return null;
            }
            UpdateHeight(node);
            int balance = GetBalance(node);
            opCount++;

            if (balance > 1)
            {
                opCount++;
                if (GetBalance(node.left) < 0)
                {
                    opCount++;
                    node.left = RotateLeft(node.left);
                }
                return RotateRight(node);
            }

            if (balance < -1)
            {
                opCount++;
                if (GetBalance(node.right) > 0)
                {
                    opCount++;
                    node.right = RotateRight(node.right);
                }
                return RotateLeft(node);
            }

            return node;
        }
        public AVLNode InsertNode(AVLNode node, int value, ref long opCount)
        {
            opCount++;
            if (node == null)
            {
                return new AVLNode(value);
            }

            opCount++;
            if (value < node.value)
            {
                node.left = InsertNode(node.left, value, ref opCount);
            }
            else if (value > node.value)
            {
                node.right = InsertNode(node.right, value, ref opCount);
            }
            else
            {
                return node;
            }

            return BalanceNode(node, ref opCount);
        }

        public void Add(int value, ref long opCount)
        {
            root = InsertNode(root, value, ref opCount);
        }
        public bool Find(int value, ref long opCount)
        {
            AVLNode current = root;
            while (current != null)
            {
                opCount++;
                if (value == current.value)
                {
                    return true;
                }
                opCount++;
                if (value < current.value)
                {
                    current = current.left;
                }
                else
                {
                    current = current.right;
                }
            }
            return false;
        }
        public AVLNode FindMin(AVLNode node)
        {
            while (node.left != null)
            {
                node = node.left;
            }
            return node;
        }
        public AVLNode DeleteNode(AVLNode node, int value, ref long opCount)
        {
            opCount++;
            if (node == null)
            {
                return null;
            }

            opCount++;
            if (value < node.value)
            {
                node.left = DeleteNode(node.left, value, ref opCount);
            }
            else if (value > node.value)
            {
                node.right = DeleteNode(node.right, value, ref opCount);
            }
            else
            {
                if (node.left == null || node.right == null)
                {
                    AVLNode temp;
                    if (node.left != null)
                    {
                        temp = node.left;
                    }
                    else
                    {
                        temp = node.right;
                    }
                    if (temp == null)
                    {
                        temp = node;
                        node = null;
                    }
                    else
                    {
                        node = temp;
                    }
                }
                else
                {
                        AVLNode temp = FindMin(node.right);
                        node.value = temp.value;
                        node.right = DeleteNode(node.right, temp.value, ref opCount);
                }
            }
            if (node == null)
            {
                return null;
            }
            return BalanceNode(node, ref opCount);
        }
        public bool Remove(int value, ref long opCount)
        {
            int oldCount = CountAllNodes(root);
            root = DeleteNode(root, value, ref opCount);
            int newCount = CountAllNodes(root);
            return newCount < oldCount;
        }
        private int CountAllNodes(AVLNode node)
        {
            if (node == null)
            {
                return 0;
            }
            return 1 + CountAllNodes(node.left) + CountAllNodes(node.right);
        }
    }
}
