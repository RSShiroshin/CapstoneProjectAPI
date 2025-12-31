using ELP_DataAccess.Models;

namespace ELP_BussinessLogic.DTOs.UserDTOs
{
    public class UserDTO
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
        public virtual School School { get; set; } = null!;
        public List<Department> Departments { get; set; }
        public List<LessonPlan> LessonPlans { get; set; }
        public List<Subject> Subjects { get; set; }
    }
}