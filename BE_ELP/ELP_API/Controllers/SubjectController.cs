using AutoMapper;
using ELP_BussinessLogic.DTOs.SubjectDTOs;
using ELP_BussinessLogic.IService;
using ELP_DataAccess.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ELP_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubjectController : ControllerBase
    {
        private readonly ISubjectService _service;
        private readonly INotificationService notificationService;
        private readonly IMapper _mapper;

        public SubjectController(ISubjectService service, INotificationService notificationService, IMapper mapper)
        {
            _service = service;
            this.notificationService = notificationService;
            _mapper = mapper;
        }

        [Authorize]
        [HttpGet("GetSubjectById/{id}")]
        public IActionResult GetSubjectById(int id)
        {
            Subject p = _service.GetSubjectById(id);
            if (p == null)
                return NotFound();
            var result = _mapper.Map<SubjectOfTeacherDTO>(p);
            return Ok(result);
        }

        [Authorize]
        [HttpGet("GetAllSubjectsBySchoolId/{id}")]
        public IActionResult GetAllSubjectsBySchoolId(int id)
        {
            List<Subject> p = _service.GetAllSubjectOfSchool(id).OrderBy(o => o.SubjectName).ToList();
            if (p == null)
                return NotFound();
            var result = _mapper.Map<List<ViewListSubjectDTO>>(p);
            return Ok(result);
        }

        [Authorize]
        [HttpGet("GetSubjectsOfSchoolToSelect/{schoolId}")]
        public ActionResult<SubjectOfTeacherDTO> GetSubjectsOfSchoolToSelect(int schoolId)
        {
            List<SubjectOfTeacherDTO> listSubject = new List<SubjectOfTeacherDTO>();
            try
            {
                listSubject = _service.GetSubjectsOfSchoolToSelect(schoolId).OrderBy(o => o.SubjectName).ToList();
                if (listSubject == null)
                {
                    return NotFound();
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            return Ok(listSubject);
        }

        [Authorize]
        [HttpGet("GetSubjectsNotInSchool/{schoolId}")]
        public ActionResult<SelectSubjectDTO> GetSubjectsNotInSchool(int schoolId)
        {
            List<SelectSubjectDTO> listSubject;
            try
            {
                listSubject = _service.GetSubjectsNotInSchool(schoolId).OrderBy(o => o.SubjectName).ToList();
                if (listSubject == null)
                {
                    return NotFound();
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            return Ok(listSubject);
        }

        [Authorize]
        [HttpDelete("DeleteSubject/{id}")]
        public IActionResult DeleteSubject(int id)
        {
            var subject = _service.GetSubjectById(id);
            if (subject == null)
                return NotFound();
            _service.DisableSubject(subject);
            return Ok();
        }

        [Authorize]
        [HttpDelete("DeleteSubjectByName/{schoolId}/{name}")]
        public IActionResult DeleteSubjectByName(int schoolId, string name)
        {
            _service.DeleteSubjectByName(schoolId, name);
            return Ok();
        }

        //[HttpPost("AddSubject")]
        //public IActionResult AddSubject(AddSubjectDTO a)
        //{
        //    Subject p = _mapper.Map<Subject>(a);
        //    _service.AddSubject(p);
        //    return NoContent();
        //}
        [Authorize]
        [HttpPost("AddListSubject/{schoolId}")]
        public IActionResult AddListSubject(int schoolId, List<string> subjectName)
        {
            //List<Subject> existingSubjects = _service.GetAllSubjectOfSchool(schoolId);
            //var subjectsToAdd = subjectName
            //            .Where(name => !existingSubjects.Any(s => s.SubjectName.Trim().ToLower() == name.Trim().ToLower()))
            //            .ToList();
            //if (subjectsToAdd.Count() < subjectName.Count())
            //{
            //    return BadRequest("Subject already exists for this school.");
            //}
            _service.SaveListSubjectOfSchool(schoolId, subjectName);
            return NoContent();
        }

        [Authorize]
        [HttpGet("GetAllGradeBySchoolId/{id}")]
        public IActionResult GetAllGradeBySchoolId(int id)
        {
            List<Subject> grades = _service.GetAllGradeOfSchool(id);
            if (grades == null)
                return NotFound();
            var result = _mapper.Map<List<ViewListGradeDTO>>(grades);
            return Ok(result);
        }

        [Authorize]
        [HttpGet("TeacherGetListSubject/{schoolId}/{userId}")]
        public IActionResult TeacherGetListSubject(int schoolId, int userId)
        {
            List<Subject> subs = _service.TeacherGetSubject(schoolId, userId);
            if (subs == null)
                return NotFound();
            var result = _mapper.Map<List<ViewListSubjectDTO>>(subs);
            return Ok(result);
        }

        [Authorize]
        [HttpGet("TeacherGetListGradeOfSubject/{schoolId}/{userId}/{subjectName}")]
        public IActionResult TeacherGetListGradeOfSubject(int schoolId, int userId, string subjectName)
        {
            List<SubjectTeacherDetail> subs = _service.TeacherGetListGradeOfSubject(schoolId, userId, subjectName);
            if (subs == null)
                return NotFound();
            var result = _mapper.Map<List<ViewSubjectsDTO>>(subs);
            return Ok(result);
        }

        [Authorize]
        [HttpGet("GetListSubjectByGrade/{grade}/{schoolId}")]
        public IActionResult GetListSubjectByGrade(int grade, int schoolId)
        {
            List<Subject> p = new List<Subject>();
            p = _service.GetListSubjectByGrade(grade, schoolId);
            if (p == null)
                return NotFound();
            var listSubjects = _mapper.Map<List<SelectSubjectDTO>>(p);

            var result = new GetSubjectByGradeNameDTO
            {
                GradeName = grade,
                Subjects = listSubjects
            };
            return Ok(result);
        }
    }
}