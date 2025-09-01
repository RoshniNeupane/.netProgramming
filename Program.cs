using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Student.Model;

namespace Student
{
   
    class Program
    {
        static void Main(string[] args)
        {
            var Student = new StudentModel(1,"Roshni",98);
            Student.run();
            

            
        }
    }
}
