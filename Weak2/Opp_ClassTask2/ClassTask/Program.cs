// using ClassTask;

// Teacher teacher1 = new Teacher();
// Console.WriteLine(teacher1.Teach());
// teacher1.SetExperience(5);
// Console.WriteLine(teacher1.GetExperience());


// Teacher teacher2 = new Teacher("Jumaev Shahrom", "IT");
// Console.WriteLine(teacher2.Teach());
// teacher2.SetExperience(6);
// Console.WriteLine(teacher2.GetExperience());


// Teacher teacher3 = new Teacher("Jumaev Akbar", "IT", 5);
// Console.WriteLine(teacher3.Teach());
// teacher3.SetExperience(10);
// Console.WriteLine(teacher3.GetExperience());

// using ClassTask;

// Student student1 = new Student();
// student1.Study();


// Student student2 = new Student("Jumaev Shahrom", 19);
// student2.Study();
// student2.SetGrade(5);
// Console.WriteLine(student2.GetGrade());


// Student student3 = new Student("Jumaev Akbar", 17, 5);
// student3.Study();
// student3.SetGrade(10);
// Console.WriteLine(student3.GetGrade());


// using ClassTask;

// using ClassTask;

// Doctor doctor = new Doctor("Dr. Shahrom", "Khirurg", 15);

// Console.WriteLine($"Doctor's Name: {doctor.GetFullName()}");
// Console.WriteLine($"Medical Specialty: {doctor.GetSpeciality()}");
// Console.WriteLine($"Years of Experience: {doctor.GetExperience()}");

// Console.WriteLine(doctor.TreatPatient("Emily Parker"));
// Console.WriteLine(doctor.PerformMedicalExamination("Emily Parker"));
// Console.WriteLine(doctor.PrescribeMedication("James Brown", "Antibiotics"));

using ClassTask;

Actor actor = new Actor("Shahrom", 19, "Male");
Console.WriteLine($"Actor's Name : {actor.GetFullName()}");
Console.WriteLine($"Age : {actor.GetAge()}");
Console.WriteLine($"Gender : {actor.GetGender()}");

Console.WriteLine("--------------------------");

Console.WriteLine($"Movies Played by : {actor.GetFullName()}");

Console.WriteLine();

actor.AddMove("Iron Man");
actor.AddMove("Avengers: Endgame");
actor.AddMove("Sherlock Holmes");

List<string> movies = actor.GetMoviesPlayed();

foreach (var movie in movies)
{
    Console.WriteLine(movie);
}