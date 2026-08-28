using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Xml;

public class Program
{

    static void Main(string[] args)
    {
        TreeNode nodeA = new TreeNode(50);
        TreeNode nodeB = new TreeNode(25);
        TreeNode nodeC = new TreeNode(75);
        TreeNode nodeD = new TreeNode(10);
        TreeNode nodeE = new TreeNode(33);
        TreeNode nodeF = new TreeNode(56);
        TreeNode nodeG = new TreeNode(89);
        TreeNode nodeH = new TreeNode(4);
        TreeNode nodeI = new TreeNode(11);
        TreeNode nodeJ = new TreeNode(30);
        TreeNode nodeK = new TreeNode(40);
        TreeNode nodeL = new TreeNode(52);
        TreeNode nodeM = new TreeNode(61);
        TreeNode nodeN = new TreeNode(82);
        TreeNode nodeO = new TreeNode(95);

        nodeA.leftChild = nodeB;
        nodeA.rightChild = nodeC;

        nodeB.leftChild = nodeD;
        nodeB.rightChild = nodeE;
        nodeC.leftChild = nodeF;
        nodeC.rightChild = nodeG;

        nodeD.leftChild = nodeH;
        nodeD.rightChild = nodeI;
        nodeE.leftChild = nodeJ;
        nodeE.rightChild = nodeK;
        nodeF.leftChild = nodeL;
        nodeF.rightChild = nodeM;
        nodeG.leftChild = nodeN;
        nodeG.rightChild = nodeO;

        // Console.WriteLine(TreeNode.Search(33, nodeA)?.value);

        // TreeNode.Insert(45, nodeA);
        // Console.WriteLine(TreeNode.Search(45, nodeA)?.value);
        // nodeA = TreeNode.Delete(45,nodeA);
        // Console.WriteLine(TreeNode.Search(45, nodeA)?.value);
        // nodeA = TreeNode.Delete(50,nodeA);
        // Console.WriteLine(nodeA.value);

        // TreeNode.InorderTraversal(nodeA);

        Console.WriteLine(TreeNode.GreatestNode(nodeA).value);
    }

    class TreeNode
    {
        public int value;
        public TreeNode? leftChild = null;
        public TreeNode? rightChild = null;

        public TreeNode(int value, TreeNode? leftChild = null, TreeNode? rightChild = null)
        {
            this.value = value;
            this.leftChild = leftChild;
            this.rightChild = rightChild;
        }

        public static TreeNode? Search(int searchValue, TreeNode? node)
        {
            if (node == null || node.value == searchValue)
            {
                return node;
            }
            else if(searchValue < node.value)
            {
                return Search(searchValue, node.leftChild);
            }
            else
            {
                return Search(searchValue, node.rightChild);
            }
        }

        public static void Insert(int value, TreeNode? node)
        {
            if (node == null) return;
            if (value < node.value)
            {
                if(node.leftChild == null)
                {
                    node.leftChild = new TreeNode(value);
                }
                else
                {
                    Insert(value, node.leftChild);
                }
            }
            else if (value > node.value)
            {
                if(node.rightChild == null)
                {
                    node.rightChild = new TreeNode(value);
                }
                else
                {
                    Insert(value, node.rightChild);
                }
            }
        }

        public static TreeNode? Delete(int valueToDelete, TreeNode? node)
        {
            if (node == null)
            {
                return null;
            }
            else if (valueToDelete < node.value)
            {
                node.leftChild = Delete(valueToDelete, node.leftChild);
            }
            else if (valueToDelete > node.value)
            {
                node.rightChild = Delete(valueToDelete, node.rightChild);
            }
            else if (valueToDelete == node.value)
            {
                if (node.leftChild == null)
                {
                    return node.rightChild;
                }
                else if (node.rightChild == null)
                {
                    return node.leftChild;
                }
                else
                {
                    node.rightChild = _lift(node.rightChild, node);
                    return node;
                }
            }
            return node;
        }

        private static TreeNode? _lift(TreeNode node, TreeNode nodeToDelete)
        {
            if (node.leftChild != null)
            {
                node.leftChild = _lift(node.leftChild!, nodeToDelete);
                return node;
            }
            else
            {
                nodeToDelete.value = node.value;
                return node.rightChild;
            }
        }

        public static void InorderTraversal(TreeNode? node)
        {
            if (node == null)
            {
                return;
            }
            InorderTraversal(node.leftChild);
            Console.WriteLine(node.value);
            InorderTraversal(node.rightChild);
        }

        public static TreeNode GreatestNode(TreeNode node)
        {
            if(node.rightChild == null)
            {
                return node;
            }
            else
            {
                return GreatestNode(node.rightChild);
            }
        }

    }
    
}