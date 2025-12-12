using Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Services.Abstracts
{
    public interface ICourseService
    {
        void AddCourse(Course course);
        void DeleteCourse(int id);
        void UpdateCourse(int id, Course course);
        Course GetCourse(Func<Course, bool>? func);
        List<Course> GetAllCourses(Func<Course, bool>? func);
    }
}
