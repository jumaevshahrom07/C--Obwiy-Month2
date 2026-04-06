using Domain;
using Domain.Models;

namespace Infrastructor.Services;

public class StudentServices
{
    private List<Student> students = new List<Student>();

    public List<Student> GetStudents()
    {
        return students;
    }

    public void AddStudents(Student student)
    {
        if (string.IsNullOrWhiteSpace(student.Firstname))
        {
            Console.WriteLine("FirstName is required.");
            return;
        }

        if (string.IsNullOrWhiteSpace(student.Lastname))
        {
            Console.WriteLine("LastName is required.");
            return;
        }

        if (DateTime.Now.Year - student.BirthDate.Year < 18)
        {
            Console.WriteLine("Age must be greater than 18.");
            return;
        }

        student.Id = students.Count + 1;
        students.Add(student);

        if (string.IsNullOrWhiteSpace(student.Address))
        {
            Console.WriteLine("Addres is required.");
            return;
        }
    }

    public void UpdateStudent(Student student)
    {
        foreach (var item in students)
        {
            if( item.Id == student.Id )
            {

                item.Firstname = student.Firstname;
                item.Lastname = student.Lastname;
                item.BirthDate = student.BirthDate;
                item.Address = student.Address;
                return;

            }

        }

    }

    public void DeleteStudent(int id)
    {
        foreach (var item in students)
        {
            if (item.Id == id)
            {
                students.Remove(item);
                return;
            }
        }
    }
}

