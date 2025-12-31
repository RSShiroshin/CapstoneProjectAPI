using AutoMapper;
using ELP_BussinessLogic.DTOs.PlanDTOs;
using ELP_BussinessLogic.Utility;
using ELP_DataAccess.DAO;
using ELP_DataAccess.Models;

namespace ELP_BussinessLogic.IService.Service
{
    public class SubjectPlanService : ISubjectPlanService
    {
        private readonly IMapper _mapper;
        private readonly UserDAO _userDAO;
        private readonly SubjectDAO _subjectDAO;
        private readonly DepartmentDAO _departmentDAO;
        private readonly SubjectPlanDAO _subjectPlanDAO;
        private readonly INotificationService _notificationService;

        public SubjectPlanService(IMapper mapper, SubjectDAO subjectDAO, DepartmentDAO departmentDAO, UserDAO userDAO
            , SubjectPlanDAO subjectPlanDAO, INotificationService notificationService)
        {
            _mapper = mapper;
            _userDAO = userDAO;
            _subjectDAO = subjectDAO;
            _departmentDAO = departmentDAO;
            _subjectPlanDAO = subjectPlanDAO;
            _notificationService = notificationService;
        }

        public void DeleteSubjectPlan(int subjectPlanId)
        {
            _subjectPlanDAO.DeleteSubjectPlan(subjectPlanId);
        }

        public SubjectPlanDTO? GetSubjectPlanByPlanId(int PlanId)
        {
            return _mapper.Map<SubjectPlanDTO>(_subjectPlanDAO.GetSubjectPlanByPlanId(PlanId));
        }

        public SubjectPlanDTO? GetSubjectPlanByUserIdAndSubjectId(int UserId, int SubjectId)
        {
            return _mapper.Map<SubjectPlanDTO>(_subjectPlanDAO.GetSubjectPlanByUserIdAndSubjectId(UserId, SubjectId));
        }

        public SubjectPlanDTO? GetSubjectPlanByUserIdAndSubjectId(int UserId, int SubjectId, Status status)
        {
            return _mapper.Map<SubjectPlanDTO>(_subjectPlanDAO.GetSubjectPlanByUserIdAndSubjectId(UserId, SubjectId, (int)status));
        }

        public void SaveSubjectPlan(SubjectPlanDTO newSubjectPlan)
        {
            _subjectPlanDAO.SaveSubjectPlan(_mapper.Map<SubjectPlan>(newSubjectPlan));
            var subj = _subjectDAO.GetSubject(newSubjectPlan.SubjectId);
            var depart = _departmentDAO.GetDepartmentById((int)subj.DepartmentId);
            var teacher = _userDAO.GetUserById(newSubjectPlan.UserId);
            _notificationService.SendNotifyForUser($"Khung kế hoạch bài dạy của giáo viên {teacher.Fullname} đã được tạo.", (int)depart.HeadOfDepartmentId);
        }

        public void UpdateSubjectPlan(SubjectPlanDTO subjectPlan)
        {
            _subjectPlanDAO.UpdateSubjectPlan(_mapper.Map<SubjectPlan>(subjectPlan));
            var subj = _subjectDAO.GetSubject(subjectPlan.SubjectId);
            var depart = _departmentDAO.GetDepartmentById((int)subj.DepartmentId);
            var teacher = _userDAO.GetUserById(subjectPlan.UserId);
            _notificationService.SendNotifyForUser($"Trạng thái của Khung kế hoạch bài dạy của giáo viên {teacher.Fullname} đã thay đổi.", (int)depart.HeadOfDepartmentId);
        }
    }
}