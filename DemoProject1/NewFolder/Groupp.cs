using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DemoProject1.NewFolder.Group;

namespace DemoProject1.NewFolder;

        public class Student
        {
            public string Name { get; set; }
            public double Point { get; set; }

            public Student(string name, double point)
            {
                Name = name;
                Point = point;
            }

            public override string ToString()
            {
                return $"Name: {Name}, Point: {Point}";
            }
           


       
        }
        
    






