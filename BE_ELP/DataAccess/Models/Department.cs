namespace ELP_DataAccess.Models;

public partial class Department
{
    public int Id { get; set; }

    public string DepartmentName { get; set; } = null!;

    public bool IsDisabled { get; set; }

    public int SchoolId { get; set; }

    public int? HeadOfDepartmentId { get; set; }

    public DateTime CreateAt { get; set; }

    public virtual User? HeadOfDepartment { get; set; } = null!;

    public virtual School School { get; set; } = null!;

    public virtual ICollection<Subject> Subjects { get; set; } = new List<Subject>();
    public virtual ICollection<DepartmentPlan> DepartmentPlans { get; set; } = new List<DepartmentPlan>();
    public virtual ICollection<DepartmentSubjectPlan> DepartmentSubjectPlans { get; set; } = new List<DepartmentSubjectPlan>();
}