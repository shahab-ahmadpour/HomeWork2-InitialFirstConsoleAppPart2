using System;
using System.Collections.Generic;
using System.Text;

namespace HomeWork2.Task1
{
    public class Student
    {
        private string name;

        private int age;


        public string Name
        {
            get { return name; }
            set { name = value; }
        }


        public int Age
        {
            get { return age; }
            set { age = value; }
        }

        public void Introduce()
        {
            Console.WriteLine($"Hello, my name is {Name} and I am {Age} years old.");
        }

        public Student(string name, int age)
        {
            Name = name;
            Age = age;
        }
    }

    //public class Program
    //{
    //    public static void Main(string[] args)
    //    {
    //        Student st1 = new Student("shahab", 30);
    //        Student st2 = new Student("Ali", 25);

    //        st1.Introduce();

    //        st2.Introduce();

    //    }
    //}

}
