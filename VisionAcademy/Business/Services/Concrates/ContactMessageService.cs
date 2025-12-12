using Business.Services.Abstracts;
using Core.Models;
using Core.RepositoryAbstract;
using Data.RepositoryConcretes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Services.Concrates
{
    public class ContactMessageService : IContactMessageService
    {
        IContactMessageRepository _repository = new ContactMessageRepository();

        public void AddContactMessage(ContactMessage contactMessage)
        {
            if (!_repository.GetAll(null).Any(x => x.FullName == contactMessage.FullName))
            {
                _repository.Add(contactMessage);
                _repository.Commit();
            }
        }

        public void DeleteContactMessage(int id)
        {
            var contactMessage = _repository.Get(x => x.Id == id);
            if (contactMessage == null) throw new NullReferenceException();

            _repository.Delete(contactMessage);
            _repository.Commit();
        }

        public List<ContactMessage> GetAllContactMessages(Func<ContactMessage, bool>? func)
        {
            return _repository.GetAll(func);
        }

        public ContactMessage GetContactMessage(Func<ContactMessage, bool>? func)
        {
            return _repository.Get(func);
        }

        public void UpdateContactMessage(int id, ContactMessage contactMessage)
        {
            var oldContactMessage = _repository.Get(x => x.Id == id);

            if (oldContactMessage == null) throw new NullReferenceException();

            if (!_repository.GetAll(null).Any(x => x.FullName == contactMessage.FullName))
            {
                oldContactMessage.FullName = contactMessage.FullName;
                oldContactMessage.Email = contactMessage.Email;
                oldContactMessage.Message = contactMessage.Message;
                oldContactMessage.SentAt = contactMessage.SentAt;
                _repository.Commit();
            }
        }
    }
}
