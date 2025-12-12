using System;
using VisionAcademy.Controllers;

namespace VisionAcademy
{
    class Program
    {
        static void Main(string[] args)
        {
            AcademyInfoController controller = new AcademyInfoController();
            controller.AddAcademyInfo();
            controller.GetAllAcademyInfos();
            controller.GetAcademyInfo();
            controller.DeleteAcademyInfo();


        }
    }
}