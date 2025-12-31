namespace ELP_BussinessLogic.IService.Service
{
    using AutoMapper;
    using ELP_BussinessLogic.DTOs.PlanDTOs;
    using ELP_BussinessLogic.Utility;
    using ELP_DataAccess.DAO;
    using ELP_DataAccess.Models;

    /// <summary>
    /// Service for Department Plan.
    /// </summary>
    public class DepartmentPlanService(DepartmentPlanDAO departmentPlanDAO, DepartmentDAO departmentDAO, INotificationService notiService,
        SubjectDAO subjectDAO, UserDAO userDAO, IMapper mapper) : IDepartmentPlanService
    {
        private readonly DepartmentPlanDAO departmentPlanDAO = departmentPlanDAO;
        private readonly INotificationService notiService = notiService;
        private readonly DepartmentDAO departmentDAO = departmentDAO;
        private readonly SubjectDAO subjectDAO = subjectDAO;
        private readonly UserDAO userDAO = userDAO;
        private readonly IMapper mapper = mapper;

        public void DeleteDepartmentPlan(int departmentPlanId)
        {
            this.departmentPlanDAO.DeleteDepartmentPlan(departmentPlanId);
        }

        public DepartmentPlanDTO? GetDepartmentPlanByDepartmentId(int DepartmentId)
        {
            return this.mapper.Map<DepartmentPlanDTO>(this.departmentPlanDAO.GetDepartmentPlanByDepartmentId(DepartmentId));
        }

        public DepartmentPlanDTO? GetDepartmentPlanByDepartmentId(int DepartmentId, Status status)
        {
            return this.mapper.Map<DepartmentPlanDTO>(this.departmentPlanDAO.GetDepartmentPlanByDepartmentId(DepartmentId, (int)status));
        }

        public DepartmentPlanDTO? GetDepartmentPlanByPlanId(int PlanId)
        {
            return this.mapper.Map<DepartmentPlanDTO>(this.departmentPlanDAO.GetDepartmentPlanByPlanId(PlanId));
        }

        /// <inheritdoc/>
        public List<DepartmentPlanDTO> GetAllDepartmentPlanByPlanId(int schoolId, Status status)
        {
            List<DepartmentPlanDTO> list = new List<DepartmentPlanDTO>();
            foreach (var depart in this.departmentDAO.GetListDepartmentBySchoolId(schoolId))
            {
                var plan = this.departmentPlanDAO.GetDepartmentPlanByDepartmentId(depart.Id, (int)status);
                if (plan != null)
                {
                    list.Add(this.mapper.Map<DepartmentPlanDTO>(plan));
                }
            }
            return list;
        }

        /// <inheritdoc/>
        public void SaveDepartmentPlan(DepartmentPlanDTO newDepartmentPlan)
        {
            this.departmentPlanDAO.SaveDepartmentPlan(this.mapper.Map<DepartmentPlan>(newDepartmentPlan));
            var tmp = this.departmentDAO.GetDepartmentById(newDepartmentPlan.DepartmentId);
            var prin = this.userDAO.GetPrincipalOfSchool(tmp.SchoolId);
            if (prin != null)
            {
                this.notiService.SendNotifyForUser($"Kế hoạch tổ chức hoạt động giáo dục của {tmp.DepartmentName} đã được tạo.", prin.Id);
            }
        }

        /// <inheritdoc/>
        public void UpdateDepartmentPlan(DepartmentPlanDTO departmentPlan)
        {
            departmentPlanDAO.UpdateDepartmentPlan(mapper.Map<DepartmentPlan>(departmentPlan));
            var tmp = departmentDAO.GetDepartmentById(departmentPlan.DepartmentId);
            var prin = userDAO.GetPrincipalOfSchool(tmp.SchoolId);
            if (prin != null)
            {
                notiService.SendNotifyForUser($"Kế hoạch tổ chức hoạt động giáo dục của {tmp.DepartmentName} đã thay đổi.", prin.Id);
                notiService.SendNotifyForUser($"Trạng thái của  Khung Kế hoạch dạy học môn học của {tmp.DepartmentName} đã thay đổi.", (int)tmp.HeadOfDepartmentId);
            }
        }

        public void DeleteDepartmentSubjectPlan(int DepartmentSubjectPlanId)
        {
            departmentPlanDAO.DeleteDepartmentSubjectPlan(DepartmentSubjectPlanId);
        }

        public DepartmentSubjectPlanDTO? GetDepartmentSubjectPlan(int DepartmentId, int SubjectId)
        {
            return mapper.Map<DepartmentSubjectPlanDTO>(departmentPlanDAO.GetDepartmentSubjectPlan(DepartmentId, SubjectId));
        }

        public DepartmentSubjectPlanDTO? GetDepartmentSubjectPlan(int DepartmentId, int SubjectId, Status status)
        {
            return mapper.Map<DepartmentSubjectPlanDTO>(departmentPlanDAO.GetDepartmentSubjectPlan(DepartmentId, SubjectId, (int)status));
        }

        public DepartmentSubjectPlanDTO? GetDepartmentSubjectPlanByPlanId(int PlanId)
        {
            return mapper.Map<DepartmentSubjectPlanDTO>(departmentPlanDAO.GetDepartmentSubjectPlanbyPlanId(PlanId));
        }

        public List<DepartmentSubjectPlanDTO> GetAllDepartmentSubjectPlan(int schoolId, Status status)
        {
            List<DepartmentSubjectPlanDTO> list = new List<DepartmentSubjectPlanDTO>();
            foreach (var depart in departmentDAO.GetListDepartmentBySchoolId(schoolId))
            {
                foreach (var subj in subjectDAO.GetSubjectByDepartment(depart.Id))
                {
                    var plan = departmentPlanDAO.GetDepartmentSubjectPlan(depart.Id, subj.Id, (int)status);
                    if (plan != null)
                    {
                        list.Add(mapper.Map<DepartmentSubjectPlanDTO>(plan));
                    }
                }
            }
            return list;
        }

        public void SaveDepartmentSubjectPlan(DepartmentSubjectPlanDTO newDepartmentSubjectPlan)
        {
            departmentPlanDAO.SaveDepartmentSubjectPlan(mapper.Map<DepartmentSubjectPlan>(newDepartmentSubjectPlan));
            var tmp = departmentDAO.GetDepartmentById(newDepartmentSubjectPlan.DepartmentId);
            var prin = userDAO.GetPrincipalOfSchool(tmp.SchoolId);
            if (prin != null)
            {
                notiService.SendNotifyForUser($"Khung Kế hoạch dạy học môn học của {tmp.DepartmentName} đã được tạo.", prin.Id);
            }
        }

        /// <inheritdoc/>
        public void UpdateDepartmentSubjectPlan(DepartmentSubjectPlanDTO departmentSubjectPlan)
        {
            this.departmentPlanDAO.UpdateDepartmentSubjectPlan(mapper.Map<DepartmentSubjectPlan>(departmentSubjectPlan));
            var tmp = this.departmentDAO.GetDepartmentById(departmentSubjectPlan.DepartmentId);
            var prin = this.userDAO.GetPrincipalOfSchool(tmp.SchoolId);

            if (prin != null)
            {
                this.notiService.SendNotifyForUser($"Trạng thái của  Khung Kế hoạch dạy học môn học của {tmp.DepartmentName} đã thay đổi.", prin.Id);
                this.notiService.SendNotifyForUser($"Trạng thái của  Khung Kế hoạch dạy học môn học của {tmp.DepartmentName} đã thay đổi.", (int)tmp.HeadOfDepartmentId);
            }
        }
    }
}