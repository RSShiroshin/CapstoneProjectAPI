using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using OfficeOpenXml;

namespace ELP_DataAccess.Models;

public partial class ElpCapstoneContext : DbContext
{
    public ElpCapstoneContext()
    {
    }

    public ElpCapstoneContext(DbContextOptions<ElpCapstoneContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Class> Classes { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<DepartmentPlan> DepartmentPlans { get; set; }

    public virtual DbSet<DepartmentSubjectPlan> DepartmentSubjectPlans { get; set; }
    public virtual DbSet<District> Districts { get; set; }

    public virtual DbSet<Lesson> Lessons { get; set; }

    public virtual DbSet<LessonPlan> LessonPlans { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<Province> Provinces { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<School> Schools { get; set; }

    public virtual DbSet<SchoolYear> SchoolYears { get; set; }

    public virtual DbSet<Session> Sessions { get; set; }

    public virtual DbSet<SessionRepeat> SessionRepeats { get; set; }

    public virtual DbSet<Subject> Subjects { get; set; }

    public virtual DbSet<SubjectInOverallProgram> SubjectInOverallPrograms { get; set; }

    public virtual DbSet<SubjectPlan> SubjectPlans { get; set; }

    public virtual DbSet<SubjectTeacherDetail> SubjectTeacherDetails { get; set; }

    public virtual DbSet<TeachingInformation> TeachingInformation { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserRole> UserRoles { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var builder = new ConfigurationBuilder()
                              .SetBasePath(Directory.GetCurrentDirectory())
                              .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
        IConfigurationRoot configuration = builder.Build();
        optionsBuilder.UseSqlServer(configuration.GetConnectionString("database"));
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //AddData(modelBuilder);
        modelBuilder.Entity<Class>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__class__3213E83F862BAAA7");

            entity.ToTable("class");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ClassName)
                .HasMaxLength(20)
                .HasColumnName("class_name");
            entity.Property(e => e.Grade).HasColumnName("grade");
            entity.Property(e => e.HomeroomTeacherId).HasColumnName("homeroom_teacher_id");
            entity.Property(e => e.SchoolId).HasColumnName("school_id");

            entity.HasOne(d => d.HomeroomTeacher).WithMany(p => p.Classes)
                .HasForeignKey(d => d.HomeroomTeacherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_class_user");

            entity.HasOne(d => d.School).WithMany(p => p.Classes)
                .HasForeignKey(d => d.SchoolId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_class_school");
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__departme__3213E83F0B58FAFA");

            entity.ToTable("department");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreateAt)
                .HasColumnType("datetime2")
                .HasColumnName("create_at");
            entity.Property(e => e.DepartmentName)
                .HasMaxLength(50)
                .HasColumnName("department_name");
            entity.Property(e => e.HeadOfDepartmentId).HasColumnName("head_of_department_id");
            entity.Property(e => e.IsDisabled).HasColumnName("is_disabled");
            entity.Property(e => e.SchoolId).HasColumnName("school_id");

            entity.HasOne(d => d.HeadOfDepartment).WithMany(p => p.Departments)
                .HasForeignKey(d => d.HeadOfDepartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__departmen__head___5BE2A6F2");

            entity.HasOne(d => d.School).WithMany(p => p.Departments)
                .HasForeignKey(d => d.SchoolId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__departmen__schoo__59063A47");
        });

        modelBuilder.Entity<DepartmentPlan>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__department_plan");

            entity.ToTable("department_plan");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreateAt)
                .HasColumnType("datetime")
                .HasColumnName("create_at");
            entity.Property(e => e.DeleteAt)
                .HasColumnType("datetime")
                .HasColumnName("delete_at");
            entity.Property(e => e.FileUrl)
                .HasColumnType("text")
                .HasColumnName("file_url");
            entity.Property(e => e.Status).HasColumnName("status").HasColumnType("int");
            entity.Property(e => e.DepartmentId).HasColumnName("department_id");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("department_plan_name");
            entity.Property(e => e.SavedName)
                .HasMaxLength(40)
                .HasColumnName("saved_name");
            entity.Property(e => e.FileExtension)
                .HasMaxLength(10)
                .HasColumnName("file_extension");
            entity.Property(e => e.UpdateAt)
                .HasColumnType("datetime")
                .HasColumnName("update_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Department).WithMany(p => p.DepartmentPlans)
                .HasForeignKey(d => d.DepartmentId)
                .HasConstraintName("FK__department_pl__depart");

            entity.HasOne(d => d.User).WithMany(p => p.DepartmentPlans)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__depart_pl__user");
        });

        modelBuilder.Entity<DepartmentSubjectPlan>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__department_subject_plan");

            entity.ToTable("department_subject_plan");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreateAt)
                .HasColumnType("datetime")
                .HasColumnName("create_at");
            entity.Property(e => e.DeleteAt)
                .HasColumnType("datetime")
                .HasColumnName("delete_at");
            entity.Property(e => e.FileUrl)
                .HasColumnType("text")
                .HasColumnName("file_url");
            entity.Property(e => e.Status).HasColumnName("status").HasColumnType("int");
            entity.Property(e => e.DepartmentId).HasColumnName("department_id");
            entity.Property(e => e.SubjectId).HasColumnName("subject_id");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("department_subject_plan_name");
            entity.Property(e => e.SavedName)
                .HasMaxLength(40)
                .HasColumnName("saved_name");
            entity.Property(e => e.FileExtension)
                .HasMaxLength(10)
                .HasColumnName("file_extension");
            entity.Property(e => e.UpdateAt)
                .HasColumnType("datetime")
                .HasColumnName("update_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Department).WithMany(p => p.DepartmentSubjectPlans)
                .HasForeignKey(d => d.DepartmentId)
                .HasConstraintName("FK__department_subj_pl__depart");

            entity.HasOne(d => d.Subject).WithMany(p => p.DepartmentSubjectPlans)
                .HasForeignKey(d => d.SubjectId)
                .HasConstraintName("FK__department_subj_pl__subj");

            entity.HasOne(d => d.User).WithMany(p => p.DepartmentSubjectPlans)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__depart_subj_pl__user");
        });

        modelBuilder.Entity<District>(entity =>
        {
            entity.HasKey(e => e.DistrictCode).HasName("BB");
            entity.HasAlternateKey(e => e.DistrictCode)
            .HasName("PK_district").
            IsClustered(false);
            entity.ToTable("district");

            entity.Property(e => e.DistrictCode)
                .HasMaxLength(5)
                .IsFixedLength()
                .HasColumnName("district_code");
            entity.Property(e => e.DistrictName)
                .HasMaxLength(50)
                .HasColumnName("district_name");
            entity.Property(e => e.ProvinceCode)
                .HasMaxLength(5)
                .IsFixedLength()
                .HasColumnName("province_code");

            entity.HasOne(d => d.ProvinceCodeNavigation).WithMany(p => p.Districts)
                .HasForeignKey(d => d.ProvinceCode)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_province_district");
        });

        modelBuilder.Entity<Lesson>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__lesson__3213E83F1DC256EE");

            entity.ToTable("lesson");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Description)
                .HasMaxLength(500)
                .HasColumnName("description");
            entity.Property(e => e.LessonName)
                .HasMaxLength(100)
                .HasColumnName("lesson_name");
            entity.Property(e => e.NumberOfSession).HasColumnName("number_of_session");
            entity.Property(e => e.SubjectId).HasColumnName("subject_id");

            entity.HasOne(d => d.Subject).WithMany(p => p.Lessons)
                .HasForeignKey(d => d.SubjectId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__lesson__subject___5AEE82B9");
        });

        modelBuilder.Entity<LessonPlan>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__lesson_p__3213E83F85717179");

            entity.ToTable("lesson_plan");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreateAt)
                .HasColumnType("datetime")
                .HasColumnName("create_at");
            entity.Property(e => e.DeleteAt)
                .HasColumnType("datetime")
                .HasColumnName("delete_at");
            entity.Property(e => e.FileUrl)
                .HasColumnType("text")
                .HasColumnName("file_url");
            entity.Property(e => e.Status).HasColumnName("status").HasColumnType("int");
            entity.Property(e => e.LessonId).HasColumnName("lesson_id");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("lesson_plan_name");
            entity.Property(e => e.SavedName)
                .HasMaxLength(40)
                .HasColumnName("saved_name");
            entity.Property(e => e.FileExtension)
                .HasMaxLength(10)
                .HasColumnName("file_extension");
            entity.Property(e => e.UpdateAt)
                .HasColumnType("datetime")
                .HasColumnName("update_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Lesson).WithMany(p => p.LessonPlans)
                .HasForeignKey(d => d.LessonId)
                .HasConstraintName("FK__lesson_pl__lesso__5812160E");

            entity.HasOne(d => d.User).WithMany(p => p.LessonPlans)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__lesson_pl__user___5629CD9C");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.ToTable("notification");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IsReaded).HasColumnName("is_readed");
            entity.Property(e => e.Message)
                .HasMaxLength(100)
                .HasColumnName("message");
            entity.Property(e => e.Time)
                .HasColumnType("datetime")
                .HasColumnName("time");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__notificat__user___60A75C0F");
        });

        modelBuilder.Entity<Province>(entity =>
        {
            entity.HasKey(e => e.ProvinceCode).HasName("Aa");
            entity.HasAlternateKey(e => e.ProvinceCode)
            .HasName("PK_province_code").
            IsClustered(false);

            entity.ToTable("province");

            entity.Property(e => e.ProvinceCode)
                .HasMaxLength(5)
                .IsFixedLength()
                .HasColumnName("province_code");
            entity.Property(e => e.ProvinceName)
                .HasMaxLength(50)
                .HasColumnName("province_name");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__role__3213E83F9DE2591E");

            entity.ToTable("role");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.RoleName)
                .HasMaxLength(30)
                .HasColumnName("role_name");
        });

        modelBuilder.Entity<School>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__school__3213E83F6BEC5505");

            entity.ToTable("school");

            entity.HasIndex(e => e.DistrictCode, "IX_school_district_id");
            entity.HasIndex(e => e.ProvinceCode, "IX_school_province_id");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreateAt)
                .HasColumnType("datetime")
                .HasColumnName("create_at");
            entity.Property(e => e.DeleteAt)
                .HasColumnType("datetime")
                .HasColumnName("delete_at");
            entity.Property(e => e.DetailAddress)
                .HasMaxLength(100)
                .HasColumnName("detail_address");
            entity.Property(e => e.DistrictCode)
                .HasMaxLength(5)
                .IsFixedLength()
                .HasColumnName("district_code");
            entity.Property(e => e.ProvinceCode)
                .HasMaxLength(5)
                .IsFixedLength()
                .HasColumnName("province_code");
            entity.Property(e => e.SchoolLevel).HasColumnName("school_level");
            entity.Property(e => e.SchoolName)
                .HasMaxLength(100)
                .HasColumnName("school_name");
            entity.Property(e => e.UpdateAt)
                .HasColumnType("datetime")
                .HasColumnName("update_at");

            entity.HasOne(d => d.DistrictCodeNavigation).WithMany(p => p.Schools)
                .HasForeignKey(d => d.DistrictCode)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_district_school");

            entity.HasOne(d => d.ProvinceCodeNavigation).WithMany(p => p.Schools)
                .HasForeignKey(d => d.ProvinceCode)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_province_school");
        });

        modelBuilder.Entity<SchoolYear>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__school__year");

            entity.ToTable("school_year");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.EndTime)
                .HasColumnType("datetime")
                .HasColumnName("end_time");
            entity.Property(e => e.SchoolYearName)
                .HasMaxLength(20)
                .HasColumnName("school_year_name");
            entity.Property(e => e.StartTime)
                .HasColumnType("datetime")
                .HasColumnName("start_time");
            entity.Property(e => e.SchoolId)
                .HasColumnName("school_id");
            entity.HasOne(d => d.School)
                .WithMany(p => p.SchoolYears)
                .HasForeignKey(d => d.SchoolId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_school_year_school");
        });

        modelBuilder.Entity<Session>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__session__3213E83F2D638260");

            entity.ToTable("session");

            entity.Property(e => e.Id).HasColumnName("id");

            entity.Property(e => e.SessionNumber).HasColumnName("session_number");
            entity.Property(e => e.SessionDate).HasColumnName("sesion_date").HasColumnType("datetime");
            entity.Property(e => e.TeachingInformationId)
                .HasColumnName("teaching_information_id");
            entity.HasOne(e => e.TeachingInformation).WithMany(d => d.Sessions)
                 .HasForeignKey(e => e.TeachingInformationId)
                 .OnDelete(DeleteBehavior.ClientSetNull)
                 .HasConstraintName("FK_session_teaching_information");
            entity.HasOne(d => d.Repeat).WithMany(p => p.Sessions)
                .HasForeignKey(d => d.RepeatId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_session_session_repeat");
        });

        modelBuilder.Entity<SessionRepeat>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__session___3213E83FC7D0EA48");

            entity.ToTable("session_repeat");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ByDay)
                .HasMaxLength(20)
                .HasColumnName("by_day");
            entity.Property(e => e.Freq)
                .HasMaxLength(30)
                .HasColumnName("freq");
            entity.Property(e => e.RepeatGap).HasColumnName("repeat_gap");
            entity.Property(e => e.Until)
                .HasColumnType("datetime")
                .HasColumnName("until");
        });

        modelBuilder.Entity<Subject>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__subject__3213E83F0AB5D23B");

            entity.ToTable("subject");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DepartmentId).HasColumnName("department_id");
            entity.Property(e => e.Grade).HasColumnName("grade");
            entity.Property(e => e.TotalNumberOfSession).HasColumnName("total_number_session");
            entity.Property(e => e.IsDisabled).HasColumnName("is_disabled");
            entity.Property(e => e.SchoolId).HasColumnName("school_id");
            entity.Property(e => e.SubjectName)
                .HasMaxLength(50)
                .HasColumnName("subject_name");

            entity.HasOne(d => d.Department).WithMany(p => p.Subjects)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__subject__departm__59FA5E80");

            entity.HasOne(d => d.School).WithMany(p => p.Subjects)
                .HasForeignKey(d => d.SchoolId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__subject__school___656C112C");
        });
        modelBuilder.Entity<SubjectInOverallProgram>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__subject__overall");
            entity.ToTable("subject_in_overall_program");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.SubjectName)
                .HasMaxLength(50)
                .HasColumnName("subject_name");
            entity.Property(e => e.TotalNumberSession).HasColumnName("total_number_session");
            entity.Property(e => e.isCompulsory).HasColumnName("is_compulsory").HasColumnType("bit");
            entity.Property(e => e.Grade).HasColumnName("grade");
        });

        modelBuilder.Entity<SubjectPlan>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__subject_plan");

            entity.ToTable("subject_plan");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreateAt)
                .HasColumnType("datetime")
                .HasColumnName("create_at");
            entity.Property(e => e.DeleteAt)
                .HasColumnType("datetime")
                .HasColumnName("delete_at");
            entity.Property(e => e.FileUrl)
                .HasColumnType("text")
                .HasColumnName("file_url");
            entity.Property(e => e.Status).HasColumnName("status").HasColumnType("int");
            entity.Property(e => e.SubjectId).HasColumnName("subject_id");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("subject_plan_name");
            entity.Property(e => e.SavedName)
                .HasMaxLength(40)
                .HasColumnName("saved_name");
            entity.Property(e => e.FileExtension)
                .HasMaxLength(10)
                .HasColumnName("file_extension");

            entity.Property(e => e.UpdateAt)
                .HasColumnType("datetime")
                .HasColumnName("update_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Subject).WithMany(p => p.SubjectPlans)
                .HasForeignKey(d => d.SubjectId)
                .HasConstraintName("FK__subject_pl__subject");

            entity.HasOne(d => d.User).WithMany(p => p.SubjectPlans)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__subject_pl__user");
        });

        modelBuilder.Entity<SubjectTeacherDetail>(entity =>
        {
            entity.ToTable("subject_teacher_detail");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.SubjectId).HasColumnName("subject_id");
            entity.Property(e => e.TeacherId).HasColumnName("teacher_id");

            entity.HasOne(d => d.Subject).WithMany(p => p.SubjectTeacherDetails)
                .HasForeignKey(d => d.SubjectId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__subject_t__subje__5CD6CB2B");

            entity.HasOne(d => d.Teacher).WithMany(p => p.SubjectTeacherDetails)
                .HasForeignKey(d => d.TeacherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__subject_t__teach__5DCAEF64");
        });

        modelBuilder.Entity<TeachingInformation>(entity =>
        {
            entity.ToTable("teaching_information");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ClassId).HasColumnName("class_id");
            entity.Property(e => e.SubjectId).HasColumnName("subject_id");
            entity.Property(e => e.SchoolYearId).HasColumnName("school_year_id");
            entity.Property(e => e.TeacherId).HasColumnName("teacher_id");
            entity.HasOne(d => d.Class).WithMany(p => p.TeachingInformation)
                .HasForeignKey(d => d.ClassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__teaching__infor__class");

            entity.HasOne(d => d.SchoolYear).WithMany(p => p.TeachingInformation)
                .HasForeignKey(d => d.SchoolYearId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__teaching__infor__school_yea");

            entity.HasOne(d => d.Subject).WithMany(p => p.TeachingInformation)
                .HasForeignKey(d => d.SubjectId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__teaching__infor__subject");

            entity.HasOne(d => d.Teacher).WithMany(p => p.TeachingInformation)
                .HasForeignKey(d => d.TeacherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__teaching__infor__teacher");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__user__3213E83FE9D5D97E");

            entity.ToTable("user");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcademicLevel)
                .HasMaxLength(30)
                .HasColumnName("academic_level");
            entity.Property(e => e.Address)
                .HasMaxLength(100)
                .HasColumnName("address");
            entity.Property(e => e.CreateAt)
                .HasColumnType("datetime")
                .HasColumnName("create_at");
            entity.Property(e => e.DeleteAt)
                .HasColumnType("datetime")
                .HasColumnName("delete_at");
            entity.Property(e => e.Dob).HasColumnName("dob");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .HasColumnName("email");
            entity.Property(e => e.RefreshToken)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("refresh_token");
            entity.Property(e => e.Fullname)
                .HasMaxLength(50)
                .HasColumnName("fullname");
            entity.Property(e => e.Gender).HasColumnName("gender");
            entity.Property(e => e.Gmail)
                .HasMaxLength(50)
                .HasColumnName("gmail");
            entity.Property(e => e.Password)
                .HasMaxLength(500)
                .HasColumnName("password");
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(15)
                .HasColumnName("phone_number");
            entity.Property(e => e.SchoolId).HasColumnName("school_id");
            entity.Property(e => e.UpdateAt)
                .HasColumnType("datetime")
                .HasColumnName("update_at");

            entity.HasOne(d => d.School).WithMany(p => p.Users)
                .HasForeignKey(d => d.SchoolId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__user__school_id__5535A963");
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__user_rol__3213E83F508AD0EC");

            entity.ToTable("user_role");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.RoleId).HasColumnName("roleId");
            entity.Property(e => e.UserId).HasColumnName("userId");

            entity.HasOne(d => d.Role).WithMany(p => p.UserRoles)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__user_role__roleI__5441852A");

            entity.HasOne(d => d.User).WithMany(p => p.UserRoles)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__user_role__userI__534D60F1");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    private partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

    private static void AddData(ModelBuilder modelBuilder)
    {
        string baseDirectory = Directory.GetCurrentDirectory();
        string filePathProvince = Path.Combine(baseDirectory, "SeverSheet", "Province.xlsx");
        string filePathDistrict = Path.Combine(baseDirectory, "SeverSheet", "District.xlsx");

        FileInfo fileInfoProvince = new FileInfo(filePathProvince);
        FileInfo fileInfoDistrict = new FileInfo(filePathDistrict);
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        var provinces = ReadProvinceFromExcel(fileInfoProvince);
        var districts = ReadDistrictFromExcel(fileInfoDistrict);
        modelBuilder.Entity<Province>().HasData(provinces);
        modelBuilder.Entity<District>().HasData(districts);
        modelBuilder.Entity<SubjectInOverallProgram>().HasData(AddSubjectInOverallProgram());
        modelBuilder.Entity<Role>().HasData(
            new Role
            {
                Id = 1,
                RoleName = "Hiệu Trưởng"
            },
            new Role
            {
                Id = 2,
                RoleName = "Tổ Trưởng"
            },
            new Role
            {
                Id = 3,
                RoleName = "Giáo Viên"
            },
            new Role
            {
                Id = 4,
                RoleName = "Administrator"
            }
            );
        modelBuilder.Entity<School>().HasData(new School
        {
            Id = 1,
            SchoolName = "Trường THCS Sample",
            ProvinceCode = "01",
            DistrictCode = "001",
            DetailAddress = "Phường Sample,Quận Ba Đình, Thành Phố Hà Nội",
            SchoolLevel = 3,
            CreateAt = DateTime.Now.ToLocalTime(),
        });
        modelBuilder.Entity<User>().HasData(
        new User
        {
            Id = 1,
            Fullname = "Hiệu Trưởng",
            Email = "hieutruong@gmail.com",
            Password = "a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3",
            Gender = true,
            Dob = DateOnly.MinValue,
            AcademicLevel = "Đại Học",
            PhoneNumber = "1234567890",
            CreateAt = DateTime.Now.ToLocalTime(),
            SchoolId = 1
        }
        , new User
        {
            Id = 2,
            Fullname = "Tổ Trưởng",
            Email = "totruong@gmail.com",
            Password = "a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3",
            Gender = true,
            Dob = DateOnly.MinValue,
            AcademicLevel = "Đại Học",
            PhoneNumber = "0123456789",
            CreateAt = DateTime.Now.ToLocalTime(),
            SchoolId = 1
        },
        new User
        {
            Id = 3,
            Fullname = "Giáo Viên",
            Email = "giaovien@gmail.com",
            Password = "a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3",
            Gender = false,
            Dob = DateOnly.MinValue,
            AcademicLevel = "Đại Học",
            PhoneNumber = "0123456789",
            CreateAt = DateTime.Now.ToLocalTime(),
            SchoolId = 1
        },
       new User
       {
           Id = 4,
           Fullname = "Admin",
           Email = "admin@gmail.com",
           Password = "a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3",
           Gender = false,
           Dob = DateOnly.MinValue,
           PhoneNumber = "0123456789",
           CreateAt = DateTime.Now.ToLocalTime()
       },
       new User
       {
           Id = 5,
           Fullname = "Đức",
           Email = "ducdthe161204@fpt.edu.vn",
           Password = "a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3",
           Gender = false,
           Dob = DateOnly.MinValue,
           PhoneNumber = "0123456789",
           CreateAt = DateTime.Now.ToLocalTime(),
           Gmail = "ducdthe161204@fpt.edu.vn",
           SchoolId = 1
       },
       new User
       {
           Id = 6,
           Fullname = "Kiên",
           Email = "kienvthe163577@fpt.edu.vn",
           Password = "a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3",
           Gender = false,
           Dob = DateOnly.MinValue,
           PhoneNumber = "0123456789",
           CreateAt = DateTime.Now.ToLocalTime(),
           Gmail = "kienvthe163577@fpt.edu.vn",
           SchoolId = 1
       });
        modelBuilder.Entity<Department>().HasData(new Department
        {
            Id = 1,
            SchoolId = 1,
            DepartmentName = "Tổ Khoa Học Xã Hội",
            HeadOfDepartmentId = 2,
            IsDisabled = false,
        }, new Department
        {
            Id = 2,
            SchoolId = 1,
            DepartmentName = "Tổ Khoa Học Tự Nhiên",
            HeadOfDepartmentId = 5,
            IsDisabled = false,
        });
        modelBuilder.Entity<Subject>().HasData(new Subject
        {
            Id = 2,
            SubjectName = "Toán",
            IsDisabled = false,
            Grade = 10,
            DepartmentId = 2,
            SchoolId = 1,
            TotalNumberOfSession = 105,
        },
        new Subject
        {
            Id = 1,
            SubjectName = "Ngữ văn",
            IsDisabled = false,
            Grade = 10,
            DepartmentId = 1,
            SchoolId = 1,
            TotalNumberOfSession = 105,
        }, new Subject
        {
            Id = 3,
            SubjectName = "Toán",
            IsDisabled = false,
            Grade = 12,
            DepartmentId = 2,
            SchoolId = 1,
            TotalNumberOfSession = 105,
        },
        new Subject
        {
            Id = 4,
            SubjectName = "Ngữ văn",
            IsDisabled = false,
            Grade = 12,
            DepartmentId = 1,
            SchoolId = 1,
            TotalNumberOfSession = 105,
        });
        modelBuilder.Entity<Lesson>().HasData(new Lesson
        {
            Id = 1,
            LessonName = "Bài Đầu Tiên",
            Description = "Đây là Bài học đầu tiên",
            NumberOfSession = 1,
            SubjectId = 1
        });

        modelBuilder.Entity<UserRole>().HasData(
            new UserRole
            {
                Id = 1,
                UserId = 1,
                RoleId = 1
            },
            new UserRole
            {
                Id = 2,
                UserId = 1,
                RoleId = 3
            },
            new UserRole
            {
                Id = 3,
                UserId = 2,
                RoleId = 2
            },
            new UserRole
            {
                Id = 4,
                UserId = 2,
                RoleId = 3
            },
            new UserRole
            {
                Id = 5,
                UserId = 3,
                RoleId = 3
            },
            new UserRole
            {
                Id = 6,
                UserId = 4,
                RoleId = 4
            }, new UserRole
            {
                Id = 7,
                UserId = 5,
                RoleId = 3
            }, new UserRole
            {
                Id = 8,
                UserId = 5,
                RoleId = 2
            }, new UserRole
            {
                Id = 9,
                UserId = 6,
                RoleId = 3
            });

        modelBuilder.Entity<Class>().HasData(
            new Class
            {
                Id = 1,
                ClassName = "10A",
                Grade = 10,
                SchoolId = 1,
                HomeroomTeacherId = 2
            },
            new Class
            {
                Id = 2,
                ClassName = "10B",
                Grade = 10,
                SchoolId = 1,
                HomeroomTeacherId = 3
            });

        modelBuilder.Entity<SchoolYear>().HasData(new SchoolYear
        {
            Id = 1,
            SchoolYearName = "Kỳ 1- 2024",
            StartTime = DateTime.Parse("2024-03-04"),
            EndTime = DateTime.Parse("2024-11-01"),
            SchoolId = 1
        });

        modelBuilder.Entity<TeachingInformation>().HasData(
            new TeachingInformation
            {
                Id = 1,
                ClassId = 1,
                SubjectId = 1,
                SchoolYearId = 1,
                TeacherId = 3
            },
            new TeachingInformation
            {
                Id = 2,
                ClassId = 2,
                SubjectId = 1,
                SchoolYearId = 1,
                TeacherId = 2
            });

        modelBuilder.Entity<Session>().HasData(
            new Session
            {
                Id = 1,
                SessionNumber = 1,
                SessionDate = DateTime.Parse("2024-03-04"),
                TeachingInformationId = 1
            },
            new Session
            {
                Id = 2,
                SessionNumber = 2,
                SessionDate = DateTime.Parse("2024-03-04"),
                TeachingInformationId = 1
            },
            new Session
            {
                Id = 3,
                SessionNumber = 1,
                SessionDate = DateTime.Parse("2024-03-05"),
                TeachingInformationId = 1
            },
            new Session
            {
                Id = 4,
                SessionNumber = 3,
                SessionDate = DateTime.Parse("2024-03-06"),
                TeachingInformationId = 1
            },
            new Session
            {
                Id = 5,
                SessionNumber = 1,
                SessionDate = DateTime.Parse("2024-03-04"),
                TeachingInformationId = 2
            },
            new Session
            {
                Id = 6,
                SessionNumber = 3,
                SessionDate = DateTime.Parse("2024-03-04"),
                TeachingInformationId = 2
            });
        modelBuilder.Entity<LessonPlan>().HasData(
                new LessonPlan
                {
                    Id = 1,
                    CreateAt = DateTime.Now.ToLocalTime(),
                    FileExtension = ".zip",
                    LessonId = 1,
                    Name = "CourseTemplate.zip",
                    SavedName = "User_3__Lesson__1__Type_4",
                    FileUrl = "https://storage.googleapis.com/download/storage/v1/b/ziplessonplan/o/User_3__Lesson__1__Type_4?generation=1710961259273821&alt=media",
                    Status = 2,
                    UserId = 3
                },
                new LessonPlan
                {
                    Id = 2,
                    CreateAt = DateTime.Now.ToLocalTime(),
                    FileExtension = ".docx",
                    LessonId = 1,
                    Name = "PL4-TUẦN 19 - VĂN 6 - HUỆ.docx",
                    SavedName = "User_3__Lesson__1__Type_4",
                    FileUrl = "https://storage.googleapis.com/download/storage/v1/b/lessonplan/o/User_3__Lesson__1__Type_4.docx?generation=1710962223512642&alt=media",
                    Status = 2,
                    UserId = 3
                }
            );
        modelBuilder.Entity<SubjectPlan>().HasData(
                new SubjectPlan
                {
                    Id = 1,
                    CreateAt = DateTime.Now.ToLocalTime(),
                    FileExtension = ".docx",
                    SubjectId = 1,
                    Name = "PL3   NGỮ  VĂN 8  23-24.docx",
                    SavedName = "User__3__Subject__1__Type_3",
                    FileUrl = "https://storage.googleapis.com/download/storage/v1/b/subjectplan/o/User__3__Subject__1__Type_3.docx?generation=1710962489704172&alt=media",
                    Status = 2,
                    UserId = 3
                }
            );
        modelBuilder.Entity<DepartmentPlan>().HasData(
                new DepartmentPlan
                {
                    Id = 1,
                    CreateAt = DateTime.Now.ToLocalTime(),
                    FileExtension = ".docx",
                    DepartmentId = 1,
                    Name = "PHỤ LỤC II - TỔ KHXH.docx",
                    SavedName = "User__2__Department__1__Type_2",
                    FileUrl = "https://storage.googleapis.com/download/storage/v1/b/departmentplan/o/User__2__Department__1__Type_2.docx?generation=1710962601217690&alt=media",
                    Status = 2,
                    UserId = 2
                }
            );
        modelBuilder.Entity<DepartmentSubjectPlan>().HasData(
                new DepartmentSubjectPlan
                {
                    Id = 1,
                    CreateAt = DateTime.Now.ToLocalTime(),
                    FileExtension = ".pdf",
                    DepartmentId = 1,
                    SubjectId = 1,
                    Name = "KH ANH 6 ,7,8,9  23-24.pdf",
                    SavedName = "User_2__Depart__1__Subject__1__Type_1",
                    FileUrl = "https://storage.googleapis.com/download/storage/v1/b/departmentplan/o/User_2__Depart__1__Subject__1__Type_1.pdf?generation=1710962722217449&alt=media",
                    Status = 2,
                    UserId = 2
                }
            );
        modelBuilder.Entity<SubjectTeacherDetail>().HasData(
            new SubjectTeacherDetail
            {
                Id = 1,
                SubjectId = 1,
                TeacherId = 3
            },
            new SubjectTeacherDetail
            {
                Id = 2,
                SubjectId = 2,
                TeacherId = 6
            },
            new SubjectTeacherDetail
            {
                Id = 3,
                SubjectId = 3,
                TeacherId = 5
            },
            new SubjectTeacherDetail
            {
                Id = 4,
                SubjectId = 2,
                TeacherId = 3
            },
            new SubjectTeacherDetail
            {
                Id = 5,
                SubjectId = 1,
                TeacherId = 5
            },
            new SubjectTeacherDetail
            {
                Id = 6,
                SubjectId = 4,
                TeacherId = 6
            }
            );
    }

    private static List<Province> ReadProvinceFromExcel(FileInfo fileInfo)
    {
        using (var package = new ExcelPackage(fileInfo))
        {
            var worksheet = package.Workbook.Worksheets[0];
            var provinceDataList = new List<Province>();
            if (worksheet != null)
            {
                for (int rowProvince = 2; rowProvince <= 64; rowProvince++)
                {
                    var provinceData = new Province
                    {
                        ProvinceCode = worksheet.Cells[rowProvince, 1].Text,
                        ProvinceName = worksheet.Cells[rowProvince, 2].Text,
                    };

                    provinceDataList.Add(provinceData);
                }

                return provinceDataList;
            }

            return provinceDataList;
        }
    }

    private static List<District> ReadDistrictFromExcel(FileInfo fileInfo)
    {
        using (var package = new ExcelPackage(fileInfo))
        {
            var worksheet = package.Workbook.Worksheets[0];
            var districtDataList = new List<District>();
            if (worksheet != null)
            {
                for (int rowDistrict = 2; rowDistrict <= 706; rowDistrict++)
                {
                    var districtData = new District
                    {
                        DistrictCode = worksheet.Cells[rowDistrict, 1].Text,
                        ProvinceCode = worksheet.Cells[rowDistrict, 5].Text, // Assuming District ProvinceCode is in column E (5th column)
                        DistrictName = worksheet.Cells[rowDistrict, 2].Text,
                    };

                    districtDataList.Add(districtData);
                }

                return districtDataList;
            }

            return districtDataList;
        }
    }

    private static List<SubjectInOverallProgram> AddSubjectInOverallProgram()
    {
        List<SubjectInOverallProgram> subjects = new List<SubjectInOverallProgram>();
        (string, int)[] thpt =
[
    ("Ngữ văn",105),
    ("Toán",105),
    ("Ngoại ngữ 1",105),
    ("Lịch sử", 70),
    ("Giáo dục thể chất", 70),
    ("Giáo dục quốc phòng và an ninh", 35),
    ("Địa lí", 70),
    ("Giáo dục kinh tế và pháp luật", 70),
    ("Vật lí", 70),
    ("Hóa học", 70),
    ("Sinh học", 70),
    ("Công nghệ", 70),
    ("Tin học", 70),
    ("Âm nhạc", 70),
    ("Mĩ thuật", 70),
    ("Tiếng dân tộc thiểu số", 105),
    ("Ngoại ngữ 2", 105),
    ("Hoạt động trải nghiệm, hướng nghiệp",105),
    ("Nội dung địa phương",35)
];
        (string, int)[] thcs =
[
    ("Ngữ văn",140),
    ("Toán",140),
    ("Ngoại ngữ 1", 105),
    ("Giáo dục công dân", 35),
    ("Lịch sử và Địa lí - Lịch Sử", 70),
    ("Lịch sử và Địa lí - Địa Lí", 70),
    ("Khoa học tự nhiên - Vật Lí", 45),
    ("Khoa học tự nhiên - Hóa Học", 45),
    ("Khoa học tự nhiên - Sinh Học", 45),
    ("Công nghệ", 35),
    ("Tin học", 35),
    ("Giáo dục thể chất", 70),
    ("Âm nhạc", 35),
    ("Mĩ thuật", 35),
    ("Tiếng dân tộc thiểu số", 105),
    ("Ngoại ngữ 2", 105),
    ("Hoạt động trải nghiệm, hướng nghiệp",105),
    ("Nội dung địa phương",35)
];

        int id = 1;
        // Trung học cơ sở
        foreach (var item in thcs)
        {
            for (int grade = 6; grade <= 9; grade++)
            {
                if (item.Item1.Equals("Công nghệ") && grade >= 8)
                {
                    subjects.Add(new SubjectInOverallProgram
                    {
                        Id = id++,
                        SubjectName = item.Item1,
                        Grade = grade,
                        TotalNumberSession = item.Item2,
                        isCompulsory = item.Item1 == "Ngoại ngữ 2" || item.Item1 == "Tiếng dân tộc thiểu số" ? false : true
                    });
                }
                else
                {
                    subjects.Add(new SubjectInOverallProgram
                    {
                        Id = id++,
                        SubjectName = item.Item1,
                        Grade = grade,
                        TotalNumberSession = item.Item2,
                        isCompulsory = item.Item1 == "Ngoại ngữ 2" || item.Item1 == "Tiếng dân tộc thiểu số" ? false : true
                    });
                }
            }
        }

        // Trung học phổ thông
        foreach (var item in thpt)
        {
            for (int grade = 10; grade <= 12; grade++)
            {
                subjects.Add(new SubjectInOverallProgram
                {
                    Id = id++,
                    SubjectName = item.Item1,
                    Grade = grade,
                    TotalNumberSession = item.Item2,
                    isCompulsory = item.Item1 == "Địa lí" ||
                        item.Item1 == "Giáo dục kinh tế và pháp luật" ||
                        item.Item1 == "Vật lí" ||
                        item.Item1 == "Hóa học" ||
                        item.Item1 == "Sinh học" ||
                        item.Item1 == "Công nghệ" ||
                        item.Item1 == "Tin học" ||
                        item.Item1 == "Âm nhạc" ||
                        item.Item1 == "Mĩ thuật" ||
                        item.Item1 == "Tiếng dân tộc thiểu số" ||
                        item.Item1 == "Ngoại ngữ 2" ? false : true
                });
            }
        }

        return subjects;
    }
}