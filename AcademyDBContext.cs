using ADO_NET_Lesson_04.Entities;
using Microsoft.EntityFrameworkCore;

public class AcademyDBContext : DbContext
{
    public AcademyDBContext()
    {
        Database.EnsureDeleted();
        Database.EnsureCreated();
    }

    public DbSet<Group> Group { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Faculty> Faculties { get; set; }
    public DbSet<Teacher> Teachers { get; set; }
    public DbSet<Student> Students { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=Academy;Integrated Security=True;Trust Server Certificate=True;");
    }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //-----------------------   Group    -------------------------------//
        modelBuilder.Entity<Group>(entity =>
        {
            entity.HasKey(g => g.Id);

            entity.Property(g => g.Id)
                  .ValueGeneratedOnAdd();

            entity.Property(g => g.Name)
                  .IsRequired()
                  .HasMaxLength(10);

            entity.HasIndex(g => g.Name)
                  .IsUnique();

            entity.Property(g => g.Rating)
                  .IsRequired();


            entity.Property(g => g.CurseYear)
                  .IsRequired();

        });
        modelBuilder.Entity<Group>().ToTable(x => x.HasCheckConstraint("CK_Groups_CurseYear", "[CurseYear] >= 1 AND [CurseYear] <= 5"));
        modelBuilder.Entity<Group>().ToTable(x => x.HasCheckConstraint("CK_Groups_Rating", "[Rating] >= 0 AND [Rating] <= 5"));


        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(d => d.Id);

            entity.Property(d => d.Id)
                  .ValueGeneratedOnAdd();

            entity.Property(d => d.Financing)
                  .IsRequired()
                  .HasColumnType("money")
                  .HasDefaultValue(0);

            entity.Property(d => d.Name)
                  .IsRequired()
                  .HasMaxLength(100);

            entity.HasIndex(d => d.Name)
                  .IsUnique();

        });
        modelBuilder.Entity<Department>().ToTable(x => x.HasCheckConstraint("CK_Department_Financing", "[Financing] >= 0"));

        modelBuilder.Entity<Faculty>(entity =>
        {
            // Primary Key
            entity.HasKey(f => f.FacultyId);

            // Identity (Auto Increment)
            entity.Property(f => f.FacultyId)
                  .ValueGeneratedOnAdd();

            // Name - nvarchar(100), required, unique
            entity.Property(f => f.FacultyName)
                  .IsRequired()
                  .HasMaxLength(100);

            entity.HasIndex(f => f.FacultyName)
                  .IsUnique();
        });

        modelBuilder.Entity<Teacher>(entity =>
        {
            // Primary Key
            entity.HasKey(t => t.TeacherId);

            // Identity (Auto Increment)
            entity.Property(t => t.TeacherId)
                  .ValueGeneratedOnAdd();

            // EmploymentDate - date, required, min = 01.01.1990
            entity.Property(t => t.EmploymentDate)
                  .IsRequired()
                  .HasColumnType("date");


            // FirstName - nvarchar(max), required
            entity.Property(t => t.FirstName)
                  .IsRequired();

            // LastName - nvarchar(max), required
            entity.Property(t => t.LastName)
                  .IsRequired();

            // Premium - money, required, default = 0, min = 0
            entity.Property(t => t.Premium)
                  .IsRequired()
                  .HasColumnType("money")
                  .HasDefaultValue(0);


            // Salary - money, required, > 0
            entity.Property(t => t.Salary)
                  .IsRequired()
                  .HasColumnType("money");

        });
        modelBuilder.Entity<Teacher>().ToTable(x => x.HasCheckConstraint("CK_Teacher_EmploymentDate", "[EmploymentDate] >= '1990-01-01'"));
        modelBuilder.Entity<Teacher>().ToTable(x => x.HasCheckConstraint("CK_Teacher_Premium", "[Premium] >= 0"));
        modelBuilder.Entity<Teacher>().ToTable(x => x.HasCheckConstraint("CK_Teacher_Salary", "[Salary] > 0"));

        modelBuilder.Entity<Student>(entity =>
        {
            // Primary Key
            entity.HasKey(s => s.StudentId);

            // Identity (Auto Increment)
            entity.Property(s => s.StudentId)
                  .ValueGeneratedOnAdd();

            // FirstName - nvarchar(max), required
            entity.Property(s => s.FirstName)
                  .IsRequired();

            // LastName - nvarchar(max), required
            entity.Property(s => s.LastName)
                  .IsRequired();
        });
    }
}