using Microsoft.EntityFrameworkCore;

namespace DemoCURD.Models
{
    public class PatientDbContext : DbContext
    {
        public DbSet<Patient> Patients { get; set; }
        public PatientDbContext(DbContextOptions<PatientDbContext> options) : base(options) { }
    }
}
