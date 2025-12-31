using ELP_BussinessLogic.DTOs.TeachingInforDTOs;
using ELP_BussinessLogic.DTOs.UserDTOs;
using ELP_BussinessLogic.IService;
using ELP_DataAccess.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ELP_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeachingInforController : ControllerBase
    {
        private ITeachingInformationService service;
        private IUserService userService;
        private ISubjectService subjectService;
        private readonly INotificationService notificationService;

        public TeachingInforController(ITeachingInformationService service, IUserService userService, ISubjectService subjectService, INotificationService notificationService)
        {
            this.service = service;
            this.userService = userService;
            this.subjectService = subjectService;
            this.notificationService = notificationService;
        }

        [Authorize]
        [Route("AssignTeacherToSubjectOfClassInSemester")]
        [HttpPost]
        public ActionResult<AddTeachingInforDTO> AssignTeacherToSubjectOfClassInSemester(List<AddTeachingInforDTO> request)
        {
            try
            {
                List<AddTeachingInforDTO> listTeachingCantCreate = new List<AddTeachingInforDTO>();
                string errorMess = "Thay đổi thất bại! Các giáo viên sau còn tiết ở lớp hiện tại: \n";
                foreach (var item in request)
                {
                    bool haveSessionLeft = service.CheckIfTeacherHaveSessionLeft(item);
                    if (haveSessionLeft)
                    {
                        listTeachingCantCreate.Add(item);
                    }
                }

                if (listTeachingCantCreate.Count > 0)
                {
                    foreach (var item in listTeachingCantCreate)
                    {
                        UserDTO user = userService.GetUserById(item.TeacherId);
                        Subject subject = subjectService.GetSubjectById(item.SubjectId);
                        errorMess += user.Fullname + " ở môn " + subject.SubjectName + "\n";
                    }
                    return BadRequest(errorMess);
                }

                foreach (var item in request)
                {
                    //+Noti
                    service.AssignTeacherToSubjectOfClassInSemester(item);
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            return Ok(request);
        }

        [Authorize]
        [Route("GetListTeachingInforOfClassInSemester/{classId}/{semesterId}/{weekStartDate}/{weekEndDate}")]
        [HttpGet]
        public ActionResult<ListTeachingInforDTO> GetListTeachingInforOfClassInSemester(int classId, int semesterId, DateTime weekStartDate, DateTime weekEndDate)
        {
            try
            {
                List<ListTeachingInforDTO> result = service.GetListTeachingInforOfClassInSemester(classId, semesterId, weekStartDate, weekEndDate);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [Route("GetListTeacherTeachingBySubject/{subjectId}")]
        [HttpGet]
        public ActionResult<SelectTeacherDTO> GetListTeacherTeachingBySubject(int subjectId)
        {
            try
            {
                List<SelectTeacherDTO> result = service.GetListTeacherTeachingBySubject(subjectId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [Route("GetListTeacherTeachingByCLassId/{classId}")]
        [HttpGet]
        public ActionResult<SelectTeacherDTO> GetListTeacherTeachingByCLassId(int classId)
        {
            try
            {
                List<SelectTeacherDTO> result = service.GetListTeacherTeachingByCLassId(classId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}