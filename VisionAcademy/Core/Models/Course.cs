using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Level { get; set; }
        public decimal Price { get; set; }

        public List<RegistrationRequest> RegistrationRequests { get; set; }
    }
}
