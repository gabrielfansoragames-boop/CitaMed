using Microsoft.EntityFrameworkCore;
using Programa_Visual.Objects;

namespace Programa_Visual.Data
{
    public class ClinicaContext : DbContext
    {
        public DbSet<Doctor> Doctors => Set<Doctor>();
        public DbSet<Patient> Patients => Set<Patient>();
        public DbSet<Appoint> Appoints => Set<Appoint>();

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer(@"Server=localhost\SQLEXPRESS01;Database=ClinicaDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}