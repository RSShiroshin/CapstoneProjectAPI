using ELP_BussinessLogic.DTOs.SubjectDTOs;
using ELP_BussinessLogic.IService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ELP_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OverallSubjectController : ControllerBase
    {
        private readonly ISubjectOverall _subjectOverall;

        public OverallSubjectController(ISubjectOverall subjectOverall)
        {
            _subjectOverall = subjectOverall;
        }
        [Authorize]
        [HttpGet("GetSubjectOverall/{level}/{isCompulsory}")]
        public IActionResult GetAllSubjectsBySchoolId(int level, int isCompulsory)
        {
            try
            {
                switch (isCompulsory)
                {
                    case 0: return Ok(_subjectOverall.GetAllSubjectByLevel(level).OrderBy(o => o.SubjectName).ToList());
                    case 1: return Ok(_subjectOverall.GetComplusorySubjectByLevel(level).OrderBy(o => o.SubjectName).ToList());
                    case 2: return Ok(_subjectOverall.GetNonComplusorySubjectByLevel(level).OrderBy(o => o.SubjectName).ToList());
                    default: return BadRequest("Invalid Input");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize]
        [HttpPost("AddSubjectOverall")]
        public IActionResult AddSubjectsOverall(SubjectOverallDTO subject)
        {
            try
            {
                if (subject.Grade > 12 && subject.Grade < 1)
                {
                    return BadRequest("Grade out of range");
                }
                if (subject.SubjectName == default)
                {
                    return BadRequest("Subject Name invalid");
                }
                subject.SubjectName = subject.SubjectName.Trim();
                _subjectOverall.AddSubjectOverall(subject);
                return Ok("Add Successfull!");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize]
        [HttpPost("AddListSubjectOverall")]
        public IActionResult AddListSubjectOverall(List<SubjectOverallDTO> subject)
        {
            try
            {
                _subjectOverall.AddSubjectOverall(subject);
                return Ok("Add Successfull!");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize]
        [HttpDelete("DeleteSubjectOverall")]
        public IActionResult DeleteSubjectOverall(int subject)
        {
            try
            {
                _subjectOverall.DeleteSubjectOverall(subject);
                return Ok("Delete Successfull!");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}