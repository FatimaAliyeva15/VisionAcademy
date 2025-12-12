using Business.Services.Abstracts;
using Business.Services.Concrates;
using Core.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace VisionAcademy.Controllers
{
    public class AcademyInfoController
    {
        IAcademyInfoService _service = new AcademyInfoService();    

        public void AddAcademyInfo()
        {
            Console.Write("Enter title: ");
            string title = Console.ReadLine();
            Console.Write("Enter description: ");
            string desc = Console.ReadLine();
            Console.Write("Enter mission: ");
            string mission = Console.ReadLine();

            AcademyInfo academyInfo = new AcademyInfo
            {
                Title = title,
                Description = desc,
                Mission = mission
            };

            _service.AddAcademyInfo(academyInfo);
        }

        public void DeleteAcademyInfo()
        {
            string idStr = "";
            int id;

            do
            {
                Console.Write("Enter id: ");
                idStr = Console.ReadLine();
            } while (!int.TryParse(idStr, out id));

            _service.DeleteAcademyInfo(id);
        }

        public void UpdateAcademyInfo()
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
            Console.Write("Enter mission: ");
            string mission = Console.ReadLine();

            AcademyInfo academyInfo = new AcademyInfo
            {
                Title = title,
                Description = desc,
                Mission = mission
            };

            _service.UpdateAcademyInfo(id, academyInfo);
        }

        public void GetAcademyInfo()
        {
            string idStr = "";
            int id;

            do
            {
                Console.Write("Enter id: ");
                idStr = Console.ReadLine();
            } while (!int.TryParse(idStr, out id));

            var academyInfo = _service.GetAcademyInfo(x => x.Id == id);
            Console.WriteLine($"{academyInfo.Id}-{academyInfo.Title}-{academyInfo.Description}-{academyInfo.Mission}");
        }

        public void GetAllAcademyInfos()
        {
            foreach (var academyInfo in _service.GetAllAcademyInfos(null))
            {
                Console.WriteLine($"{academyInfo.Id}-{academyInfo.Title}-{academyInfo.Description}-{academyInfo.Mission}");
            }
        }

    }
}
