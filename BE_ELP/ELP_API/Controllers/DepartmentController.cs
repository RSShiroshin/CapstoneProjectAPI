using ELP_BussinessLogic.DTOs.DepartmentDTOs;
using ELP_BussinessLogic.DTOs.SubjectDTOs;
using ELP_BussinessLogic.IService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ELP_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService service;
        private readonly INotificationService notificationService;

        public DepartmentController(IDepartmentService service, INotificationService notificationService)
        {
            this.service = service;
            this.notificationService = notificationService;
        }
        [Authorize]
        [HttpGet("GetDetailDepartmentById/{departmentId}")]
        public ActionResult<DetailDepartmentDTO> GetDetailDepartmentById(int departmentId)
        {
            var department = new DetailDepartmentDTO();
            try
            {
                department = service.GetDetailDepartmentById(departmentId);
                if (department == null)
                {
                    return NotFound();
                }
                return Ok(department);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize]
        [HttpGet("GetDetailDepartmentByHodId/{headOfDepartmentId}")]
        public ActionResult<DepartmentDTO> GetDetailDepartmentByHodId(int headOfDepartmentId)
        {
            var department = new DepartmentDTO();
            try
            {
                department = service.GetDetailDepartmentByHodId(headOfDepartmentId);
                return Ok(department);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize]
        [HttpGet("GetSelectDepartmentByHodId/{headOfDepartmentId}")]
        public ActionResult<SelectDepartmentDTO> GetSelectDepartmentByHodId(int headOfDepartmentId)
        {
            SelectDepartmentDTO department = new SelectDepartmentDTO();
            try
            {
                department = service.GetSelectDepartmentByHodId(headOfDepartmentId);
                return Ok(department);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize]
        [HttpGet("GetSubjectsOfDepartmentByHodId/{headOfDepartmentId}")]
        public ActionResult<SubjectGradeDTO> GetSubjectsOfDepartmentByHodId(int headOfDepartmentId)
        {
            List<SubjectGradeDTO> subjects = new List<SubjectGradeDTO>();
            try
            {
                subjects = service.GetSubjectsOfDepartmentByHodId(headOfDepartmentId);

                return Ok(subjects);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize]
        [HttpGet("GetListDepartmentBySchoolId/{schoolId}")]
        public ActionResult<List<DepartmentDTO>> GetListDepartmentBySchoolId(int schoolId)
        {
            List<DepartmentDTO> departments = new List<DepartmentDTO>();
            try
            {
                departments = service.GetListDepartmentBySchoolId(schoolId);
                if (departments == null)
                {
                    return NotFound("Not Found!!Wrong School Id");
                }
                return Ok(departments);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [Route("CreateDepartment")]
        [HttpPost]
        public ActionResult<AddDepartmentDTO> CreateDepartment(AddDepartmentDTO department)
        {
            try
            {
                if (department.HeadOfDepartmentId == 0)
                {
                    return BadRequest("Tổ trưởng trống");
                }

                if (department.SubjectNames.Count == 0)
                {
                    return BadRequest("Danh sách môn trống!");
                }

                if (service.GetDepartmentByName(department.DepartmentName) != null)
                {
                    return BadRequest("Tên tổ đã tồn tại!");
                }

                if (service.CheckHoDInOtherDepartment(department.HeadOfDepartmentId))
                {
                    return BadRequest("Giáo viên này hiện đang làm tổ trưởng ở tổ khác!");
                }

                if (service.CheckIfUserIsPrincipal(department.HeadOfDepartmentId))
                {
                    return BadRequest("Giáo viên này hiện đang làm hiệu trưởng!");
                }

                service.CreateDepartment(department);

                //Notification
                string message = "Bạn đã được phân công làm tổ trưởng tổ " + department.DepartmentName;
                notificationService.SendNotifyForUser(message, department.HeadOfDepartmentId);

                string message2 = "Bạn đã được phân vào tổ " + department.DepartmentName;
                SelectDepartmentDTO selectDepartmentDTO = service.GetSelectDepartmentByHodId(department.HeadOfDepartmentId);
                notificationService.SendNotifyForDepartment(message2, selectDepartmentDTO.Id);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            return Ok(department);
        }
        [Authorize]
        [HttpPut("UpdateDepartment/{id}")]
        public ActionResult<UpdateDepartmentDTO> UpdateDepartment(int id, UpdateDepartmentDTO department)
        {
            try
            {
                if (service.GetDetailDepartmentById(id) == null)
                {
                    return NotFound();
                }

                if (department.HeadOfDepartmentId == 0)
                {
                    return BadRequest("Tổ trưởng trống");
                }

                if (department.SubjectNames.Count == 0)
                {
                    return BadRequest("Danh sách môn trống!");
                }

                DepartmentDTO checkDuplicate = service.GetDepartmentByName(department.DepartmentName);
                if (checkDuplicate != null && checkDuplicate.Id != id)
                {
                    return BadRequest("Tên tổ đã tồn tại!");
                }

                if (service.CheckHoDInOtherDepartment(department.HeadOfDepartmentId, department.Id))
                {
                    return BadRequest("Giáo viên này hiện đang làm tổ trưởng ở tổ khác!");
                }

                if (service.CheckIfUserIsPrincipal(department.HeadOfDepartmentId))
                {
                    return BadRequest("Giáo viên này hiện đang làm hiệu trưởng!");
                }

                service.UpdateDepartment(department);

                //Notification
                string message = "Bạn đã được phân công làm tổ trưởng tổ " + department.DepartmentName;
                notificationService.SendNotifyForUser(message, department.HeadOfDepartmentId);

                return Ok(department);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize]
        [HttpPut("AssignTeacherToDepartment/{teacherId}/{departmentId}")]
        public IActionResult AssignTeacherToDepartment(int teacherId, int departmentId)
        {
            try
            {
                service.AssignTeacherToDepartment(teacherId, departmentId);
                return Ok("Assign Successfull");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize]
        [HttpDelete("DeleteDepartment/{id}")]
        public ActionResult<DepartmentDTO> DeleteDepartment(int id)
        {
            try
            {
                DetailDepartmentDTO department = service.GetDetailDepartmentById(id);
                string message = "Tổ " + department.DepartmentName + "đã bị xóa";
                notificationService.SendNotifyForDepartment(message, department.Id);
                service.DeleteDepartment(id);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            return Ok();
        }
    }
}