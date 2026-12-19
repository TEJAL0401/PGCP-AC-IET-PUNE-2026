using Microsoft.EntityFrameworkCore;


namespace DemoCrud11.Models
{
    public class PatientDbContext : DbContext
    {
        public DbSet<Patient> Patients {  get; set; }
        public PatientDbContext(DbContextOptions<PatientDbContext> options) : base(options) { }

    }
}
