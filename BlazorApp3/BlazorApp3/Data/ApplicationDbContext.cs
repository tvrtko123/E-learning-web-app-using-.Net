using BlazorApp3.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp3.Data;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Activity> Activities { get; set; }

    public virtual DbSet<ActivityType> ActivityTypes { get; set; }

    public virtual DbSet<Course> Courses { get; set; }

    public virtual DbSet<CourseLmodule> CourseLmodules { get; set; }

    public virtual DbSet<LearningEnvironment> LearningEnvironments { get; set; }

    public virtual DbSet<LearningModule> LearningModules { get; set; }

    public virtual DbSet<LmoduleActivity> LmoduleActivities { get; set; }

    public virtual DbSet<Sex> Sexes { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<StudentCourse> StudentCourses { get; set; }

    public virtual DbSet<StudyProgramme> StudyProgrammes { get; set; }

    public virtual DbSet<StudyProgrammeType> StudyProgrammeTypes { get; set; }

    public virtual DbSet<Teacher> Teachers { get; set; }

    public virtual DbSet<TeachersCourse> TeachersCourses { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserInRole> UserInRoles { get; set; }

    public virtual DbSet<UserRole> UserRoles { get; set; }

    public DbSet<LearningModuleConcept> LearningModuleConcepts { get; set; }

    public DbSet<LMLearningOutcome> LMLearningOutcomes { get; set; }

    public DbSet<ConceptsLMLearningOutcome> ConceptsLMLearningOutcomes { get; set; }

    public DbSet<STEMTestingActivity> STEMTestingActivities { get; set; }

    public DbSet<Tasks> Tasks { get; set; }

    public DbSet<TATasks> TATasks { get; set; }

    public DbSet<Subtask> Subtasks { get; set; }

    public DbSet<SubtaskConcept> SubtaskConcepts { get; set; }

    public DbSet<StudentSTEMAttempt> StudentSTEMAttempts { get; set; }

    public DbSet<StudentAnswer> StudentAnswers { get; set; }

    public DbSet<ActiveTestInstance> ActiveTestInstances { get; set; }

    public DbSet<StudentDraftAnswer> StudentDraftAnswers { get; set; }

    public DbSet<StudentTaskViewCount> StudentTaskViewCounts { get; set; }

    public DbSet<UserSession> UserSessions { get; set; } = null!;

    public DbSet<STEMStudentFuzzyStat> STEMStudentFuzzyStats { get; set; } = null!;

    public DbSet<STEMStudentFuzzyConceptStat> STEMStudentFuzzyConceptStats { get; set; } = null!;

    public async Task<User?> ValidateUserAsync(string iduser, string password)
    {
        Console.WriteLine($"Validating User ID: {iduser} with Password: {password}");
        return await Users.FirstOrDefaultAsync(u => u.Iduser == iduser && u.Password == password);
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=DefaultConnection");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("Croatian_CI_AS");

        modelBuilder.Entity<STEMStudentFuzzyConceptStat>()
            .HasIndex(x => new { x.StudentId, x.StemTestingActivityId, x.ConceptId })
            .IsUnique();

        modelBuilder.Entity<STEMStudentFuzzyStat>()
            .HasIndex(x => new { x.StudentId, x.StemTestingActivityId })
            .IsUnique();

        modelBuilder.Entity<UserSession>(entity =>
        {
            entity.HasKey(us => us.Id);
            entity.Property(us => us.UserId).IsRequired().HasMaxLength(50);
            entity.HasOne<User>()
                  .WithMany()
                  .HasForeignKey(us => us.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<StudentTaskViewCount>()
            .HasIndex(e => new { e.Idstudent, e.TaskID })
            .IsUnique();

        modelBuilder.Entity<StudentTaskViewCount>()
            .HasOne(v => v.Student)
            .WithMany() // ili .WithMany(s => s.StudentTaskViewCounts) ako postoji navigation
            .HasForeignKey(v => v.Idstudent)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<StudentTaskViewCount>()
            .HasOne(v => v.Task)
            .WithMany() // ili .WithMany(t => t.StudentTaskViewCounts) ako postoji navigation
            .HasForeignKey(v => v.TaskID)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<StudentDraftAnswer>(entity =>
        {
            entity.ToTable("StudentDraftAnswers", schema: "Activities");

            entity.HasIndex(e => new { e.AttemptID, e.SubtaskID }).IsUnique();

            entity.HasOne(d => d.Attempt)
                .WithMany()
                .HasForeignKey(d => d.AttemptID)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(d => d.Subtask)
                .WithMany()
                .HasForeignKey(d => d.SubtaskID)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ActiveTestInstance>(entity =>
        {
            entity.HasKey(e => e.ID); // Primary key
            entity.Property(e => e.StudentID).IsRequired();
            entity.Property(e => e.STEMTestingActivityID).IsRequired();
            entity.Property(e => e.StartTime).IsRequired();
            entity.Property(e => e.TestStateJson).HasColumnType("nvarchar(max)");
        });

        modelBuilder.Entity<StudentSTEMAttempt>()
            .HasKey(a => a.IDAttempt);

        modelBuilder.Entity<StudentSTEMAttempt>()
            .HasOne(a => a.Student)
            .WithMany()
            .HasForeignKey(a => a.StudentID)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<StudentSTEMAttempt>()
            .HasOne(a => a.STEMTestingActivity)
            .WithMany()
            .HasForeignKey(a => a.STEMTestingActivityID)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<StudentAnswer>(entity =>
        {
            entity.HasKey(sa => sa.ID);
            entity.Property(sa => sa.AnswerText).IsRequired();
            entity.Property(sa => sa.PointsEarned).HasColumnType("decimal(18,2)");

            // ✅ Fix the relationship
            entity.HasOne(sa => sa.StudentSTEMAttempt)
                  .WithMany(attempt => attempt.StudentAnswers)
                  .HasForeignKey(sa => sa.AttemptID)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<StudentAnswer>()
            .HasOne(sa => sa.Subtask)
            .WithMany() // ili .WithMany(st => st.StudentAnswers) ako imaš navigation
            .HasForeignKey(sa => sa.SubtaskID)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<StudentAnswer>()
            .Property(sa => sa.AnswerText)
            .IsRequired(false);

        modelBuilder.Entity<ConceptsLMLearningOutcome>()
           .HasOne(c => c.LearningModuleConcept)
           .WithMany(c => c.ConceptsLMLearningOutcomes)
           .HasForeignKey(c => c.LmConceptId)
           .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Course>()
            .HasMany(c => c.CourseLmodules)
            .WithOne(lm => lm.Course)
            .HasForeignKey(lm => lm.CourseId)
            .OnDelete(DeleteBehavior.Cascade); // Ensures cascading delete

        modelBuilder.Entity<SubtaskConcept>()
            .HasOne(sc => sc.LearningModuleConcept)
            .WithMany(lmc => lmc.SubtaskConcepts)
            .HasForeignKey(sc => sc.LMConceptID)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<SubtaskConcept>()
            .HasOne(sc => sc.Subtask)
            .WithMany(s => s.SubtaskConcepts)
            .HasForeignKey(sc => sc.SubtaskID)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Subtask>()
            .HasKey(s => s.IDSubtask);

        modelBuilder.Entity<Subtask>()
            .Property(s => s.CorrectSolution)
            .HasColumnType("decimal(12,2)");

        modelBuilder.Entity<Subtask>()
            .Property(s => s.DeviationInterval)
            .HasColumnType("decimal(5,2)");

        modelBuilder.Entity<Subtask>()
            .Property(s => s.Points)
            .HasColumnType("decimal(5,2)");

        modelBuilder.Entity<Subtask>()
            .HasOne(s => s.Task)
            .WithMany(t => t.Subtasks)
            .HasForeignKey(s => s.TaskID)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<TATasks>()
            .HasOne(t => t.STEMTestingActivity)
            .WithMany(s => s.TATasks)
            .HasForeignKey(t => t.STEMTA_ID)
            .OnDelete(DeleteBehavior.Cascade);

        // Define relationship between Tasks and TATasks
        modelBuilder.Entity<TATasks>()
            .HasOne(t => t.Task)
            .WithMany(t => t.TATasks)
            .HasForeignKey(t => t.TaskID)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<STEMTestingActivity>(entity =>
        {
            entity.HasKey(e => e.IDSTEMTestingActivity);

            entity.ToTable("STEMTestingActivity", "Activities"); // Explicitly map to the correct table

            entity.HasOne(e => e.Activity)
                  .WithOne(a => a.STEMTestingActivity)
                  .HasForeignKey<STEMTestingActivity>(e => e.ActivityID)
                  .OnDelete(DeleteBehavior.Cascade); // Ensure cascade delete is configured
        });

        // LearningModuleConcepts Relationships
        modelBuilder.Entity<LearningModuleConcept>()
            .HasOne(lmc => lmc.LearningModule)
            .WithMany(lm => lm.LearningModuleConcepts)
            .HasForeignKey(lmc => lmc.Lmid)
            .OnDelete(DeleteBehavior.Cascade);

        // LMLearningOutcomes Relationships
        modelBuilder.Entity<LMLearningOutcome>()
            .HasOne(lmo => lmo.LearningModule)
            .WithMany(lm => lm.LMLearningOutcomes)
            .HasForeignKey(lmo => lmo.Lmid)
            .OnDelete(DeleteBehavior.Cascade);

        // ConceptsLMLearningOutcomes Relationships
        modelBuilder.Entity<ConceptsLMLearningOutcome>()
            .HasOne(c => c.LearningModuleConcept)
            .WithMany(lmc => lmc.ConceptsLMLearningOutcomes)
            .HasForeignKey(c => c.LmConceptId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ConceptsLMLearningOutcome>()
            .HasOne(c => c.LmLearningOutcome)
            .WithMany(lmo => lmo.ConceptsLMLearningOutcomes)
            .HasForeignKey(c => c.LmLearningOutcomeId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Activity>(entity =>
        {
            entity.HasKey(e => e.Idactivity).HasName("PK_Activity");

            entity.ToTable("Activities", "Activities", tb => tb.HasComment("Aktivnost se klasificira u jednu od 5 skupina, ovisno o tome što joj pridružujemo:\r\n1. Učenje - modul sadržaja (ContentModule)\r\n2. Testiranje - provjera znanja\r\n3. Nastavna aktivnost (LearningActivity) - alati\r\n4. Pomoćna aktivnost - resurs (dokument, slika,...) \r\n5. Aktivnost odluke (mogućnost odabira alata ili suradnika) - način grupiranja/rangiranja alata"));

            entity.HasOne(d => d.ActivityType).WithMany(p => p.Activities)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Activity_ActivityType");

            entity.HasOne(d => d.LearningEnvironment).WithMany(p => p.Activities).HasConstraintName("FK_Activities_LearningEnvironment");
        });

        modelBuilder.Entity<ActivityType>(entity =>
        {
            entity.Property(e => e.Active).HasDefaultValue(true);
        });

        //modelBuilder.Entity<Category>(entity =>
        //{
        //    entity.HasKey(e => e.Idcategory).HasName("PK_Activities.Category");
        //});

        modelBuilder.Entity<CourseLmodule>(entity =>
        {
            entity.HasKey(e => e.IdcourseLmodule).HasName("PK_LDesignLModule");

            entity.HasOne(d => d.Course).WithMany(p => p.CourseLmodules)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CourseLModule_Courses");

            entity.HasOne(d => d.LearningModule).WithMany(p => p.CourseLmodules)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LDesignLModule_LearningModule");
        });

        modelBuilder.Entity<LearningModule>(entity =>
        {
            entity.HasKey(e => e.IdlearningModule).HasName("PK_LearningModule_1");
        });

        modelBuilder.Entity<LmoduleActivity>(entity =>
        {
            entity.HasOne(d => d.Activity).WithMany(p => p.LmoduleActivities)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LModuleActivity_Activities");

            entity.HasOne(d => d.LearningModule).WithMany(p => p.LmoduleActivities)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LModuleActivity_LearningModule");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.Idstudent).HasName("PK_Student");

            entity.HasOne(d => d.IdstudentNavigation).WithOne(p => p.Student).HasConstraintName("FK_Students_Users");

            entity.HasOne(d => d.Sex).WithMany(p => p.Students)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Students_Sex");

            entity.HasOne(d => d.StudyProgramme).WithMany(p => p.Students)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Students_StudyProgramme");
        });

        modelBuilder.Entity<StudentCourse>(entity =>
        {
            entity.HasOne(d => d.Course).WithMany(p => p.StudentCourses)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_StudentCourse_Courses");

            entity.HasOne(d => d.Student).WithMany(p => p.StudentCourses)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_StudentCourse_Students");
        });

        modelBuilder.Entity<Teacher>(entity =>
        {
            entity.HasOne(d => d.IdteacherNavigation).WithOne(p => p.Teacher)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Teachers_Users");
        });

        modelBuilder.Entity<TeachersCourse>(entity =>
        {
            entity.HasOne(d => d.Course).WithMany(p => p.TeachersCourses)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_TeachersCourses_Courses");

            entity.HasOne(d => d.Teacher).WithMany(p => p.TeachersCourses)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_TeachersCourses_Teachers");
        });

        modelBuilder.Entity<UserInRole>(entity =>
        {
            entity.HasOne(d => d.Role).WithMany(p => p.UserInRoles)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserInRoles_UserRoles");

            entity.HasOne(d => d.User).WithMany(p => p.UserInRoles)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserInRoles_Users");
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasKey(e => e.Idrole).HasName("PK_UserRoles_1");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
