using Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Services.Abstracts
{
    public interface IAcademyInfoService
    {
        void AddAcademyInfo(AcademyInfo academyInfo);
        void DeleteAcademyInfo(int id);
        void UpdateAcademyInfo(int id, AcademyInfo academyInfo);
        AcademyInfo GetAcademyInfo(Func<AcademyInfo, bool>?);
        List<AcademyInfo> GetAllAcademyInfos(Func<AcademyInfo, bool>? func);
    }
}
