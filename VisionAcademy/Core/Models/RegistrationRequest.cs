using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models
{
    public class RegistrationRequest
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public int? CourseId { get; set; }
        public Course Course { get; set; }
    }
}
