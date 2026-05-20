using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _180526_AVL_Tree
{
    public class AVLNode
    {
        public int value;
        public AVLNode left;
        public AVLNode right;
        public int height;

        public AVLNode(int value)
        {
            this.value = value;
            this.height = 1;
        }
    }
}
