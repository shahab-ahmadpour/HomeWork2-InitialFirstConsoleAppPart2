using System;
using System.Collections.Generic;
using System.Text;

namespace HomeWork2.Task1
{
    public class Student
    {
        private string name = "";

        private int age;

        bool isAgeValid = false;


        public string Name
        {
            get { return name; }
            set { if (value == null || value.Trim() == "") { Console.WriteLine("Invalid Name Try Again"); } else { name = value; } }
        }


        public int Age
        {
            get { return age; }
            set { if (value < 0) { Console.WriteLine("Invalid age Try Again"); } else { age = value; isAgeValid = true; }  }
        }

        public void Introduce()
        {
            if (Name == null || Name.Trim() == "" || Age < 0 || !isAgeValid)
            {
                Console.WriteLine("I cannot introduce you. Invalid student information.");
            }
            else
            {
                Console.WriteLine($"Hello, my name is {Name} and I am {Age} years old.");
            }
        }

        public Student(string name, int age)
        {
            Name = name;
            Age = age;
        }
    }
}