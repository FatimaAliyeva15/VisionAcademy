using Business.Services.Abstracts;
using Business.Services.Concrates;
using Core.Models;
using Microsoft.EntityFrameworkCore.Internal;
using System;
using System.Collections.Generic;
using System.Text;

namespace VisionAcademy.Controllers
{
    public class RegistrationRequestControoler
    {
        IRegistrationRequestService _service = new RegistrationRequestService();

        public void AddRegistrationRequest()
        {
            Console.Write("Enter fullname: ");
            string fullname = Console.ReadLine();
            Console.Write("Enter email: ");
            string email = Console.ReadLine();
            Console.Write("Enter phone: ");
            string phone = Console.ReadLine();
            Console.Write("Enter courseId: ");
            int courseId = int.Parse(Console.ReadLine());

            RegistrationRequest registrationRequest = new RegistrationRequest
            {
                FullName = fullname,
                Email = email,
                Phone = phone,
                CourseId = courseId
            };

            _service.AddRegistrationRequest(registrationRequest);
        }

        public void DeleteRegistrationRequest()
        {
            string idStr = "";
            int id;

            do
            {
                Console.Write("Enter id: ");
                idStr = Console.ReadLine();
            } while (!int.TryParse(idStr, out id));

            _service.DeleteRegistrationRequest(id);
        }

        public void UpdateRegistrationRequest()
        {
            string idStr = "";
            int id;

            do
            {
                Console.Write("Enter id: ");
                idStr = Console.ReadLine();
            } while (!int.TryParse(idStr, out id));

            Console.Write("Enter fullname: ");
            string fullname = Console.ReadLine();
            Console.Write("Enter email: ");
            string email = Console.ReadLine();
            Console.Write("Enter phone: ");
            string phone = Console.ReadLine();
            Console.Write("Enter courseId: ");
            int courseId = int.Parse(Console.ReadLine());

            RegistrationRequest registrationRequest = new RegistrationRequest
            {
                FullName = fullname,
                Email = email,
                Phone = phone,
                CourseId = courseId
            };

            _service.UpdateRegistrationRequest(id, registrationRequest);
        }

        public void GetRegistrationRequest()
        {
            string idStr = "";
            int id;

            do
            {
                Console.Write("Enter id: ");
                idStr = Console.ReadLine();
            } while (!int.TryParse(idStr, out id));

            var registrationRequest = _service.GetRegistrationRequest(x => x.Id == id);
            Console.WriteLine($"{registrationRequest.Id}-{registrationRequest.FullName}-{registrationRequest.Email}-{registrationRequest.Phone}-{registrationRequest.CourseId}");
        }

        public void GetAllRegistrationRequests()
        {
            foreach (var registrationRequest in _service.GetAllRegistrationRequests(null))
            {
                Console.WriteLine($"{registrationRequest.Id}-{registrationRequest.FullName}-{registrationRequest.Email}-{registrationRequest.Phone}-{registrationRequest.CourseId}");
            }
        }
    }
}
