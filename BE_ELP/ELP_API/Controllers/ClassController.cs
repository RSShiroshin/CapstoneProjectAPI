using ELP_BussinessLogic.DTOs.ClassesDTOs;
using ELP_BussinessLogic.DTOs.DepartmentDTOs;
using ELP_BussinessLogic.IService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ELP_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClassController : ControllerBase
    {
        private readonly IClassesService service;
        private readonly INotificationService notificationService;

        public ClassController(IClassesService service, INotificationService notificationService)
        {
            this.service = service;
            this.notificationService = notificationService;
        }
        [Authorize]
        [HttpGet("GetListClassOfSchoolByGrade/{schoolId}/{grade}")]
        public ActionResult<List<DepartmentDTO>> GetListDepartmentBySchoolId(int schoolId, int grade)
        {
            List<ClassDTO> classes = new List<ClassDTO>();
            try
            {
                classes = service.GetListClassesBySchoolIdAndGrade(schoolId, grade);
                return Ok(classes);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize]
        [Route("CreateClass")]
        [HttpPost]
        public ActionResult<ClassDTO> CreateClass(ClassDTO classes)
        {
            try
            {
                if (service.CheckDuplicateClassName(classes.ClassName, classes.SchoolId) == true)
                {
                    return BadRequest("Tạo mới thất bại! Tên lớp đã tồn tại");
                }
                service.CreateClass(classes);

                string message = "Bạn đã được phân công làm giáo viên chủ nhiệm của lớp " + classes.ClassName;
                notificationService.SendNotifyForUser(message, classes.HomeroomTeacher.Id);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            return Ok("Tạo mới thành công");
        }
        [Authorize]
        [Route("UpdateClass")]
        [HttpPut]
        public ActionResult<ClassDTO> UpdateClass(ClassDTO classes)
        {
            try
            {
                service.UpdateClass(classes);

                string message = "Bạn đã được phân công làm giáo viên chủ nhiệm của lớp " + classes.ClassName;
                notificationService.SendNotifyForUser(message, classes.HomeroomTeacher.Id);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            return Ok("Chỉnh sửa thành công");
        }
        [Authorize]
        [Route("DeleteClass/{classId}")]
        [HttpDelete]
        public ActionResult DeleteClass(int classId)
        {
            try
            {
                service.DeleteClass(classId);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            return Ok("Xóa thành công");
        }
    }
}