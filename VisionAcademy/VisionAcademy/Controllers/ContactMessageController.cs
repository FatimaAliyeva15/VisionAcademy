using Business.Services.Abstracts;
using Business.Services.Concrates;
using Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace VisionAcademy.Controllers
{
    public class ContactMessageController
    {
        IContactMessageService _service = new ContactMessageService();

        public void AddContactMessage()
        {
            Console.Write("Enter fullname: ");
            string fullname = Console.ReadLine();
            Console.Write("Enter email: ");
            string email = Console.ReadLine();
            Console.Write("Enter message: ");
            string message = Console.ReadLine();
            Console.Write("Enter sendAt: ");
            DateTime sendAt = DateTime.Now;


            ContactMessage contactMessage = new ContactMessage
            {
                FullName = fullname,
                Email = email,
                Message = message,
                SentAt = sendAt
            };

            _service.AddContactMessage(contactMessage);
        }

        public void DeleteContactMessage()
        {
            string idStr = "";
            int id;

            do
            {
                Console.Write("Enter id: ");
                idStr = Console.ReadLine();
            } while (!int.TryParse(idStr, out id));

            _service.DeleteContactMessage(id);
        }

        public void UpdateContactMessage()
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
            Console.Write("Enter message: ");
            string message = Console.ReadLine();
            Console.Write("Enter sendAt: ");
            DateTime sendAt = DateTime.Now;


            ContactMessage contactMessage = new ContactMessage
            {
                FullName = fullname,
                Email = email,
                Message = message,
                SentAt = sendAt
            };

            _service.UpdateContactMessage(id, contactMessage);
        }

        public void GetContactMessage()
        {
            string idStr = "";
            int id;

            do
            {
                Console.Write("Enter id: ");
                idStr = Console.ReadLine();
            } while (!int.TryParse(idStr, out id));

            var contactMessage = _service.GetContactMessage(x => x.Id == id);
            Console.WriteLine($"{contactMessage.Id}-{contactMessage.FullName}-{contactMessage.Email}-{contactMessage.Message}-{contactMessage.SentAt}");
        }

        public void GetAllContactMessages()
        {
            foreach (var contactMessage in _service.GetAllContactMessages(null))
            {
                Console.WriteLine($"{contactMessage.Id}-{contactMessage.FullName}-{contactMessage.Email}-{contactMessage.Message}-{contactMessage.SentAt}");
            }
        }
    }
}
