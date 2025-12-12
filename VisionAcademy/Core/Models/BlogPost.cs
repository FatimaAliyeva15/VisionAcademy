using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models
{
    public class BlogPost
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string Author { get; set; }
        public DateTime PublishedAd { get; set; }
    }
}
