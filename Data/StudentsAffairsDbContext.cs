using Tasks5And6.Models;

namespace Tasks5And6.Data;

public class StudentsAffairsDbContext(DbContextOptions<StudentsAffairsDbContext> options) 
    : DbContext(options)
{
    public DbSet<Student> Students { get; set; }
    public DbSet<Teacher> Teachers { get; set; }
    public DbSet<Applicant> Applicants { get; set; }
    public DbSet<Doctor> Doctors { get; set; }
}
