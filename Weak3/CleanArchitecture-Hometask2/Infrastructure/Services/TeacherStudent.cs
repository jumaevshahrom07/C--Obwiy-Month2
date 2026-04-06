using Domain;
using Domain.Models;

namespace Infrastructor.Services;

public class TeacherServices
{
    private List<Teachers> teachers = new List<Teachers>();

    public List<Teachers> GetTeachers()
    {
        return teachers;
    }

    public void AddTeacher(Teachers teacher)
    {
        if (string.IsNullOrWhiteSpace(teacher.Firstname))
        {
            Console.WriteLine("FirstName is required.");
            return;
        }

        if (string.IsNullOrWhiteSpace(teacher.Lastname))
        {
            Console.WriteLine("LastName is required.");
            return;
        }

        if (int.IsNegative(teacher.ExperienceAmount))
        {
            Console.WriteLine("ExperienceAmount must be more then 5 years.");
            return;
        }

        teacher.Id = teachers.Count + 1;
        teachers.Add(teacher);

        if (string.IsNullOrWhiteSpace(teacher.Position))
        {
            Console.WriteLine("Addres is required.");
            return;
        }
    }

    public void UpdateTeacher(Teachers teacher)
    {
        foreach (var item in teachers)
        {
            if( item.Id == teacher.Id )
            {

                item.Firstname = teacher.Firstname;
                item.Lastname = teacher.Lastname;
                item.ExperienceAmount = teacher.ExperienceAmount;
                item.Position = teacher.Position;
                return;

            }

        }

    }

    public void DeleteTeacher(int id)
    {
        foreach (var item in teachers)
        {
            if (item.Id == id)
            {
                teachers.Remove(item);
                return;
            }
        }
    }
}
