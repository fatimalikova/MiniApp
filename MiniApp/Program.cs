using MiniApp.Class;

namespace MiniApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student1 = new Student("John", "Doe", 20, 85);
            Student student2 = new Student("Jane", "Smith", 22, 92);
            Student student3 = new Student("Alice", "Johnson", 19, 78);
            Student student4 = new Student("Bob", "Brown", 21, 88);

            Student[] students = { student1, student2, student3, student4 };
            foreach (var student in students)
            {
                student.ShowInfo();
            }

            Group group = new Group();
            
            Group.AddStudent(student1);
            Group.AddStudent(student2);
            Group.AddStudent(student3);
            Group.AddStudent(student4);

            Console.WriteLine("\nAll Students in Group:");
            foreach (var student in group.GetAllStudents())
            {
                student.ShowInfo();
            }

            Console.WriteLine("\nSorted Students by Point:");
            foreach (var student in group.Sort())
            {
                student.ShowInfo();
            }

      


        }
    }
}
