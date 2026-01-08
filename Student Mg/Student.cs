using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student_Mg
{
    class Student
    {
        public int id;
        public string name;
        public string province;
        public double exam1;
        public double exam2;
        public double average;
        public Grade Grade;

        public void CalculateAverage()
        {
            average = (exam1 + exam2) / 2;

            if (average >= 85)
                Grade = Grade.Excellent;
            else if (average >= 75)
                Grade = Grade.VeryGood;
            else if (average >= 60)
                Grade = Grade.Good;
            else
                Grade = Grade.Fail;

        }
    }
}
