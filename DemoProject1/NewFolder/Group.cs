using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoProject1.NewFolder
{
    internal class Group
    {
        private static int _groupCounter = 101;
        private Student[] _students;

        public string No { get; }
        public Group()
        {
            No = $"AP{_groupCounter}";
            _groupCounter++;
            _students = new Student[0];
        }
        public void AddStudent(Student student)
        {
            if (student == null)
                Console.WriteLine("Student null ola bilmir");

            Array.Resize(ref _students, _students.Length + 1);
            _students[_students.Length - 1] = student;
        }
        public Student[] GetAllStudents()
        {
            return _students;
        }

        
        public Student[] Sort()
        {
             
            Student[] sorted = (Student[])_students.Clone();


            object value = Array.Sort(static (student1, student2);

            return sorted;
        }
        public void Students()
        {
            foreach (var student in _students)
            {
                Console.WriteLine(student);
            }
        }
    }
}
