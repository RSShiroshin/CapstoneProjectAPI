using ELP_BussinessLogic.DTOs.SessionDTOs;
using ELP_BussinessLogic.IService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ELP_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SessionController : ControllerBase
    {
        private readonly ISessionService service;
        private readonly INotificationService notificationService;

        public SessionController(ISessionService service, INotificationService notificationService)
        {
            this.service = service;
            this.notificationService = notificationService;
        }

        [Authorize]
        [HttpGet("GetWeekTimeTableOfClass/{classId}/{weekStartDate}/{weekEndDate}")]
        public ActionResult<List<WeekTimeTableDTO>> GetWeekTimeTableOfClass(int classId, DateTime weekStartDate, DateTime weekEndDate)
        {
            List<WeekTimeTableDTO> timeTable = new List<WeekTimeTableDTO>();
            try
            {
                timeTable = service.GetWeekTimeTableOfClass(classId, weekStartDate, weekEndDate);
                if (timeTable == null)
                {
                    return NotFound();
                }
                return Ok(timeTable);
            }
            catch
            {
                return BadRequest();
            }
        }

        [Authorize]
        [HttpGet("GetSessionOfTeacherOnDate/{userId}/{sessionDate}")]
        public ActionResult<SessionHompageDTO> GetSessionOfTeacherOnDate(int userId, DateTime sessionDate)
        {
            List<SessionHompageDTO> sessions = new List<SessionHompageDTO>();
            try
            {
                sessions = service.GetSessionOfTeacherOnDate(userId, sessionDate);
                return Ok(sessions);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [Route("ModifyTimeTableSession")]
        [HttpPost]
        public ActionResult<ModifyTimeTableSessionDTO> ModifyTimeTableSession(List<ModifyTimeTableSessionDTO> request)
        {
            try
            {
                service.ModifyTimeTableSession(request);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            return Ok("Chỉnh sửa thành công");
        }

        [Authorize]
        [Route("DeleteSession/{sessionId}/{repeat}")]
        [HttpDelete]
        public ActionResult<ModifyTimeTableSessionDTO> DeleteSession(int sessionId, int repeat)
        {
            try
            {
                service.DeleteSession(sessionId, repeat);
            }
            catch
            {
                return BadRequest();
            }
            return Ok("Delete Success");
        }
    }
}