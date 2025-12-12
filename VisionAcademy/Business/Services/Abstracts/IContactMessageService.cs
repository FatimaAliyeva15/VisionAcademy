using Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Services.Abstracts
{
    public interface IContactMessageService
    {
        void AddContactMessage(ContactMessage contactMessage);
        void DeleteContactMessage(int id);
        void UpdateContactMessage(int id, ContactMessage contactMessage);
        ContactMessage GetContactMessage(Func<ContactMessage, bool>? func);
        List<ContactMessage> GetAllContactMessages(Func<ContactMessage, bool>? func);
    }
}
