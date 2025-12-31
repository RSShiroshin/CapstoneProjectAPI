namespace ELP_DataAccess.Models;

public partial class User
{
    public int Id { get; set; }

    public string Fullname { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public bool Gender { get; set; }

    public DateOnly Dob { get; set; }

    public string? Address { get; set; }

    public string? AcademicLevel { get; set; }

    public string PhoneNumber { get; set; } = null!;

    public string? Gmail { get; set; }

    public string? RefreshToken { get; set; }

    public DateTime CreateAt { get; set; }

    public DateTime? UpdateAt { get; set; }

    public DateTime? DeleteAt { get; set; }

    public int? SchoolId { get; set; }

    public virtual ICollection<Class> Classes { get; set; } = new List<Class>();

    public virtual ICollection<Department> Departments { get; set; } = new List<Department>();

    public virtual ICollection<LessonPlan> LessonPlans { get; set; } = new List<LessonPlan>();
    public virtual ICollection<SubjectPlan> SubjectPlans { get; set; } = new List<SubjectPlan>();
    public virtual ICollection<DepartmentPlan> DepartmentPlans { get; set; } = new List<DepartmentPlan>();
    public virtual ICollection<DepartmentSubjectPlan> DepartmentSubjectPlans { get; set; } = new List<DepartmentSubjectPlan>();

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    public virtual School? School { get; set; }

    public virtual ICollection<SubjectTeacherDetail> SubjectTeacherDetails { get; set; } = new List<SubjectTeacherDetail>();

    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public virtual ICollection<TeachingInformation> TeachingInformation { get; set; } = new List<TeachingInformation>();
}