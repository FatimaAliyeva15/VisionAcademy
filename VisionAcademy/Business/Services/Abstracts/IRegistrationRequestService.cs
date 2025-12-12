using Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Services.Abstracts
{
    public interface IRegistrationRequestService
    {
        void AddRegistrationRequest(RegistrationRequest registrationRequest);
        void DeleteRegistrationRequest(int id);
        void UpdateRegistrationRequest(int id, RegistrationRequest registrationRequest);
        RegistrationRequest GetRegistrationRequest(Func<RegistrationRequest, bool>? func);
        List<RegistrationRequest> GetAllRegistrationRequests(Func<RegistrationRequest, bool>? func);
    }
}
