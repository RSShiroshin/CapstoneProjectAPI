namespace ELP_DataAccess.Models;

public partial class Subject
{
    public int Id { get; set; }

    public string SubjectName { get; set; } = null!;

    public bool IsDisabled { get; set; }

    public int Grade { get; set; }

    public int TotalNumberOfSession { get; set; }

    public int? DepartmentId { get; set; }

    public int SchoolId { get; set; }

    public virtual Department? Department { get; set; } = null!;

    public virtual ICollection<SubjectPlan> SubjectPlans { get; set; } = new List<SubjectPlan>();

    public virtual ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();

    public virtual School School { get; set; } = null!;

    public virtual ICollection<SubjectTeacherDetail> SubjectTeacherDetails { get; set; } = new List<SubjectTeacherDetail>();
    public virtual ICollection<DepartmentSubjectPlan> DepartmentSubjectPlans { get; set; } = new List<DepartmentSubjectPlan>();
    public virtual ICollection<TeachingInformation> TeachingInformation { get; set; } = new List<TeachingInformation>();
}