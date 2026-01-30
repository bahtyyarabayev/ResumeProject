using Microsoft.EntityFrameworkCore;
using ResumeDemo.Entities;

namespace ResumeDemo.Context
{
    public class ResumeContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-TKHFJ4C\\MSSQLSERVER01; initial catalog=ProjectResumeDb;integrated security=true;" +
                "trust server certificate=true");
        }

        public DbSet<About> Abouts { get; set; }

        public DbSet<Category> Categories { get; set; }

        public DbSet<Experience> Experiences { get; set; }

        public DbSet<Message> Messages { get; set; }

        public DbSet<Portfolio> Portfolios { get; set; }

        public DbSet<Service> Services { get; set; }

        public DbSet<Testimonial> Testimonials { get; set; }
    }
}

//Scope {}
