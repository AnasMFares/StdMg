using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student_Mg
{

    class program
    {
        static void Main()
        {
            DoublyLinkedList list = new DoublyLinkedList();
            StudentTree tree = new StudentTree();

            for (int i = 1; i <= 5; i++)
            {
                Student student = new Student();
                Console.WriteLine($"Entering data for student {i}");





                bool validInput = false;
                    

                while (!validInput)
                {
                    try
                    {
                        Console.Write("ID : ");
                        student.id = int.Parse(Console.ReadLine());
                        validInput = true;
                    }
                    catch
                    {
                        Console.WriteLine("Invalid input , please enter a number .");
                    }
                }

                
                

                    Console.Write("Name : ");
                    student.name = Console.ReadLine();
                  
                    Console.Write("province : ");
                    student.province = Console.ReadLine();
                   


                            validInput = false;

                while (!validInput)
                {
                    try
                    {
                        Console.Write("First Exam : ");
                        student.exam1 = double.Parse(Console.ReadLine());
                        validInput = true;
                    }
                    catch

                    {
                        Console.WriteLine("Invalid input , please enter a number .");
                    }
                }
                                validInput = false;

                while (!validInput)
                {
                    try
                    {

                        Console.Write("Second Exam : ");
                        student.exam2 = double.Parse(Console.ReadLine());
                        validInput = true;
                    }
                    catch

                    {
                        Console.WriteLine("Invalid input , please enter a number .");
                    }
                }

                student.CalculateAverage();

                int addChoice = 0;
                bool validAdd = false;

                while (!validAdd)
                {
                    try
                    {
                        Console.WriteLine("Add student :");
                        Console.WriteLine("1 - At the beginning");
                        Console.WriteLine("2 - At the end");

                        addChoice = int.Parse(Console.ReadLine());

                        if (addChoice == 1 || addChoice == 2)
                            validAdd = true;
                                            else
                            Console.WriteLine("Please enter 1 or 2.");
                    }
                    catch
                    {
                        Console.WriteLine("invalid input , please enter a number .");
                    }
                }
                if (addChoice == 1)
                {
                    list.AddFirst(student);
                                        }
                                            else
                {
                    list.AddLast(student);
                }

                tree.Add(student);
                                }
            Console.WriteLine("\n Student List : ");
            list.Display();


            list.SorByName();
            Console.WriteLine("\n After sorting by name :  ");
            list.Display();

            list.SortByAverage();
            Console.WriteLine("\n After sorting by average :  ");
            list.Display();

            Console.WriteLine("Student with average above 85 :");
            tree.DisplayAbove85(tree.Root);

            double value = 0;
            bool valid = false;
            while (!valid)
            {
                try
                {
                    Console.Write("Enter average to search : ");
                    value = double.Parse(Console.ReadLine());
                    valid = true;
                }
                catch
                {
                    Console.WriteLine("invalid input please enter a number ");
                }
            }
            Student result = list.SearchByAverage(list.Head, value);
            if (result != null)
                Console.WriteLine($"Student found : {result.name}");
            else
                Console.WriteLine("Student not found");


            Console.Write("\n enter the student number you want to delete :  ");
            int id = int.Parse(Console.ReadLine());

            tree.Root = tree.Delete(tree.Root, id);

            Console.WriteLine(" After deletion ");
            tree.Display(tree.Root);
        }

    }
}
               

