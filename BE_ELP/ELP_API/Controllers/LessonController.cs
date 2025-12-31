using AutoMapper;
using ELP_BussinessLogic.DTOs.LessonDTOs;
using ELP_BussinessLogic.DTOs.SubjectDTOs;
using ELP_BussinessLogic.IService;
using ELP_DataAccess.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ELP_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LessonController : ControllerBase
    {
        private readonly ILessonService _lessonService;
        private readonly INotificationService notificationService;
        private readonly IMapper _mapper;

        public LessonController(ILessonService lessonService, INotificationService notificationService, IMapper mapper)
        {
            _lessonService = lessonService;
            this.notificationService = notificationService;
            _mapper = mapper;
        }

        [Authorize]
        [HttpGet("GetListLessonOfSubject/{subjectId}")]
        public IActionResult GetListLessonOfSubject(int subjectId)
        {
            List<Lesson> lessons = _lessonService.GetLessonOfSubject(subjectId);
            if (lessons == null)
                return NotFound();

            var result = _mapper.Map<List<LessonDTO>>(lessons);
            return Ok(result);
        }

        [Authorize]
        [HttpGet("TeacherGetListLessonOfSubject/{subjectId}/{userId}")]
        public IActionResult TeacherGetListLessonOfSubject(int subjectId, int userId)
        {
            List<Lesson> subs = _lessonService.GetLessonOfSubject(subjectId);

            if (subs == null)
                return NotFound();

            var result = _mapper.Map<List<TeacherViewLessonsDTO>>(subs);

            int status = 4;
            int i = 0;
            foreach (var lesson in subs)
            {
                DateTime? lessonLastUpdate = DateTime.MinValue;
                if (lesson.LessonPlans.Count == 0)
                {
                    lessonLastUpdate = null;
                    status = 4;
                }
                foreach (var lessonPlan in lesson.LessonPlans)
                {
                    if (lessonPlan.User.Id == userId)
                    {
                        if (lessonPlan.UpdateAt.HasValue && lessonPlan.UpdateAt > lessonLastUpdate)
                        {
                            lessonLastUpdate = lessonPlan.UpdateAt.Value;
                        }

                        if (lessonPlan.CreateAt > lessonLastUpdate)
                        {
                            lessonLastUpdate = lessonPlan.CreateAt;
                        }
                        status = lessonPlan.Status;
                    }
                    else
                    {
                        lessonLastUpdate = null;
                        status = 4;
                    }
                }
                result[i].LessonPlanLastUpdate = lessonLastUpdate;
                result[i].Status = status;
                i++;
            }

            return Ok(result);
        }

        [Authorize]
        [HttpGet("PrincipalGetListLessonOfSubject/{subjectId}/{userId}")]
        public IActionResult PrincipalGetListLessonOfSubject(int subjectId, int userId)
        {
            List<Lesson> subs = _lessonService.GetLessonOfSubject(subjectId);

            if (subs == null)
                return NotFound();

            var result = _mapper.Map<List<TeacherViewLessonsDTO>>(subs);

            int status = 4;
            int i = 0;
            foreach (var lesson in subs)
            {
                DateTime? lessonLastUpdate = DateTime.MinValue;
                if (lesson.LessonPlans.Count == 0)
                {
                    lessonLastUpdate = null;
                    status = 4;
                }
                foreach (var lessonPlan in lesson.LessonPlans)
                {
                    if (lessonPlan.User.Id == userId)
                    {
                        if (lessonPlan.UpdateAt.HasValue && lessonPlan.UpdateAt > lessonLastUpdate)
                        {
                            lessonLastUpdate = lessonPlan.UpdateAt.Value;
                        }

                        if (lessonPlan.CreateAt > lessonLastUpdate)
                        {
                            lessonLastUpdate = lessonPlan.CreateAt;
                        }

                        if (lessonPlan.Status != 1)
                        {
                            lessonLastUpdate = null;
                        }
                        status = lessonPlan.Status;
                    }
                    else
                    {
                        lessonLastUpdate = null;
                        status = 4;
                    }
                }
                result[i].LessonPlanLastUpdate = lessonLastUpdate;
                result[i].Status = status;
                i++;
            }

            return Ok(result);
        }

        [Authorize]
        [HttpPost("AddLessonToSubject")]
        public ActionResult AddLessonToSubject(LessonDTO lesson)
        {
            try
            {
                _lessonService.AddLessonToSubject(lesson);
                return Ok(lesson);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPut("UpdateLesson")]
        public ActionResult UpdateLesson(LessonDTO lesson)
        {
            try
            {
                _lessonService.UpdateLesson(lesson);
                return Ok(lesson);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("DeleteLesson/{id}")]
        public ActionResult DeleteLesson(int id)
        {
            try
            {
                _lessonService.DeleteLesson(id);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}