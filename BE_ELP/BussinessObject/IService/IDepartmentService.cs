using ELP_BussinessLogic.DTOs.DepartmentDTOs;
using ELP_BussinessLogic.DTOs.SubjectDTOs;

namespace ELP_BussinessLogic.IService
{
    public interface IDepartmentService
    {
        public DetailDepartmentDTO GetDetailDepartmentById(int id);

        public DepartmentDTO GetDetailDepartmentByHodId(int id);

        public DepartmentDTO GetDepartmentByName(string departmentName);

        public List<DepartmentDTO> GetListDepartmentBySchoolId(int id);

        public void CreateDepartment(AddDepartmentDTO o);

        public void UpdateDepartment(UpdateDepartmentDTO o);

        public void DeleteDepartment(int id);

        List<SubjectGradeDTO> GetSubjectsOfDepartmentByHodId(int headOfDepartmentId);

        SelectDepartmentDTO GetSelectDepartmentByHodId(int headOfDepartmentId);

        void AssignTeacherToDepartment(int teacherId, int departmentId);

        bool CheckHoDInOtherDepartment(int headOfDepartmentId);

        bool CheckHoDInOtherDepartment(int headOfDepartmentId, int departmentId);

        bool CheckIfUserIsPrincipal(int userId);
    }
}