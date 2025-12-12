using Business.Services.Abstracts;
using Core.Models;
using Core.RepositoryAbstract;
using Data.RepositoryConcretes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Services.Concrates
{
    public class AcademyInfoService : IAcademyInfoService
    {
        IAcademyInfoRepository _repository = new AcademyInfoRepository();


        public void AddAcademyInfo(AcademyInfo academyInfo)
        {
            if (!_repository.GetAll(null).Any(x => x.Title == academyInfo.Title))
            {
                _repository.Add(academyInfo);
                _repository.Commit();
            }
        }

        public void DeleteAcademyInfo(int id)
        {
            var academyInfo = _repository.Get(x => x.Id == id);
            if (academyInfo == null) throw new NullReferenceException();

            _repository.Delete(academyInfo);
            _repository.Commit();
        }

        public AcademyInfo GetAcademyInfo(Func<AcademyInfo, bool>? func)
        {
            return _repository.Get(func);
        }

        public List<AcademyInfo> GetAllAcademyInfos(Func<AcademyInfo, bool>? func)
        {
            return _repository.GetAll(func);
        }

        public void UpdateAcademyInfo(int id, AcademyInfo academyInfo)
        {
            var oldAcademyInfo = _repository.Get(x => x.Id == id);

            if (oldAcademyInfo == null) throw new NullReferenceException();

            if (!_repository.GetAll(null).Any(x => x.Title == academyInfo.Title))
            {
                oldAcademyInfo.Title = academyInfo.Title;
                oldAcademyInfo.Description = academyInfo.Description;
                oldAcademyInfo.Mission = academyInfo.Mission;
                _repository.Commit();
            }
        }
    }
}
