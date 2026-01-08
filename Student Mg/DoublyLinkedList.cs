using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student_Mg
{
    class DoublyLinkedList
    {
        Node head;
        Node tail;

        public Node Head
        {
            get { return head; }
        }

        public void AddFirst(Student student)
        {
            Node newnode = new Node(student);

            if (head == null)
            {
                head = tail = newnode;
            }
            else
            {
                newnode.Next = head;
                head.prev = newnode;
                head = newnode;
            }
        }

        public void AddLast(Student student)
        {
            Node newnode = new Node(student);

            if (tail == null)
            {
                head = tail = newnode;
            }
            else
            {
                tail.Next = newnode;
                newnode.prev = tail;
                tail = newnode;
            }
        }

        public void Display()
        {
            Node current = head;

            while (current != null)
            {
                Console.WriteLine(
                $"{current.Data.id} - {current.Data.name} - {current.Data.province} - {current.Data.average} - {current.Data.Grade}"
                );
                current = current.Next;
            }
        }

        public void SorByName()
        {
            for (Node i = head; i != null; i = i.Next)
            {
                for (Node j = i.Next; j != null; j = j.Next)
                {
                    if (string.Compare(i.Data.name, j.Data.name) > 0)
                    {
                        Student temp = i.Data;
                        i.Data = j.Data;
                        j.Data = temp;

                    }
                }



            }
        }

        public void SortByAverage()
        {
            for (Node i = head; i != null; i = i.Next)
            {
                for (Node j = i.Next; j != null; j = j.Next)
                {
                    if (i.Data.average > j.Data.average)
                    {
                        Student temp = i.Data;
                        i.Data = j.Data;
                        j.Data = temp;


                    }
                }
            }
        }

        public Student SearchByAverage(Node node, double value)
        {
            if (node == null)
                return null;

            if (Math.Abs(node.Data.average - value) < 0.0001)
                return node.Data;

            return SearchByAverage(node.Next, value);

        }

        // public void DeleteById(int id)
        //{
        //  Node current = head;
        //while (current != null)
        //{
        //  if (current.Data.id == id)
        //{
        //  if (current == head)
        //    head = current.Next;
        //  if (current == tail)
        //    tail = current.prev;
        // if (current.prev != null)
        //    current.prev.Next = current.Next;
        // if (current.Next != null)
        //    current.Next.prev = current.prev;

        // return;
        // }
        // current = current.Next;
        // }

        // }
    }
}
