using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoProject1
{
    internal class Student:Group
    {
        internal string _Surname;
        internal string _Name;

        public int Id { get; }
     public string Name { get;   set; }
     public string Surname { get;  set; }
     public int Age { get;   set; }
     public int Point { get;   set; }
     public void ShowInfo()
     {
         Console.WriteLine($"Name:{Name},Surname:{Surname}, Age:{Age}, Point:{Point}");

     }


}


}
