using Microsoft.EntityFrameworkCore;
using RandevuSistemi.Web.Models;

namespace RandevuSistemi.Web.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Academician> Academicians { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        public DbSet<Admin> Admins { get; set; }
    }
}