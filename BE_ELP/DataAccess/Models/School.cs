namespace ELP_DataAccess.Models;

public partial class School
{
    public int Id { get; set; }

    public string SchoolName { get; set; } = null!;

    public string ProvinceCode { get; set; } = null!;

    public string DistrictCode { get; set; } = null!;

    public string DetailAddress { get; set; } = null!;

    public int SchoolLevel { get; set; }

    public DateTime CreateAt { get; set; }

    public DateTime? UpdateAt { get; set; }

    public DateTime? DeleteAt { get; set; }

    public virtual ICollection<Class> Classes { get; set; } = new List<Class>();

    public virtual ICollection<Department> Departments { get; set; } = new List<Department>();

    public virtual District DistrictCodeNavigation { get; set; } = null!;

    public virtual Province ProvinceCodeNavigation { get; set; } = null!;

    public virtual ICollection<Subject> Subjects { get; set; } = new List<Subject>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();
    public virtual ICollection<SchoolYear> SchoolYears { get; set; } = new List<SchoolYear>();
}