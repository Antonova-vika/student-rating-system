using Microsoft.EntityFrameworkCore;
using StudentSystem.Models;

namespace StudentSystem.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Faculty> faculty { get; set; }
    public DbSet<Course> courses { get; set; }
    public DbSet<Group> groups { get; set; }
    public DbSet<Student> students { get; set; }
    public DbSet<Teacher> teachers { get; set; }
    public DbSet<Subject> subjects { get; set; }
    public DbSet<TeacherSubject> teachers_subjects { get; set; }
    public DbSet<Grade> grades { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        foreach (var entityType in modelBuilder.Model.GetEntityTypes()
        .Where(e => e.ClrType.IsSubclassOf(typeof(BaseModel))))
        {
            modelBuilder.Entity(entityType.ClrType, e =>
            {
                e.Property("CreatedBy").HasMaxLength(100);
                e.Property("UpdatedBy").HasMaxLength(100);
            });
        }


        // Faculty
        modelBuilder.Entity<Faculty>(e =>
        {
            e.ToTable("faculty");
            e.HasKey(f => f.ID_faculty);
            e.Property(f => f.Name).HasColumnName("название_факультета").HasMaxLength(100);
            e.Property(f => f.CreatedBy).HasColumnName("CreatedBy");
            e.Property(f => f.CreatedAt).HasColumnName("CreatedAt");
            e.Property(f => f.UpdatedBy).HasColumnName("UpdatedBy");
            e.Property(f => f.UpdatedAt).HasColumnName("UpdatedAt");
            e.Property(f => f.DeletedAt).HasColumnName("DeletedAt");
        });

        // Course
        modelBuilder.Entity<Course>(e =>
        {
            e.ToTable("courses");
            e.HasKey(c => c.ID_course);
            e.HasKey(c => c.ID_faculty);
            e.Property(c => c.Number).HasColumnName("номер_курса").HasMaxLength(50);
            e.Property(c => c.CreatedBy).HasColumnName("CreatedBy");
            e.Property(c => c.CreatedAt).HasColumnName("CreatedAt");
            e.Property(c => c.UpdatedBy).HasColumnName("UpdatedBy");
            e.Property(c => c.UpdatedAt).HasColumnName("UpdatedAt");
            e.Property(c => c.DeletedAt).HasColumnName("DeletedAt");
        });

        // Group
        modelBuilder.Entity<Group>(e =>
        {
            e.ToTable("groups");
            e.HasKey(g => g.ID_group);
            e.Property(g => g.Name).HasColumnName("Название_группы").HasMaxLength(50);
            e.Property(g => g.ID_faculty).HasColumnName("ID_faculty");
            e.Property(g => g.ID_course).HasColumnName("ID_course");
            e.Property(g => g.CreatedBy).HasColumnName("CreatedBy");
            e.Property(g => g.CreatedAt).HasColumnName("CreatedAt");
            e.Property(g => g.UpdatedBy).HasColumnName("UpdatedBy");
            e.Property(g => g.UpdatedAt).HasColumnName("UpdatedAt");
            e.Property(g => g.DeletedAt).HasColumnName("DeletedAt");

            e.HasOne(g => g.Faculty)
             .WithMany(f => f.Groups)
             .HasForeignKey(g => g.ID_faculty);

            e.HasOne(g => g.Course)
             .WithMany(c => c.Groups)
             .HasForeignKey(g => g.ID_course);
        });

        // Student
        modelBuilder.Entity<Student>(e =>
        {
            e.ToTable("students");
            e.HasKey(s => s.ID_student);
            e.Property(s => s.LastName).HasColumnName("Фамилия").HasMaxLength(50);
            e.Property(s => s.FirstName).HasColumnName("Имя").HasMaxLength(50);
            e.Property(s => s.MiddleName).HasColumnName("Отчество").HasMaxLength(50);
            e.Property(s => s.Email).HasColumnName("email").HasMaxLength(100);
            e.Property(s => s.ID_group).HasColumnName("ID_group");
            e.Property(s => s.CreatedBy).HasColumnName("CreatedBy");
            e.Property(s => s.CreatedAt).HasColumnName("CreatedAt");
            e.Property(s => s.UpdatedBy).HasColumnName("UpdatedBy");
            e.Property(s => s.UpdatedAt).HasColumnName("UpdatedAt");
            e.Property(s => s.DeletedAt).HasColumnName("DeletedAt");

            e.HasOne(s => s.Group)
             .WithMany(g => g.Students)
             .HasForeignKey(s => s.ID_group);
        });

        // Teacher
        modelBuilder.Entity<Teacher>(e =>
        {
            e.ToTable("teachers");
            e.HasKey(t => t.ID_teacher);
            e.Property(t => t.LastName).HasColumnName("Фамилия").HasMaxLength(50);
            e.Property(t => t.FirstName).HasColumnName("Имя").HasMaxLength(50);
            e.Property(t => t.MiddleName).HasColumnName("Отчество").HasMaxLength(50);
            e.Property(t => t.CreatedBy).HasColumnName("CreatedBy");
            e.Property(t => t.CreatedAt).HasColumnName("CreatedAt");
            e.Property(t => t.UpdatedBy).HasColumnName("UpdatedBy");
            e.Property(t => t.UpdatedAt).HasColumnName("UpdatedAt");
            e.Property(t => t.DeletedAt).HasColumnName("DeletedAt");
        });

        // Subject
        modelBuilder.Entity<Subject>(e =>
        {
            e.ToTable("subjects");
            e.HasKey(s => s.ID_subject);
            
            e.Property(s => s.Name).HasColumnName("название_предмета").HasMaxLength(100);
            e.Property(s => s.ID_faculty).HasColumnName("ID_faculty");
            e.Property(s => s.ID_course).HasColumnName("ID_course");
            e.Property(s => s.CreatedBy).HasColumnName("CreatedBy");
            e.Property(s => s.CreatedAt).HasColumnName("CreatedAt");
            e.Property(s => s.UpdatedBy).HasColumnName("UpdatedBy");
            e.Property(s => s.UpdatedAt).HasColumnName("UpdatedAt");
            e.Property(s => s.DeletedAt).HasColumnName("DeletedAt");

            e.HasOne(s => s.Faculty)
             .WithMany(f => f.Subjects)
             .HasForeignKey(s => s.ID_faculty);

            e.HasOne(s => s.Course)
             .WithMany(c => c.Subjects)
             .HasForeignKey(s => s.ID_course);
        });

        // TeacherSubject
        modelBuilder.Entity<TeacherSubject>(e =>
        {
            e.ToTable("teachers_subjects");
            e.HasKey(ts => ts.ID_total);
            e.Property(ts => ts.ID_teacher).HasColumnName("ID_teacher");
            e.Property(ts => ts.ID_subject).HasColumnName("ID_subject");
            e.Property(ts => ts.CreatedBy).HasColumnName("CreatedBy");
            e.Property(ts => ts.CreatedAt).HasColumnName("CreatedAt");
            e.Property(ts => ts.UpdatedBy).HasColumnName("UpdatedBy");
            e.Property(ts => ts.UpdatedAt).HasColumnName("UpdatedAt");
            e.Property(ts => ts.DeletedAt).HasColumnName("DeletedAt");

            e.HasOne(ts => ts.Teacher)
             .WithMany(t => t.TeacherSubjects)
             .HasForeignKey(ts => ts.ID_teacher);

            e.HasOne(ts => ts.Subject)
             .WithMany(s => s.TeacherSubjects)
             .HasForeignKey(ts => ts.ID_subject);
        });

        // Grade
        modelBuilder.Entity<Grade>(e =>
        {
            e.ToTable("grades");
            e.HasKey(g => g.ID_grade);
            e.Property(g => g.ID_grade)
       .HasColumnName("ID_grade")
       .ValueGeneratedOnAdd(); 
            e.Property(g => g.ID_student).HasColumnName("ID_student");
            e.Property(g => g.ID_subject).HasColumnName("ID_subject");
            e.Property(e => e.ID_teacher).HasColumnName("ID_teacher");
            e.Property(g => g.Score).HasColumnName("оценка").HasColumnType("decimal(4,2)");
            e.Property(g => g.DateAssigned).HasColumnName("дата получения");
            e.Property(g => g.CreatedBy).HasColumnName("CreatedBy");
            e.Property(g => g.CreatedAt).HasColumnName("CreatedAt");
            e.Property(g => g.UpdatedBy).HasColumnName("UpdatedBy");
            e.Property(g => g.UpdatedAt).HasColumnName("UpdatedAt");
            e.Property(g => g.DeletedAt).HasColumnName("DeletedAt");

            e.HasOne(g => g.Student)
             .WithMany(s => s.Grades)
             .HasForeignKey(g => g.ID_student);

            e.HasOne(g => g.Subject)
             .WithMany(s => s.Grades)
             .HasForeignKey(g => g.ID_subject);

            e.HasOne(g => g.Teacher)
             .WithMany()
             .HasForeignKey(g => g.ID_teacher);
    
        });

        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("Users");
            e.HasKey(u => u.Id);
            e.Property(u => u.Username).HasMaxLength(50);
            
            e.Property(u => u.Role).HasMaxLength(20);
            e.Property(u => u.PasswordHash).HasMaxLength(500);
            e.Property(u => u.PasswordSalt).HasMaxLength(500);
            e.Property(u => u.CreatedBy).HasColumnName("CreatedBy");
            e.Property(u => u.CreatedAt).HasColumnName("CreatedAt");
            e.Property(u => u.UpdatedBy).HasColumnName("UpdatedBy");
            e.Property(u => u.UpdatedAt).HasColumnName("UpdatedAt");
            e.Property(u => u.DeletedAt).HasColumnName("DeletedAt");

            e.HasIndex(u => u.Username).IsUnique();
            
        });
    }
}