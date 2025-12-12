using Core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Data.DAL
{
    public class AppDbContext: DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=DESKTOP-6KN5926\SQLEXPRESS;Database=VisionAcademyDb;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False");
            base.OnConfiguring(optionsBuilder);
        }

        public DbSet<AcademyInfo> AcademyInfos { get; set; }
        public DbSet<BlogPost> BlogPosts { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<RegistrationRequest> RegistrationRequests { get; set; }
    }
}
