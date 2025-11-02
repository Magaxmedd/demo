
using DemoProject1;

Student student1 = new Student();
student1._Name = "Ali";
student1._Surname = "Aliyev";
student1.Age = 20;
student1.Point = 95;
Student student2 = new Student();
student2._Name = "Aliye";
student2._Surname = "Aliyeva";
student2.Age = 21;
student2.Point = 96;
Student student3 = new Student();
student3._Name = "Malik";
student3._Surname = "Ahmadov";
student3.Age = 22;
student3.Point = 50;

Group group1 = new Group();
group1.AddStudent(student1);
group1.AddStudent(student2);
group1.AddStudent(student3);
 
Console.WriteLine("All Students:");
foreach (var st in group1.GetAllStudents())
    Console.WriteLine(Student.ShowInfo());

Console.WriteLine("\nSorted Students:");
foreach (var st in group1.Sort())
    Console.WriteLine(st.ShowInfo());

Group g2 = new Group();
Console.WriteLine($"\nFirst Group: {group1.No}");
Console.WriteLine($"Second Group: {g2.No}")