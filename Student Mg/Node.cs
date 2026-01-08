using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student_Mg
{
    class Node
    {
        public Student Data;
        public Node Next;
        public Node prev;

        public Node (Student student)
        {
            Data = student;
        }
    }
}
