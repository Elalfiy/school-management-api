using SchoolManagementApi.Models;
using Microsoft.EntityFrameworkCore;

namespace SchoolManagementApi.Data
{
    public class SchoolDbContext : DbContext
    {
        public SchoolDbContext(DbContextOptions<SchoolDbContext> options) : base(options) { }

        public DbSet<AppUser> Users { get; set; }
        public DbSet<Classroom> Classrooms { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<ClassSubject> ClassSubjects { get; set; }
        public DbSet<Mark> Marks { get; set; }
        public DbSet<Attendance> Attendance { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AppUser>(e =>
            {
                e.Property(x => x.FullName).HasMaxLength(100).IsRequired();
                e.Property(x => x.Email).HasMaxLength(150).IsRequired();
                e.Property(x => x.Role).HasMaxLength(20);
                e.HasIndex(x => x.Email).IsUnique();
                e.HasOne(x => x.Teacher).WithMany().HasForeignKey(x => x.TeacherId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Classroom>(e =>
            {
                e.Property(x => x.Name).HasMaxLength(20).IsRequired();
                e.HasIndex(x => x.Name).IsUnique();
            });

            modelBuilder.Entity<Subject>(e =>
            {
                e.Property(x => x.Name).HasMaxLength(50).IsRequired();
                e.Property(x => x.Code).HasMaxLength(10).IsRequired();
                e.Property(x => x.Description).HasMaxLength(300);
                e.HasIndex(x => x.Code).IsUnique();
            });

            modelBuilder.Entity<Teacher>(e =>
            {
                e.Property(x => x.FullName).HasMaxLength(100).IsRequired();
                e.Property(x => x.Email).HasMaxLength(150).IsRequired();
                e.Property(x => x.Phone).HasMaxLength(15);
                e.HasIndex(x => x.Email).IsUnique();
                e.HasOne(x => x.Subject).WithMany(s => s.Teachers).HasForeignKey(x => x.SubjectId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Student>(e =>
            {
                e.Property(x => x.FullName).HasMaxLength(100).IsRequired();
                e.Property(x => x.Email).HasMaxLength(150).IsRequired();
                e.Property(x => x.Phone).HasMaxLength(15);
                e.Property(x => x.Address).HasMaxLength(200);
                e.HasIndex(x => x.Email).IsUnique();
                e.HasOne(x => x.Classroom).WithMany(c => c.Students).HasForeignKey(x => x.ClassroomId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<ClassSubject>(e =>
            {
                e.HasIndex(x => new { x.ClassroomId, x.SubjectId }).IsUnique();
                e.HasOne(x => x.Classroom).WithMany(c => c.Subjects).HasForeignKey(x => x.ClassroomId).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(x => x.Subject).WithMany().HasForeignKey(x => x.SubjectId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.Teacher).WithMany(t => t.Classes).HasForeignKey(x => x.TeacherId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Mark>(e =>
            {
                e.Property(x => x.Score).HasColumnType("decimal(5,2)");
                e.HasIndex(x => new { x.StudentId, x.SubjectId, x.Term }).IsUnique();
                e.HasOne(x => x.Student).WithMany(s => s.Marks).HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(x => x.Subject).WithMany().HasForeignKey(x => x.SubjectId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Attendance>(e =>
            {
                e.HasIndex(x => new { x.StudentId, x.Date }).IsUnique();
                e.HasOne(x => x.Student).WithMany(s => s.Attendance).HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
