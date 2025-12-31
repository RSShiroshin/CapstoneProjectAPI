using ELP_BussinessLogic.DTOs.PlanDTOs;
using ELP_BussinessLogic.Utility;

namespace ELP_BussinessLogic.IService
{
    public interface IDepartmentPlanService
    {
        DepartmentPlanDTO? GetDepartmentPlanByDepartmentId(int DepartmentId);

        DepartmentPlanDTO? GetDepartmentPlanByDepartmentId(int DepartmentId, Status status);

        DepartmentPlanDTO? GetDepartmentPlanByPlanId(int PlanId);

        List<DepartmentPlanDTO> GetAllDepartmentPlanByPlanId(int schoolId, Status status);

        void SaveDepartmentPlan(DepartmentPlanDTO newDepartmentPlan);

        void UpdateDepartmentPlan(DepartmentPlanDTO departmentPlan);

        void DeleteDepartmentPlan(int departmentPlanId);

        void DeleteDepartmentSubjectPlan(int DepartmentSubjectPlanId);

        DepartmentSubjectPlanDTO? GetDepartmentSubjectPlan(int DepartmentId, int SubjectId);

        DepartmentSubjectPlanDTO? GetDepartmentSubjectPlan(int DepartmentId, int SubjectId, Status status);

        DepartmentSubjectPlanDTO? GetDepartmentSubjectPlanByPlanId(int PlanId);

        List<DepartmentSubjectPlanDTO> GetAllDepartmentSubjectPlan(int schoolId, Status status);

        void SaveDepartmentSubjectPlan(DepartmentSubjectPlanDTO newDepartmentSubjectPlan);

        void UpdateDepartmentSubjectPlan(DepartmentSubjectPlanDTO departmentSubjectPlan);
    }
}