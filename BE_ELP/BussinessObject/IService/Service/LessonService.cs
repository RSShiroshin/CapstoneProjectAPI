using AutoMapper;
using ELP_BussinessLogic.DTOs.LessonDTOs;
using ELP_DataAccess.DAO;
using ELP_DataAccess.Models;

namespace ELP_BussinessLogic.IService.Service
{
    public class LessonService : ILessonService
    {
        private readonly LessonDAO lessonDAO;
        private readonly LessonPlanDAO lessonPlanDAO;
        private readonly IMapper mapper;

        public LessonService(LessonDAO lessonDAO, IMapper mapper, LessonPlanDAO lessonPlanDAO)
        {
            this.lessonDAO = lessonDAO;
            this.mapper = mapper;
            this.lessonPlanDAO = lessonPlanDAO;
        }

        public List<Lesson> GetLessonOfSubject(int subjectId)
        {
            List<Lesson> lessons = new List<Lesson>();
            try
            {
                lessons = lessonDAO.GetListLessonOfSubject(subjectId);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
            return lessons;
        }

        public void AddLessonToSubject(LessonDTO lesson)
        {
            try
            {
                lessonDAO.AddLesson(mapper.Map<Lesson>(lesson));
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public void UpdateLesson(LessonDTO lesson)
        {
            try
            {
                lessonDAO.UpdateLesson(mapper.Map<Lesson>(lesson));
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public void DeleteLesson(int id)
        {
            try
            {
                if (lessonPlanDAO.GetLessonPlanByLessonId(id).Any())
                {
                    throw new Exception("Bài học hiện tại hiện vẫn đang có những tài liệu. Không thể xóa!");
                }
                lessonDAO.DeleteLesson(id);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }
    }
}