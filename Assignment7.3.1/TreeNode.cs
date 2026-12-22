using System;
using System.Collections.Generic;
using System.ComponentModel.Design.Serialization;
using System.Text;

namespace Assignment7._3._1
{
    public class TreeNode
    {
        public int val;
        public TreeNode left;
        public TreeNode right;
        public TreeNode(int val, TreeNode left, TreeNode right)
        {
            this.val = val;
            this.left = left;
            this.right = right;
        }
        public TreeNode SearchBTS(TreeNode root, int val)
        {
            // while we haven't found the value...
            while (root != null && root.val != val)
            {
                // if val < root.val, move to left node and vice versa.
                root = val < root.val ? root.left : root.right;
            }
            return root;
        }
    }
}
