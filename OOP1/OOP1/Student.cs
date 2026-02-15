using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace OOP1
{
    internal class Student
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Grade { get; set; }
        private string Password { get; set; }

        public Student(string name, int age, string grade)
        {
            Name = name;
            Age = age;
            Grade = grade;
        }

    }
}
