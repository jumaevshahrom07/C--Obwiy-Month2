using Task1;

string teacher = Console.ReadLine();
string student1 = Console.ReadLine();
string student2 = Console.ReadLine();
Person[] people = new Person[3]
{
    new Teacher(teacher),
    new Student (student1),
    new Student (student2),
};

foreach (var person in people)
{
    if (person is Teacher t)
    {
        t.Explain();
    }
    if (person is Student s)
    {
        s.Study();
    }
}
