using ELP_BussinessLogic.DTOs.SemesterDTOs;
using ELP_BussinessLogic.IService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ELP_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SemesterController : ControllerBase
    {
        private readonly ISemesterService service;
        private readonly INotificationService notificationService;

        public SemesterController(ISemesterService service, INotificationService notificationService)
        {
            this.service = service;
            this.notificationService = notificationService;
        }

        [Authorize]
        [HttpGet("GetListSemesterOfSchool/{schoolId}")]
        public ActionResult<ListSemesterDTO> GetListSemesterOfSchool(int schoolId)
        {
            List<ListSemesterDTO> semesters = new List<ListSemesterDTO>();
            try
            {
                semesters = service.GetListSemesterOfSchool(schoolId);
                //if (semesters == null)
                //{
                //    return NotFound();
                //}
                return Ok(semesters);
            }
            catch
            {
                return BadRequest();
            }
        }

        [Authorize]
        [HttpGet("GetListWeekOfSemester/{semesterId}")]
        public ActionResult<SemesterWeekDTO> GetListWeekOfSemester(int semesterId)
        {
            List<SemesterWeekDTO> weeks = new List<SemesterWeekDTO>();
            try
            {
                weeks = service.GetListWeekOfSemester(semesterId);
                //if (weeks == null)
                //{
                //    return NotFound();
                //}
                return Ok(weeks);
            }
            catch
            {
                return BadRequest();
            }
        }

        [Authorize]
        [Route("CreateSemester")]
        [HttpPost]
        public ActionResult<CreateSemesterDTO> CreateSemester(CreateSemesterDTO semester)
        {
            try
            {
                if (service.checkDuplicateSemester(semester.StartTime, semester.EndTime, semester.SchoolId) == true)
                {
                    return BadRequest("Tạo mới thất bại! Thời gian bị trùng với các năm khác.");
                }
                service.CreateSemester(semester);

                //Notification
                string message = "Hiệu trưởng đã thêm năm học mới " + semester.StartTime.Year + "-" + semester.EndTime.Year;
                notificationService.SendNotifyForSchool(message, semester.SchoolId);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            return Ok(semester);
        }

        [Authorize]
        [Route("DeleteSemester/{semesterId}")]
        [HttpDelete]
        public ActionResult DeleteSemester(int semesterId)
        {
            try
            {
                service.DeleteSemester(semesterId);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            return Ok("Xóa thành công");
        }
    }
}