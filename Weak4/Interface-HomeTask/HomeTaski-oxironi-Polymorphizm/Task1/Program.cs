using  Task1;

Student student1 = new Student( "Akbar","Dushanbe", 30 );
Student student2 = new Student( "Shahrom","Dushanbe", 50 );
student1.AddCourseGrade("C#",65);
student1.AddCourseGrade("C++",100);
student2.AddCourseGrade("HTML", 90);
Console.WriteLine(student1.GetAverage());
Console.WriteLine(student1.ToString());
student1.PrintGrades();
Console.WriteLine(student2.GetAverage());
Console.WriteLine(student2.ToString());
student2.PrintGrades();