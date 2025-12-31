using AutoMapper;
using ELP_BussinessLogic.DTOs.RoleDTOs;
using ELP_BussinessLogic.DTOs.SchoolDTOs;
using ELP_BussinessLogic.DTOs.SubjectDTOs;
using ELP_BussinessLogic.IService;
using ELP_DataAccess.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ELP_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SchoolController : ControllerBase
    {
        private readonly ISchoolService _service;
        private readonly IUserService _userService;
        private readonly IUserRoleService _userRoleService;
        private readonly ISubjectService _subjectService;
        private readonly INotificationService notificationService;
        private readonly IMapper _mapper;
        private readonly IGCSService gCS;
        public SchoolController(ISchoolService service, IUserService userService, IUserRoleService userRoleService
            , ISubjectService subjectService, INotificationService notificationService, IMapper mapper, IGCSService gCS)
        {
            _service = service;
            _userService = userService;
            _userRoleService = userRoleService;
            _subjectService = subjectService;
            this.notificationService = notificationService;
            _mapper = mapper;
            this.gCS = gCS;
        }
        [Authorize]
        [HttpGet("GetAllSchools")]
        public IActionResult GetSchools()
        {
            var listSchool = _service.GetAllSchools();
            var result = _mapper.Map<List<ViewListSchoolDTO>>(listSchool);

            result = result.Select(x =>
            {
                var principal = _userService.GetPrincipal(x.Id); // Access principal for each school
                x.Fullname = principal?.Fullname; // Set Fullname only if principal exists
                return x;
            }).ToList();
            return Ok(result);
        }
        [Authorize]
        [HttpGet("GetListDeletedSchool")]
        public IActionResult GetListDeletedSchool()
        {
            var p = _service.GetListDeletedSchools();
            var result = _mapper.Map<List<ViewListSchoolDTO>>(p);

            result = result.Select(x =>
            {
                var principal = _userService.GetPrincipal(x.Id); // Access principal for each school
                x.Fullname = principal?.Fullname; // Set Fullname only if principal exists
                return x;
            }).ToList();
            return Ok(result);
        }
        [Authorize]
        [HttpGet("GetTotalSchool")]
        public IActionResult GetTotalSchool()
        {
            var totalSchool = _service.TotalSchool();
            return Ok(totalSchool);
        }
        [Authorize]
        [HttpGet("GetAllSchoolsByPaging/{page}/{pageSize}")]
        public IActionResult GetSchoolsByPaging(int page, int pageSize)
        {
            var schools = _service.GetSchoolsByPaging(page, pageSize);
            var totalRecords = _service.TotalSchool(); // Assume this method retrieves total count of schools
            var result = new SchoolPagingResult
            {
                Schools = new List<ViewListSchoolDTO>(),
                TotalRecords = totalRecords
            };

            foreach (var school in schools)
            {
                var principal = _userService.GetPrincipal(school.Id);
                var mappedSchool = _mapper.Map<ViewListSchoolDTO>(school);
                mappedSchool.Fullname = principal.Fullname;
                result.Schools.Add(mappedSchool);
            }

            return Ok(result);
        }
        [Authorize]
        [HttpGet("GetSchoolById/{id}")]
        public IActionResult GetSchoolById(int id)
        {
            School p = new School();
            p = _service.GetSchoolById(id);
            if (p == null)
                return NotFound();
            var result = _mapper.Map<DetailSchoolDTO>(p);
            result.ProvinceCode = result.ProvinceCode.Trim();
            result.DistrictCode = result.DistrictCode.Trim();
            var principal = _userService.GetPrincipal(p.Id);
            result.Fullname = principal.Fullname;
            result.Gender = principal.Gender ? "1" : "0";
            result.Email = principal.Email;
            result.PhoneNumber = principal.PhoneNumber;
            result.Dob = principal.Dob;
            result.QuantityOfTeacher = _userService.TotalTeacher(p.Id);
            result.QuantityOfSubject = _subjectService.TotalSubject(p.Id);
            result.UserId = principal.Id;
            return Ok(result);
        }
        [Authorize]
        [HttpGet("PrincipalGetSchoolById/{id}")]
        public IActionResult PrincipalGetSchoolById(int id)
        {
            School p = new School();
            p = _service.GetSchoolById(id);
            if (p == null)
                return NotFound();
            var result = _mapper.Map<PrincipalViewDetailSchool>(p);
            var principal = _userService.GetPrincipal(p.Id);
            result.PrincipalName = principal.Fullname;
            return Ok(result);
        }
        [Authorize]
        [HttpDelete("DeleteSchool/{id}")]
        public IActionResult DeleteSchool(int id)
        {
            var school = _service.GetSchoolById(id);
            if (school == null)
                return NotFound();
            _service.DisableSchool(school);
            return Ok();
        }
        [Authorize]
        [HttpPut("UnlockSchool/{id}")]
        public IActionResult UnlockSchool(int id)
        {
            var school = _service.GetSchoolById(id);
            if (school == null)
                return NotFound();
            _service.UnlockSchool(school);
            return Ok();
        }
        [Authorize]
        [HttpPost("AddSchool")]
        public IActionResult AddSchool([FromBody] AddSchoolRequest jsonData)
        {
            try
            {
                if (jsonData == null)
                {
                    return BadRequest("Data invalid!");
                }

                AddSchoolDTO schoolData = jsonData.School;
                AddPrincipalDTO principalData = jsonData.Principal;

                School school = _mapper.Map<School>(schoolData);
                User user = _mapper.Map<User>(principalData);

                int schoolId = _service.AddSchool(school);

                List<string> subjects = new List<string>();
                _subjectService.SaveListSubject(schoolId, subjects);

                user.SchoolId = schoolId;
                int userId = _userService.AddPrincipal(user);

                AddRoleForPrincipalDTO userRole = new AddRoleForPrincipalDTO(userId, 1);
                UserRole role = _mapper.Map<UserRole>(userRole);
                int userRoleId = _userRoleService.AddRoleForPrincipal(role);

                userRole = new AddRoleForPrincipalDTO(userId, 3);
                role = _mapper.Map<UserRole>(userRole);
                userRoleId = _userRoleService.AddRoleForPrincipal(role);

                return Ok(schoolId);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }
        [Authorize]
        [HttpPut("UpdateSchool")]
        public IActionResult UpdateSchool([FromBody] UpdateSchoolRequestDTO jsonData)
        {
            try
            {
                if (jsonData == null)
                {
                    return BadRequest("Data invalid!");
                }

                UpdateSchoolDTO schoolData = jsonData.School;
                UpdatePrincipalDTO principalData = jsonData.Principal;

                School school = _mapper.Map<School>(schoolData);
                User user = _mapper.Map<User>(principalData);

                int schoolId = _service.UpdateSchool(school);
                int userlId = _userService.UpdatePrincipal(user);

                return Ok(userlId);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }
        [Authorize]
        [HttpGet("SearchSchool/{page}/{pageSize}/{key}")]
        public IActionResult SearchSchool(int page, int pageSize, string key)
        {
            if (!key.Equals("noKey"))
            {
                var schools = _service.GetSchoolsByPaging(page, pageSize, key);
                var totalRecords = _service.TotalSchool(key);
                var result = new SchoolPagingResult
                {
                    Schools = new List<ViewListSchoolDTO>(),
                    TotalRecords = totalRecords
                };

                foreach (var school in schools)
                {
                    var principal = _userService.GetPrincipal(school.Id);
                    var mappedSchool = _mapper.Map<ViewListSchoolDTO>(school);
                    mappedSchool.Fullname = principal.Fullname;
                    result.Schools.Add(mappedSchool);
                }
                return Ok(result);
            }
            else
            {
                var schools = _service.GetSchoolsByPaging(page, pageSize);
                var totalRecords = _service.TotalSchool();
                var result = new SchoolPagingResult
                {
                    Schools = new List<ViewListSchoolDTO>(),
                    TotalRecords = totalRecords
                };

                foreach (var school in schools)
                {
                    var principal = _userService.GetPrincipal(school.Id);
                    var mappedSchool = _mapper.Map<ViewListSchoolDTO>(school);
                    mappedSchool.Fullname = principal.Fullname;
                    result.Schools.Add(mappedSchool);
                }
                return Ok(result);
            }
        }
        [Authorize]
        [HttpGet("GetGradeBySchoolId/{schoolId}")]
        public IActionResult GetGradeBySchoolId(int schoolId)
        {
            List<Subject> grades = new List<Subject>();
            grades = _subjectService.GetAllGradeOfSchool(schoolId);
            if (grades == null)
                return NotFound();
            var gradesResult = _mapper.Map<List<ViewListGradeDTO>>(grades);

            School p = new School();
            p = _service.GetSchoolById(schoolId);
            if (p == null)
                return NotFound();

            var result = new GetGradeBySchoolLevelDTO
            {
                SchoolLevel = p.SchoolLevel,
                Grades = gradesResult
            };

            return Ok(result);
        }

        [Authorize]
        [HttpGet("DownloadSampleFile/{schoolId}")]
        public async Task<IActionResult> DownloadSampleFile(int schoolId)
        {
            try
            {
                var tmp = _service.GetSchoolById(schoolId);
                if (tmp == null)
                {
                    return NotFound("Trường không tồn tại!!!");
                }
                string fileName;
                if (tmp.SchoolLevel == 2)
                {
                    fileName = "Mẫu-danh-sách-giáo-viên (cấp 2).xlsx";
                }
                else
                {
                    fileName = "Mẫu-danh-sách-giáo-viên (cấp 3).xlsx";
                }

                HttpClient client = new HttpClient();
                HttpResponseMessage response = await client.GetAsync(await gCS.GetSignedUrlAsync(fileName, 6));

                if (response.IsSuccessStatusCode)
                {
                    return File(await response.Content.ReadAsByteArrayAsync(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
                else
                {
                    return BadRequest();
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}