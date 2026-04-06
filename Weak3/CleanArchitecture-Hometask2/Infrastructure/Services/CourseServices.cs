using Domain;
using Domain.Models;

namespace Infrastructor.Services;

public class CourseServices
{
    private List<Course> courses = new List<Course>();

    public List<Course> GetCourses()
    {
        return courses;
    }

    public void AddCourse(Course course)
    {
        if (string.IsNullOrWhiteSpace(course.Title))
        {
            Console.WriteLine("Title is required.");
            return;
        }

        if (string.IsNullOrWhiteSpace(course.Description))
        {
            Console.WriteLine("Description is required.");
            return;
        }

        if (decimal.IsNegative(course.Fee))
        {
            Console.WriteLine("Fee must be more then $1500.");
            return;
        }

        course.Id = courses.Count + 1;
        courses.Add(course);

    }

    public void UpdateCourse(Course course)
    {
        foreach (var item in courses)
        {
            if( item.Id == course.Id )
            {

                item.Title = course.Title;
                item.Description = course.Description;
                item.Fee = course.Fee;
                item.HasDiscount = course.HasDiscount;
                return;

            }

        }

    }

    public void DeleteCourse(int id)
    {
        foreach (var item in courses)
        {
            if (item.Id == id)
            {
                courses.Remove(item);
                return;
            }
        }
    }
}

