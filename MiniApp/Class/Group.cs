using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniApp.Class
{
    internal class Group
    {
        public int No { get; }
      
        private static int group_counter = 100;
        private static Student[] _student;

        public Group()
        {
            string word = "PA";
            No = group_counter++;
            Console.WriteLine($"{word}{No}");
        }

        public static void AddStudent(Student student)
        {
            if (_student == null)
            {
                _student = new Student[0];
            }

            Array.Resize(ref _student, _student.Length + 1);
            _student[_student.Length - 1] = student;

        }
        public Student[] GetAllStudents()
        {
           return _student;
        }

        public Student[] Sort()
        {
            Student[] sorted = new Student[_student.Length];
            Array.Copy(_student, sorted, _student.Length);
            Array.Sort(sorted, (s1, s2) => s1.Point.CompareTo(s2.Point));
            return sorted;

        }
    }
}
