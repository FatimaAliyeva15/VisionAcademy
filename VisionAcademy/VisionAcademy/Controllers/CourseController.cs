using Business.Services.Abstracts;
using Business.Services.Concrates;
using Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace VisionAcademy.Controllers
{
    public class CourseController
    {
        ICourseService _service = new CourseService();

        public void AddCourse()
        {
            Console.Write("Enter title: ");
            string title = Console.ReadLine();
            Console.Write("Enter description: ");
            string desc = Console.ReadLine();
            Console.Write("Enter level: ");
            string level = Console.ReadLine();
            Console.Write("Enter price: ");
            decimal price = decimal.Parse(Console.ReadLine());

            Course course = new Course
            {
                Title = title,
                Description = desc,
                Level = level,
                Price = price
            };

            _service.AddCourse(course);
        }

        public void DeleteCourse()
        {
            string idStr = "";
            int id;

            do
            {
                Console.Write("Enter id: ");
                idStr = Console.ReadLine();
            } while (!int.TryParse(idStr, out id));

            _service.DeleteCourse(id);
        }

        public void UpdateCourse()
        {
            string idStr = "";
            int id;

            do
            {
                Console.Write("Enter id: ");
                idStr = Console.ReadLine();
            } while (!int.TryParse(idStr, out id));

            Console.Write("Enter title: ");
            string title = Console.ReadLine();
            Console.Write("Enter description: ");
            string desc = Console.ReadLine();
            Console.Write("Enter level: ");
            string level = Console.ReadLine();
            Console.Write("Enter price: ");
            decimal price = decimal.Parse(Console.ReadLine());

            Course course = new Course
            {
                Title = title,
                Description = desc,
                Level = level,
                Price = price
            };

            _service.UpdateCourse(id, course);
        }

        public void GetCourse()
        {
            string idStr = "";
            int id;

            do
            {
                Console.Write("Enter id: ");
                idStr = Console.ReadLine();
            } while (!int.TryParse(idStr, out id));

            var course = _service.GetCourse(x => x.Id == id);
            Console.WriteLine($"{course.Id}-{course.Title}-{course.Description}-{course.Level}-{course.Price}");
        }

        public void GetAllCourses()
        {
            foreach (var course in _service.GetAllCourses(null))
            {
                Console.WriteLine($"{course.Id}-{course.Title}-{course.Description}-{course.Level}-{course.Price}");
            }
        }
    }
}
