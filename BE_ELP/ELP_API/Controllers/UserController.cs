using AutoMapper;
using ELP_BussinessLogic.DTOs.SchoolDTOs;
using ELP_BussinessLogic.DTOs.UserDTOs;
using ELP_BussinessLogic.IService;
using ELP_BussinessLogic.Utility;
using ELP_DataAccess.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MimeKit;
using System.IdentityModel.Tokens.Jwt;

namespace ELP_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        private readonly ISubjectService _subjectService;
        private readonly INotificationService _notificationService;
        private IConfiguration _configMail;
        public class ChangePass
        {
            public int UserId { get; set; }
            public string OldPassword { get; set; } = null!;
            public string NewPassword { get; set; } = null!;
        }

        public class AccountCon
        {
            public int UserId { get; set; }
            public string Token { get; set; } = null!;
        }

        public UserController(IUserService service, IMapper mapper, ISubjectService subjectService, INotificationService notificationService)
        {
            _userService = service;
            _mapper = mapper;
            _subjectService = subjectService;
            _configMail = new ConfigurationBuilder()
                .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "Config"))
                .AddJsonFile("MailSend.json")
                .Build();
            _notificationService = notificationService;
        }
        [Authorize]
        [HttpGet("GetTeachersOfSchoolToSelect/{schoolId}")]
        public ActionResult<SelectTeacherDTO> GetTeachersBySchoolId(int schoolId)
        {
            List<SelectTeacherDTO> listTeacher = new List<SelectTeacherDTO>();
            try
            {
                listTeacher = _userService.GetTeachersBySchoolId(schoolId);
                if (listTeacher == null)
                {
                    return NotFound();
                }
                return Ok(listTeacher);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize]
        [HttpGet("GetNotHomeRoomTeachersOfSchoolToSelect/{schoolId}")]
        public ActionResult<SelectTeacherDTO> GetNotHomeRoomTeachersOfSchoolToSelect(int schoolId)
        {
            List<SelectTeacherDTO> listTeacher = new List<SelectTeacherDTO>();
            try
            {
                listTeacher = _userService.GetNotHomeRoomTeachersOfSchoolToSelect(schoolId);
                if (listTeacher == null)
                {
                    return NotFound();
                }
                return Ok(listTeacher);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize]
        [HttpGet("GetTeachersBySubjectNameAndGrade/{schoolId}/{subjectName}/{grade}")]
        public IActionResult GetTeachersBySubjectNameAndGrade(int schoolId, string subjectName, int grade)
        {
            int subId = _subjectService.GetSubjectByNameAndGrade(subjectName, grade, schoolId);
            // get list teacher by subjectId
            List<SubjectTeacherDetail> teachers;
            teachers = _userService.GetTeachersBySubjectId(subId, schoolId);
            if (teachers == null)
                return NotFound();
            var result = _mapper.Map<List<SelectTeacherDTO>>(teachers);
            return Ok(result);
        }

        [Authorize]
        [HttpGet("GetTeachersWithSubject/{schoolId}")]
        public IActionResult GetTeachersWithSubject(int schoolId)
        {
            return Ok(_userService.GetTeacherWithSubject(schoolId));
        }
        [Authorize]
        [HttpGet("GetUserProfile/{userId}")]
        public IActionResult GetUserProfile(int userId)
        {
            try
            {
                var user = _userService.GetUserById(userId);
                if (user == null)
                {
                    return NotFound();
                }
                return Ok(new
                {
                    id = user.Id,
                    fullname = user.Fullname,
                    email = user.Email,
                    gender = user.Gender ? 1 : 0,
                    dob = user.Dob,
                    academicLevel = user.AcademicLevel,
                    phoneNumber = user.PhoneNumber,
                    createAt = user.CreateAt,
                    gmail = user.Gmail
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpGet("GetAcacdemicLevel")]
        public IActionResult GetAcademicLevel()
        {
            try
            {
                var academicLevels = new List<object>()
                {
                    new {id = 1, academicLevel = "Cao đẳng"},
                    new {id = 2, academicLevel = "Đại học"},
                    new {id = 3, academicLevel = "Thạc sĩ"},
                    new {id = 4, academicLevel = "Tiến sĩ"}
                };
                return Ok(academicLevels);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize]
        [HttpPost("AddPrincipal")]
        public IActionResult AddPrincipal(AddPrincipalDTO s)
        {
            User u = _mapper.Map<User>(s);
            int id = _userService.AddPrincipal(u);
            return NoContent();
        }

        [Authorize]
        [HttpPost("AddTeacherWithSubject/{schoolId}")]
        public IActionResult AddTeacherWithSubject(TeacherDTO teacher, int schoolId)
        {
            try
            {
                var t = _userService.AddTeacherWithSubject(teacher, schoolId);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize]
        [HttpPost("AddListTeacherWithSubject/{schoolId}")]
        public IActionResult AddTeachersWithSubject(List<TeacherDTO> teacher, int schoolId)
        {
            try
            {
                if (teacher.Count == 0)
                {
                    return BadRequest("List Empty!!!");
                }
                var list = _userService.AddTeacherWithSubject(teacher, schoolId);
                if (list.Count == 0)
                {
                    return Ok("Add Successfull");
                }
                else
                {
                    string msg = "Những Email đã tồn tại và không thể thêm vào: ";
                    list.ForEach(t =>
                    {
                        msg += t.Email + ", ";
                    });
                    return BadRequest(msg);
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize]
        [HttpPut("AccountConnnect")]
        public IActionResult AccountConnnect(AccountCon accountCon)
        {
            try
            {
                var handler = new JwtSecurityTokenHandler();
                var jsonToken = handler.ReadJwtToken(accountCon.Token);
                // Đọc các claim khác từ token
                string email = "";
                foreach (var claim in jsonToken.Claims)
                {
                    if (claim.Type.Equals("email"))
                    {
                        email = claim.Value;
                    }
                }
                _userService.ConnectGmail(accountCon.UserId, email);
                _notificationService.SendNotifyForUser($"Tài khoản của bạn đã được liên kết với tài khoản Google sau:{email}", accountCon.UserId);
                return Ok("Update Successfull");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPut("AccountDisconnnect")]
        public IActionResult AccountDisconnnect(AccountCon accountCon)
        {
            try
            {
                var handler = new JwtSecurityTokenHandler();
                var jsonToken = handler.ReadJwtToken(accountCon.Token);
                // Đọc các claim khác từ token
                string email = "";
                foreach (var claim in jsonToken.Claims)
                {
                    if (claim.Type.Equals("email"))
                    {
                        email = claim.Value;
                    }
                }
                _userService.DisconnectGmail(accountCon.UserId, email);
                _notificationService.SendNotifyForUser($"Tài khoản của bạn đã hủy liên kết với tài khoản Google sau:{email}", accountCon.UserId);
                return Ok("Update Successfull");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPut("ChangePassword")]
        public IActionResult ChangePassword(ChangePass changePass)
        {
            try
            {
                var tmp = _userService.GetUserById(changePass.UserId);
                if (tmp == null)
                {
                    throw new Exception("User not exist!");
                }
                if (!changePass.OldPassword.Equals(tmp.Password))
                {
                    throw new Exception("Old Password wrong!");
                }
                _userService.UpdateUserPassword(tmp.Id, changePass.NewPassword);
                return Ok("Update Successfull");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("ForgetPassword")]
        public async Task<IActionResult> ForgetPassword(string email)
        {
            try
            {
                var user = _userService.GetUserByEmail(email);
                if (user == null)
                {
                    throw new Exception("Email không tồn tại !!");
                }
                string newPass = Util.GenerateRandomString(8);
                _userService.UpdateUserPassword(user.Id, Util.ComputeSha256Hash(newPass));
                var msg = new MimeMessage();
                msg.Sender = new MailboxAddress(_configMail["Setting:DisplayName"], _configMail["Setting:Mail"]);
                msg.From.Add(new MailboxAddress(_configMail["Setting:DisplayName"], _configMail["Setting:Mail"]));
                msg.To.Add(new MailboxAddress(email, email));
                msg.Subject = "Thay đổi mật khẩu";

                string content = System.IO.File.ReadAllText(Path.Combine("wwwroot", "Template", "email_template.html"));
                content = content.Replace("{{Name}}", user.Fullname);
                content = content.Replace("{{Email}}", user.Email);
                content = content.Replace("{{Password}}", newPass);

                var builder = new BodyBuilder();

                builder.HtmlBody = content;
                msg.Body = builder.ToMessageBody();

                using var smtp = new MailKit.Net.Smtp.SmtpClient();
                {
                    await smtp.ConnectAsync(_configMail["Setting:Host"], int.Parse(_configMail["Setting:Port"]), MailKit.Security.SecureSocketOptions.StartTls);
                    await smtp.AuthenticateAsync(_configMail["Setting:Mail"], _configMail["Setting:Password"]);
                    await smtp.SendAsync(msg);
                    await smtp.DisconnectAsync(true);
                }
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPut("UpdateTeacher/{schoolId}")]
        public IActionResult UpdateTeacher(TeacherDTO teacher, int schoolId)
        {
            try
            {
                var tmp = _userService.GetUserById(teacher.Id);
                if (tmp == null)
                {
                    return NotFound("Teacher Not Found");
                }
                _userService.UpdateTeacher(teacher, schoolId);
                return Ok("Update Successfull");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize]
        [HttpDelete("DeleteTeacher")]
        public IActionResult DeleteTeacher(int teacherId)
        {
            try
            {
                _userService.DeleteTeacherWithSubject(teacherId);
                return Ok("Delete Successfull");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize]
        [HttpDelete("DeleteListTeacher")]
        public IActionResult DeleteListTeacher(List<int> teacherId)
        {
            try
            {
                _userService.DeleteTeacherWithSubject(teacherId);
                return Ok("Delete Successfull");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize]
        [HttpDelete("AddRoleToUser/{teacherId}")]
        public IActionResult AddRoleToUser(int teacherId)
        {
            try
            {
                _userService.AddRoleToUser(teacherId, RoleOfUser.HeadOfDepartment);
                _notificationService.SendNotifyForUser("Bạn đã được phân công làm tổ trưởng", teacherId);
                return Ok("Assign Successfull");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}