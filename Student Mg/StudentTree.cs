using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student_Mg
{
    class StudentTree
    {
        public TreeNode Root;

        public StudentTree()
        {
            Root = null;
        }

        public void Add(Student student)
        {
            Root = AddRec(Root, student);
        }
        private TreeNode AddRec(TreeNode Node, Student student)
        {
            if (Node == null)
                return new TreeNode(student);
            if (student.id < Node.Data.id)
                Node.left = AddRec(Node.left, student);
            else
                Node.Right = AddRec(Node.Right, student);
            return Node;
        }

        public void DisplayAbove85(TreeNode node)
        {
            if (node == null)
                return;

            DisplayAbove85(node.left);
            if (node.Data.average > 85)
            {
                Console.WriteLine(
                    node.Data.id + "-" +
                    node.Data.name + "-" +
                    node.Data.average
                    );
            }
            DisplayAbove85(node.Right);
        }

        public TreeNode Delete(TreeNode node, int id)
        {
            if (node == null)
                return null;

            if (id < node.Data.id)
                node.left = Delete(node.left, id);
            else if (id > node.Data.id)
                node.Right = Delete(node.Right, id);
            else
            {
                if (node.left == null && node.Right == null)
                    return null;

                if (node.left == null)
                    return node.Right;

                if (node.Right == null)
                    return node.left;

                TreeNode min = FindMin(node.Right);
                node.Data = min.Data;
                node.Right = Delete(node.Right, min.Data.id);

            }
            return node;
        }

        private TreeNode FindMin(TreeNode node)
        {
            while (node.left != null)
                node = node.left;
            return node;

        }

        public void Display(TreeNode node)
        {
            if (node == null)
                return;

            Display(node.left);
            Console.WriteLine(
                node.Data.id + "-" +
                node.Data.name + "-" +
                node.Data.average
                );
            Display(node.Right);
        }
    }
    } 

