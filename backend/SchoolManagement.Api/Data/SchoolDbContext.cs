using Microsoft.EntityFrameworkCore;
using SchoolManagement.Api.Models;

namespace SchoolManagement.Api.Data;

public class SchoolDbContext(DbContextOptions<SchoolDbContext> options) : DbContext(options)
{
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<ClassRoom> ClassRooms => Set<ClassRoom>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<GradeRecord> GradeRecords => Set<GradeRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Student>()
            .HasIndex(s => s.AdmissionNumber)
            .IsUnique();

        modelBuilder.Entity<Teacher>()
            .HasIndex(t => t.EmployeeCode)
            .IsUnique();

        modelBuilder.Entity<ClassRoom>()
            .HasOne(c => c.Teacher)
            .WithMany(t => t.ClassRooms)
            .HasForeignKey(c => c.TeacherId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Enrollment>()
            .HasOne(e => e.Student)
            .WithMany(s => s.Enrollments)
            .HasForeignKey(e => e.StudentId);

        modelBuilder.Entity<Enrollment>()
            .HasOne(e => e.ClassRoom)
            .WithMany(c => c.Enrollments)
            .HasForeignKey(e => e.ClassRoomId);

        modelBuilder.Entity<Enrollment>()
            .HasIndex(e => new { e.StudentId, e.ClassRoomId })
            .IsUnique();

        modelBuilder.Entity<GradeRecord>()
            .HasOne(g => g.Enrollment)
            .WithMany(e => e.GradeRecords)
            .HasForeignKey(g => g.EnrollmentId);

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Teacher>().HasData(
            new Teacher { Id = 1, EmployeeCode = "T-001", FullName = "Alice Mathew", SubjectSpecialization = "Mathematics" },
            new Teacher { Id = 2, EmployeeCode = "T-002", FullName = "Brian Joseph", SubjectSpecialization = "Science" }
        );

        modelBuilder.Entity<ClassRoom>().HasData(
            new ClassRoom { Id = 1, Name = "Grade 1 - Math A", GradeLevel = 1, Subject = "Mathematics", TeacherId = 1 },
            new ClassRoom { Id = 2, Name = "Grade 10 - Science A", GradeLevel = 10, Subject = "Science", TeacherId = 2 }
        );

        modelBuilder.Entity<Student>().HasData(
            new Student { Id = 1, AdmissionNumber = "ADM-1001", FullName = "John Carter", GradeLevel = 1, DateOfBirth = new DateTime(2018, 2, 10) },
            new Student { Id = 2, AdmissionNumber = "ADM-2001", FullName = "Nina Rosy", GradeLevel = 10, DateOfBirth = new DateTime(2009, 11, 20) }
        );

        modelBuilder.Entity<Enrollment>().HasData(
            new Enrollment { Id = 1, StudentId = 1, ClassRoomId = 1, EnrolledOn = new DateTime(2025, 1, 5) },
            new Enrollment { Id = 2, StudentId = 2, ClassRoomId = 2, EnrolledOn = new DateTime(2025, 1, 5) }
        );

        modelBuilder.Entity<GradeRecord>().HasData(
            new GradeRecord { Id = 1, EnrollmentId = 1, Score = 92, Term = "Term 1", RecordedOn = new DateTime(2025, 4, 15) },
            new GradeRecord { Id = 2, EnrollmentId = 2, Score = 88, Term = "Term 1", RecordedOn = new DateTime(2025, 4, 16) }
        );
    }
}
