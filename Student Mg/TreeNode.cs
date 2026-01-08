using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student_Mg
{
    class TreeNode
    {
        public Student Data;
        public TreeNode left;
        public TreeNode Right;

        public TreeNode(Student student)
        {
            Data = student;
            left = null;
            Right = null;
        }
    }
}

