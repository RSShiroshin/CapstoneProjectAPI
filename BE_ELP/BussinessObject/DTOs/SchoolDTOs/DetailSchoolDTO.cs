namespace ELP_BussinessLogic.DTOs.SchoolDTOs
{
    public class DetailSchoolDTO
    {
        public string SchoolName { get; set; } = null!;
        public string Address { get; set; } = null!;
        public int QuantityOfTeacher { get; set; }
        public int QuantityOfSubject { get; set; }
        public string Fullname { get; set; } = null!;
        public string Gender { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public int Id { get; set; }
        public string ProvinceCode { get; set; } = null!;
        public string DistrictCode { get; set; } = null!;
        public string DetailAddress { get; set; } = null!;
        public DateOnly Dob { get; set; }
        public int SchoolLevel { get; set; }
        public int UserId { get; set; }
    }
}