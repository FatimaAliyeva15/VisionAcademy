using Business.Services.Abstracts;
using Core.Models;
using Core.RepositoryAbstract;
using Data.RepositoryConcretes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Services.Concrates
{
    public class RegistrationRequestService : IRegistrationRequestService
    {
        IRegistrationRequestRepository _repository = new RegistratitonRequestRepository();

        public void AddRegistrationRequest(RegistrationRequest registrationRequest)
        {
            if (!_repository.GetAll(null).Any(x => x.FullName == registrationRequest.FullName))
            {
                _repository.Add(registrationRequest);
                _repository.Commit();
            }
        }

        public void DeleteRegistrationRequest(int id)
        {
            var registrationRequest = _repository.Get(x => x.Id == id);
            if (registrationRequest == null) throw new NullReferenceException();

            _repository.Delete(registrationRequest);
            _repository.Commit();
        }

        public List<RegistrationRequest> GetAllRegistrationRequests(Func<RegistrationRequest, bool>? func)
        {
            return _repository.GetAll(func);
        }

        public RegistrationRequest GetRegistrationRequest(Func<RegistrationRequest, bool>? func)
        {
            return _repository.Get(func);
        }

        public void UpdateRegistrationRequest(int id, RegistrationRequest registrationRequest)
        {
            var oldRegistrationRequest = _repository.Get(x => x.Id == id);

            if (oldRegistrationRequest == null) throw new NullReferenceException();

            if (!_repository.GetAll(null).Any(x => x.FullName == oldRegistrationRequest.FullName))
            {
                oldRegistrationRequest.FullName = registrationRequest.FullName;
                oldRegistrationRequest.CourseId = registrationRequest.CourseId;
                oldRegistrationRequest.Email = registrationRequest.Email;
                oldRegistrationRequest.Phone = registrationRequest.Phone;
                _repository.Commit();
            }
        }
    }
}
