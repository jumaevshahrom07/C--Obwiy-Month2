using Domain.Model;

namespace Infrastructure.Service;
public class StudentServices
{
    private List<Student> students = new List<Student>();

    public List<Student> GetStudents()
    {
        return students;
    }

    public void CreateStudent(Student student)
    {
        students.Add(student);
    }

    public void UpdateStudent(int id, string name, int age)
    {
        foreach (var item in students)
        {
            if (item.Id == id)
            {
                item.Name = name;
                item.Age = age;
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
