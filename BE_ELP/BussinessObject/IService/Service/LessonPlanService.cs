using AutoMapper;
using ELP_BussinessLogic.DTOs.PlanDTOs;
using ELP_BussinessLogic.Utility;
using ELP_DataAccess.DAO;
using ELP_DataAccess.Models;

namespace ELP_BussinessLogic.IService.Service
{
    public class LessonPlanService : ILessonPlanService
    {
        private readonly LessonPlanDAO _lessonPlanDAO;
        private readonly IMapper _mapper;

        public LessonPlanService(LessonPlanDAO lessonPlanDAO, IMapper mapper)
        {
            _lessonPlanDAO = lessonPlanDAO;
            _mapper = mapper;
        }

        public void DeleteLessonPlan(int lessonPlanId)
        {
            _lessonPlanDAO.DeleteLessonPlan(lessonPlanId);
        }

        public LessonPlanDTO? GetLessonPlanByPlanId(int PlanId)
        {
            return _mapper.Map<LessonPlanDTO>(_lessonPlanDAO.GetLessonPlanByPlanId(PlanId));
        }

        public List<LessonPlanDTO> GetLessonPlanByUserIdAndLessonId(int UserId, int LessonId)
        {
            return _mapper.Map<List<LessonPlanDTO>>(_lessonPlanDAO.GetLessonPlanByUserIdAndLessonId(UserId, LessonId));
        }

        public List<LessonPlanDTO> GetLessonPlanByUserIdAndLessonId(int UserId, int LessonId, Status status)
        {
            return _mapper.Map<List<LessonPlanDTO>>(_lessonPlanDAO.GetLessonPlanByUserIdAndLessonId(UserId, LessonId, (int)status));
        }

        public void SaveLessonPlan(LessonPlanDTO newLessonPlan)
        {
            _lessonPlanDAO.SaveLessonPlan(_mapper.Map<LessonPlan>(newLessonPlan));
        }

        public void UpdateLessonPlan(LessonPlanDTO lessonPlan)
        {
            _lessonPlanDAO.UpdateLessonPlan(_mapper.Map<LessonPlan>(lessonPlan));
        }
    }
}