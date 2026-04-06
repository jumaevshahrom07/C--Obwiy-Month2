using Domain;
using Domain.Models;
using Infrastructor;
using Infrastructor.Services;

StudentServices studentServices = new StudentServices();
Student student = new Student()
{
    Id = 1,
    Firstname = "Shahrom",
    Lastname = "Jumaev",
    BirthDate = new DateTime (2007,11,15),
    Address = "Dushanbe",
};

Student student1 = new Student()
{
    Id = 2,
    Firstname = "Shahboz",
    Lastname = "Davlatov",
    BirthDate = new DateTime (2009,07,22),
    Address = "Hisor",  
};


TeacherServices teacherServices = new TeacherServices();
Teachers teacher1 = new Teachers()
{
    Id = 1,
    Firstname = "Akbar",
    Lastname = "Jumaev",
    Position = "Directore",
    ExperienceAmount = 5,
};
Teachers teacher2 = new Teachers()
{
    Id = 2,
    Firstname = "Abdullo",
    Lastname = "Hamidov",
    Position = "Zavch",
    ExperienceAmount = 10,
};

CourseServices courseServices = new CourseServices();
Course course1 = new Course()
{
    Id = 1,
    Title = "C# Basics",
    Description = "Learning OOP in C#",
    Fee = 500,
    HasDiscount = true
};

Course course2 = new Course()
{

    Id = 2,
    Title = "Html Basics",
    Description = "Function",
    Fee = 500,
    HasDiscount = false
};  


PostServices postServices = new PostServices();
Post post1 = new Post()
{
    Id = 1,
    Title = "My first post",
    Description = "This is my description",
    VoitAmount = 10,
    CreatedAt = new DateTime(2007,11,15)
};


Post post2 = new Post()
{
    Id = 1,
    Title = "My second post",
    Description = "This is my final",
    VoitAmount = 20,
    CreatedAt = new DateTime(2026,08,20)
};


studentServices.AddStudents(student);
studentServices.AddStudents(student1);
Console.WriteLine("Add talaba");

foreach (var item in studentServices.GetStudents())
{
    Console.WriteLine($"{item.Id}\t {item.Firstname}\t {item.Lastname}\t {item.Address}");
}

Console.WriteLine("Studenti nav");

Student student3 = new Student()
{
    Id = 2,
    Firstname = "MuhammadAli",
    Lastname = "Davlatbekov",
    BirthDate = new DateTime(2018, 01, 17),
    Address = "Hisor"
};

studentServices.UpdateStudent(student3);

Console.WriteLine("Updating student is done.");

foreach (var item in studentServices.GetStudents())
{
    Console.WriteLine($"{item.Id}\n{item.Firstname}\n{item.Lastname}\n{item.BirthDate}\n{item.Address}");
}

Console.WriteLine("Showing student after updating");

studentServices.DeleteStudent(2);

Console.WriteLine("Deleting student is done");

foreach (var item in studentServices.GetStudents())
{
    Console.WriteLine($"{item.Id}\n{item.Firstname}\n{item.Lastname}\n{item.BirthDate}\n{item.Address}");
}

Console.WriteLine("Showing student after deleting");







teacherServices.AddTeacher(teacher1);
teacherServices.AddTeacher(teacher2);

Console.WriteLine("Adding teacher is done.");

foreach (var item in teacherServices.GetTeachers())
{
    Console.WriteLine($"{item.Id}\n{item.Firstname}\n{item.Lastname}\n{item.Position}\n{item.ExperienceAmount}");
}

Console.WriteLine("Showing information about teacher is done.");

Teachers teacher3 = new Teachers()
{
    Id = 2,
    Firstname = "Ali",
    Lastname = "Kurbonov",
    Position = "Senior",
    ExperienceAmount = 10
};

teacherServices.UpdateTeacher(teacher3);

Console.WriteLine("Updating teacher is done.");

foreach (var item in teacherServices.GetTeachers())
{
    Console.WriteLine($"{item.Id}\n{item.Firstname}\n{item.Lastname}\n{item.Position}\n{item.ExperienceAmount}");
}

Console.WriteLine("Showing teacher after updating");

teacherServices.DeleteTeacher(2);

Console.WriteLine("Deleting teacher is done");

foreach (var item in teacherServices.GetTeachers())
{
    Console.WriteLine($"{item.Id}\n{item.Firstname}\n{item.Lastname}\n{item.Position}\n{item.ExperienceAmount}");
}

Console.WriteLine("Showing teacher after deleting");





courseServices.AddCourse(course1);
courseServices.AddCourse(course2);

Console.WriteLine("Adding course is done.");

foreach (var item in courseServices.GetCourses())
{
    Console.WriteLine($"{item.Id}\n{item.Title}\n{item.Description}\n{item.Fee}\n{item.HasDiscount}");
}

Console.WriteLine("Showing information about course is done.");

Course course3 = new Course()
{
    Id = 2,
    Title = "Java",
    Description = "Learning Java is fun.",
    Fee = 300.40m,
    HasDiscount = false
};

courseServices.UpdateCourse(course3);

Console.WriteLine("Updating course is done.");

foreach (var item in courseServices.GetCourses())
{
    Console.WriteLine($"{item.Id}\n{item.Title}\n{item.Description}\n{item.Fee}\n{item.HasDiscount}");
}

Console.WriteLine("Showing course after updating");

courseServices.DeleteCourse(2);

Console.WriteLine("Deleting course is done");

foreach (var item in courseServices.GetCourses())
{
    Console.WriteLine($"{item.Id}\n{item.Title}\n{item.Description}\n{item.Fee}\n{item.HasDiscount}");
}

Console.WriteLine("Showing course after deleting");





postServices.AddPost(post1);
postServices.AddPost(post2);

Console.WriteLine("Adding post is done.");

foreach (var item in postServices.GetPost())
{
    Console.WriteLine($"{item.Id}\n{item.Title}\n{item.Description}\n{item.VoitAmount}\n{item.CreatedAt}");
}

Console.WriteLine("Showing information about post is done.");

Post post3 = new Post()
{
    Id = 2,
    Title = "Java",
    Description = "Learning Java is fun.",
    VoitAmount = 2020,
    CreatedAt = new DateTime(2021, 11, 5)
};

postServices.UpdatePost(post3);

Console.WriteLine("Updating post is done.");

foreach (var item in postServices.GetPost())
{
    Console.WriteLine($"{item.Id}\n{item.Title}\n{item.Description}\n{item.VoitAmount}\n{item.CreatedAt}");
}

Console.WriteLine("Showing post after updating");

postServices.DeletePost(2);

Console.WriteLine("Deleting post is done");

foreach (var item in postServices.GetPost())
{
    Console.WriteLine($"{item.Id}\n{item.Title}\n{item.Description}\n{item.VoitAmount}\n{item.CreatedAt}");
}

Console.WriteLine("Showing post after deleting");