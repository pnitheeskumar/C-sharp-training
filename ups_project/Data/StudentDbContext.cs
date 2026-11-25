using Microsoft.EntityFrameworkCore;
using StudentManagementAPI.Models.Entity;

namespace StudentManagementAPI.Data
{
    public class StudentDbContext : DbContext
    {
        public StudentDbContext(DbContextOptions<StudentDbContext> options) : base(options)
        {
        }

        public DbSet<Student> Students => Set<Student>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Student>(entity =>
            {
                entity.ToTable("Students");
                entity.HasKey(s => s.StudentId);

                entity.Property(s => s.StudentId)
                    .HasColumnType("uniqueidentifier")
                    .ValueGeneratedOnAdd();

                entity.Property(s => s.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(s => s.Email)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(s => s.Phone)
                    .IsRequired()
                    .HasMaxLength(15);

                entity.Property(s => s.Age)
                    .IsRequired();

                entity.Property(s => s.Course)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(s => s.Address)
                    .IsRequired(false)
                    .HasMaxLength(250);
            });
        }
    }
}

