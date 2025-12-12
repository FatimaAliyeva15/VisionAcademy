using Business.Services.Abstracts;
using Core.Models;
using Core.RepositoryAbstract;
using Data.RepositoryConcretes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Services.Concrates
{
    public class CourseService : ICourseService
    {
        ICourseRepository _repository = new CourseRepository();

        public void AddCourse(Course course)
        {
            if (!_repository.GetAll(null).Any(x => x.Title == course.Title))
            {
                _repository.Add(course);
                _repository.Commit();
            }
        }

        public void DeleteCourse(int id)
        {
            var course = _repository.Get(x => x.Id == id);
            if (course == null) throw new NullReferenceException();

            _repository.Delete(course);
            _repository.Commit();
        }

        public List<Course> GetAllCourses(Func<Course, bool>? func)
        {
            return _repository.GetAll(func);
        }

        public Course GetCourse(Func<Course, bool>? func)
        {
            return _repository.Get(func);
        }

        public void UpdateCourse(int id, Course course)
        {
            var oldCourse = _repository.Get(x => x.Id == id);

            if (oldCourse == null) throw new NullReferenceException();

            if (!_repository.GetAll(null).Any(x => x.Title == course.Title))
            {
                oldCourse.Title = course.Title;
                oldCourse.Description = oldCourse.Description;
                oldCourse.Price = course.Price;
                oldCourse.Level = course.Level;
                _repository.Commit();
            }
        }
    }
}
