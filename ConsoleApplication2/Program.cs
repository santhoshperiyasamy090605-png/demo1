using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication2
{
    class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student("anand", 39);
            s1.WelcomeStudent();

            Student s2 = new Student("ravi", 38);
            s2.WelcomeStudent();

            Console.WriteLine(s1);
            Console.WriteLine(s2);

        }
    }
}
