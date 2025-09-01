using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;

namespace Student
{
    namespace Model
    {
       public class StudentModel
        {
            int id;
            string name;
            int marks;
           public StudentModel(int id, string name, int marks)
            {
                this.id = id;
                this.name = name;
                this.marks = marks;
            }
            public void DisplayInfo()
            {
                WriteLine("Student Details "+name);

            }
            public void UpdateMarks(ref int newMarks)
            {
                marks = newMarks+1;
                newMarks = marks;
                WriteLine( "Original value "+marks);
            }
            public void IsPassed(int marks)
            {
                if (marks > 40)
                {
                    WriteLine("Passed");
                }
            }
            public void run()
            {
                int marks = 5;
                UpdateMarks(ref marks);
                WriteLine("After reference value " + marks);
                
             // WriteLine("Roshni checking this for only commi8tting");
                DisplayInfo();
                
            }
        }
    }
    
}
