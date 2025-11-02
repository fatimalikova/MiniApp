using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniApp.Class
{
    internal class Student
    {
        public int Id { get; }

        private static int student_counter = 1;
        public string Name { get; set; }

        public string Surname { get; set; }

        public int Age { get; set; }

        public int Point { get; set; }

        public Student(string name, string surname, int age, int point)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(surname))
            {
                throw new ArgumentException("Name cannot be null or empty.");
            }
            if (point < 0)
            {
                throw new ArgumentOutOfRangeException("Point must be between 0 and 100.");
            }

            
            Name = name;
            Surname = surname;
            Age = age;
            Point = point;
            Id = student_counter++;


        }

        public void ShowInfo()
        {
            Console.WriteLine($"Id: {Id}, Name: {Name}, Surname: {Surname}, Age: {Age}, Point: {Point}");
        }

        public static bool operator >(Student s1, Student s2)
        {
            return s1.Point > s2.Point;
        }
        public static bool operator <(Student s1, Student s2)
        {
            return s1.Point < s2.Point;
        }
    }
}
