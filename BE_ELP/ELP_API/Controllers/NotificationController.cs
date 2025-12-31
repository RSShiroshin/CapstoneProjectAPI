using ELP_BussinessLogic.DTOs.NotificationDTOs;
using ELP_BussinessLogic.IService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ELP_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService service;

        public NotificationController(INotificationService service)
        {
            this.service = service;
        }

        [Authorize]
        [HttpGet("GetNotificationByUser/{userId}")]
        public async Task<IActionResult> GetListDepartmentBySchoolId(int userId)
        {
            List<NotificationDTO> notis = new List<NotificationDTO>();
            try
            {
                notis = (await service.GetNotificationByUser(userId)).OrderByDescending(x => x.Time).ToList();
                return Ok(notis);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [Route("ChangeNotifyStatus")]
        [HttpPut]
        public ActionResult<NotificationDTO> ChangeNotifyStatus(List<NotificationDTO> notis)
        {
            try
            {
                service.ChangeListNotifyStatus(notis);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            return Ok("Chỉnh sửa thành công");
        }
    }
}