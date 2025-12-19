using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication2
{
    class Student
    {
        //Property is data member
        private string name;
        private int age;

        //constructor
        //class name same as method name
        //must be public
        //no return type
        //default value initialize

        public Student(string username, int userage)
        {
            this.name = username;
            this.age = userage;
        }

        public void WelcomeStudent()
        {
            Console.WriteLine("Welcome" + name);
        }

        public override string ToString()
        {
            return name + "-" + age;
        }
    }
}
