using ELP_BussinessLogic.DTOs.PlanDTOs;
using ELP_BussinessLogic.IService;
using ELP_BussinessLogic.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ELP_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlanController : ControllerBase
    {
        private readonly IGCSService _storageService;
        private ILessonPlanService _lessonPlanService;
        private IDepartmentPlanService _departmentPlanService;
        private ISubjectPlanService _subjectPlanService;
        private readonly INotificationService _notificationService;

        public class ResponsePlan
        {
            public int Id { get; set; }
            public string Name { get; set; } = null!;
            public int Status { get; set; }

            public string? Comment { get; set; }
            public DateTime CreateAt { get; set; }
            public int UserId { get; set; }

            public string FileExtension { get; set; } = null!;
        }

        public class ResponseLesson : ResponsePlan
        {
            public string? StaticSiteUrl { get; set; }
            public int? LessonId { get; set; }
        }

        public class ResponseSubject : ResponsePlan
        {
            public int? SubjectId { get; set; }
        }

        public class ResponseDepartment : ResponsePlan
        {
            public int? DepartmentId { get; set; }
        }

        public class ResponseDepartmentSubject : ResponsePlan
        {
            public int? SubjectId { get; set; }
            public int? DepartmentId { get; set; }
        }

        public class UpdatePlanRequest
        {
            public int PlanId { get; set; }
            public int TypeId { get; set; }
            public Status Status { get; set; }
            public string? Comment { get; set; }
        }

        public class SamplePlan
        {
            public string Name { get; set; } = null!;
            public string URL { get; set; } = null!;
        }

        public PlanController(IGCSService storageService, ILessonPlanService lessonPlanService
            , IDepartmentPlanService departmentPlanService, ISubjectPlanService subjectPlanService
            , INotificationService notificationService)
        {
            _storageService = storageService;
            _lessonPlanService = lessonPlanService;
            _departmentPlanService = departmentPlanService;
            _subjectPlanService = subjectPlanService;
            _notificationService = notificationService;
        }

        [Authorize]
        [HttpPost("UploadZipLessonPlanFile/{UserId}/{LessonId}")]
        [RequestSizeLimit(500 * 1024 * 1024)]
        public async Task<IActionResult> UploadZipLessonPlanFile(IFormFile file, int UserId, int LessonId)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest("Invalid file");
                }
                LessonPlanDTO lessonPlan = new LessonPlanDTO
                {
                    UserId = UserId,
                    Name = file.FileName,
                    SavedName = Util.GenerateSaveFileName(UserId, (int)LessonId, 17),
                    FileExtension = Path.GetExtension(file.FileName),
                    CreateAt = DateTime.Now.ToLocalTime(),
                    UpdateAt = DateTime.Now.ToLocalTime(),
                    Status = (int)Status.Pending,
                    LessonId = LessonId
                };
                using (MemoryStream ms = new MemoryStream())
                {
                    file.CopyTo(ms);
                    ms.Position = 0;
                    lessonPlan.FileUrl = await _storageService.UploadUnZipFolderToGcs(ms, lessonPlan.SavedName);
                }
                _lessonPlanService.SaveLessonPlan(lessonPlan);
                return Ok("Upload Successfull");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPost("UploadPlanFile/{UserId}/{UnitId}/{TypeId}")]
        [HttpPost("UploadPlanFile/{UserId}/{UnitId}/{SubjectId}/{TypeId}")]
        [RequestSizeLimit(500 * 1024 * 1024)]
        public async Task<IActionResult> UploadPlanFile(IFormFile file, int UserId, int UnitId, int SubjectId, int TypeId)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest("Invalid file");
                }

                PlanDTO tmp = new PlanDTO();

                if (TypeId == 1 && SubjectId != 0)
                {
                    tmp = _departmentPlanService.GetDepartmentSubjectPlan(UnitId, SubjectId);
                    if (tmp != null)
                    {
                        tmp.UpdateAt = DateTime.Now.ToLocalTime();
                        tmp.Name = file.FileName;
                        tmp.FileUrl = await UploadFile(file, tmp.SavedName + tmp.FileExtension, TypeId);
                        tmp.Status = (int)Status.Pending;
                        tmp.Comment = string.Empty;
                        _departmentPlanService.UpdateDepartmentSubjectPlan((DepartmentSubjectPlanDTO)tmp);

                        return Ok("Upload Successfull");
                    }
                    else
                    {
                        tmp = new DepartmentSubjectPlanDTO
                        {
                            UserId = UserId,
                            Name = file.FileName,
                            SavedName = Util.GenerateSaveFileName(UserId, UnitId, SubjectId, TypeId),
                            FileExtension = Path.GetExtension(file.FileName),
                            CreateAt = DateTime.Now.ToLocalTime(),
                            UpdateAt = DateTime.Now.ToLocalTime(),
                            Status = (int)Status.Pending,
                            DepartmentId = UnitId,
                            SubjectId = SubjectId,
                        };
                    }
                }
                else if (TypeId == 2)
                {
                    tmp = _departmentPlanService.GetDepartmentPlanByDepartmentId(UnitId);
                    if (tmp != null)
                    {
                        tmp.UpdateAt = DateTime.Now.ToLocalTime();
                        tmp.Name = file.FileName;
                        tmp.Status = (int)Status.Pending;
                        tmp.Comment = string.Empty;
                        tmp.FileUrl = await UploadFile(file, tmp.SavedName + tmp.FileExtension, TypeId);
                        _departmentPlanService.UpdateDepartmentPlan((DepartmentPlanDTO)tmp);
                        return Ok("Upload Successfull");
                    }
                    else
                    {
                        tmp = new DepartmentPlanDTO
                        {
                            UserId = UserId,
                            Name = file.FileName,
                            SavedName = Util.GenerateSaveFileName(UserId, UnitId, TypeId),
                            FileExtension = Path.GetExtension(file.FileName),
                            CreateAt = DateTime.Now.ToLocalTime(),
                            UpdateAt = DateTime.Now.ToLocalTime(),
                            Status = (int)Status.Pending,
                            DepartmentId = UnitId,
                        };
                    }
                }
                else if (TypeId == 3)
                {
                    tmp = _subjectPlanService.GetSubjectPlanByUserIdAndSubjectId(UserId, UnitId);
                    if (tmp != null)
                    {
                        tmp.UpdateAt = DateTime.Now.ToLocalTime();
                        tmp.Name = file.FileName;
                        tmp.Status = (int)Status.Pending;
                        tmp.Comment = string.Empty;
                        tmp.FileUrl = await UploadFile(file, tmp.SavedName + tmp.FileExtension, TypeId);
                        _subjectPlanService.UpdateSubjectPlan((SubjectPlanDTO)tmp);
                        return Ok("Upload Successfull");
                    }
                    else
                    {
                        tmp = new SubjectPlanDTO
                        {
                            UserId = UserId,
                            Name = file.FileName,
                            SavedName = Util.GenerateSaveFileName(UserId, UnitId, TypeId),
                            FileExtension = Path.GetExtension(file.FileName),
                            CreateAt = DateTime.Now.ToLocalTime(),
                            UpdateAt = DateTime.Now.ToLocalTime(),
                            Status = (int)Status.Pending,
                            SubjectId = UnitId,
                        };
                    }
                }
                else if (TypeId == 4)
                {
                    var list = _lessonPlanService.GetLessonPlanByUserIdAndLessonId(UserId, UnitId);
                    tmp = list.FirstOrDefault(x => !x.FileExtension.Equals(".zip"));
                    if (tmp != null)
                    {
                        tmp.UpdateAt = DateTime.Now.ToLocalTime();
                        tmp.Name = file.FileName;
                        tmp.Status = (int)Status.Pending;
                        tmp.Comment = string.Empty;
                        tmp.FileUrl = await UploadFile(file, tmp.SavedName + tmp.FileExtension, TypeId);
                        _lessonPlanService.UpdateLessonPlan((LessonPlanDTO)tmp);
                        return Ok("Upload Successfull");
                    }
                    else
                    {
                        tmp = new LessonPlanDTO
                        {
                            UserId = UserId,
                            Name = file.FileName,
                            SavedName = Util.GenerateSaveFileName(UserId, UnitId, TypeId),
                            FileExtension = Path.GetExtension(file.FileName),
                            CreateAt = DateTime.Now.ToLocalTime(),
                            UpdateAt = DateTime.Now.ToLocalTime(),
                            Status = (int)Status.Pending,
                            LessonId = UnitId,
                        };
                    }
                }
                else
                {
                    return BadRequest("TypeId Invalid!!");
                }
                tmp.FileUrl = await UploadFile(file, tmp.SavedName + tmp.FileExtension, TypeId);
                SavePlan(TypeId, SubjectId, tmp);
                return Ok("Upload Successfull");
            }
            catch (Exception ex)
            {
                return BadRequest("Upload Failed!!" + ex.Message);
            }
        }

        private async Task<string> UploadFile(IFormFile file, string fileName, int TypeId)
        {
            try
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    file.CopyTo(ms);
                    ms.Position = 0;
                    return await _storageService.UploadFileAsync(ms, file.ContentType, fileName, TypeId);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void SavePlan(int TypeId, int SubjectId, PlanDTO plan)
        {
            if (TypeId == 1 && SubjectId != 0)
            {
                _departmentPlanService.SaveDepartmentSubjectPlan((DepartmentSubjectPlanDTO)plan);
            }
            else if (TypeId == 2)
            {
                _departmentPlanService.SaveDepartmentPlan((DepartmentPlanDTO)plan);
            }
            else if (TypeId == 3)
            {
                _subjectPlanService.SaveSubjectPlan((SubjectPlanDTO)plan);
            }
            else if (TypeId == 4)
            {
                _lessonPlanService.SaveLessonPlan((LessonPlanDTO)plan);
            }
            else
            {
                throw new Exception("Invalid TypeId");
            }
        }

        //GetPlan
        [Authorize]
        [HttpGet("GetLessonPlan/{userId}/{lessonId}")]
        public IActionResult GetLessonPlan(int userId, int lessonId)
        {
            try
            {
                var tmp = _lessonPlanService.GetLessonPlanByUserIdAndLessonId(userId, lessonId);
                if (!tmp.Any())
                {
                    return NotFound();
                }
                List<ResponseLesson> list = new List<ResponseLesson>();
                foreach (var item in tmp)
                {
                    var lessonPlan = new ResponseLesson
                    {
                        Id = item.Id,
                        LessonId = item.LessonId,
                        Name = item.Name,
                        FileExtension = item.FileExtension,
                        Status = item.Status,
                        Comment = item.Comment,
                        UserId = item.UserId,
                        CreateAt = item.CreateAt,
                    };
                    if (item.FileExtension.Equals(".zip"))
                    {
                        lessonPlan.StaticSiteUrl = _storageService.GetFilePublicURLInFolder(item.SavedName + "/");
                    }
                    list.Add(lessonPlan);
                }
                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpGet("GetSubjectPlan/{userId}/{subjectId}")]
        public IActionResult GetSubjectPlan(int userId, int subjectId)
        {
            try
            {
                var tmp = _subjectPlanService.GetSubjectPlanByUserIdAndSubjectId(userId, subjectId);
                if (tmp == null)
                {
                    return NotFound();
                }
                var subjectPlan = new ResponseSubject
                {
                    Id = tmp.Id,
                    Name = tmp.Name,
                    FileExtension = tmp.FileExtension,
                    Status = tmp.Status,
                    Comment = tmp.Comment,
                    UserId = tmp.UserId,
                    SubjectId = tmp.SubjectId,
                    CreateAt = tmp.CreateAt
                };
                return Ok(new List<ResponseSubject>
                {
                    subjectPlan
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpGet("GetDepartmentPlan/{departmentId}")]
        public IActionResult GetDepartmentPlan(int departmentId)
        {
            try
            {
                var tmp = _departmentPlanService.GetDepartmentPlanByDepartmentId(departmentId);
                if (tmp == null)
                {
                    return NotFound();
                }
                var subjectPlan = new ResponseDepartment
                {
                    Id = tmp.Id,
                    Name = tmp.Name,
                    FileExtension = tmp.FileExtension,
                    Status = tmp.Status,
                    Comment = tmp.Comment,
                    UserId = tmp.UserId,
                    DepartmentId = tmp.DepartmentId,
                    CreateAt = tmp.CreateAt
                };
                return Ok(subjectPlan);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpGet("GetDepartmentSubjectPlan/{departmentId}/{subjectId}")]
        public IActionResult GetDepartmentSubjectPlan(int departmentId, int subjectId)
        {
            try
            {
                var tmp = _departmentPlanService.GetDepartmentSubjectPlan(departmentId, subjectId);
                if (tmp == null)
                {
                    return NotFound();
                }
                var subjectPlan = new ResponseDepartmentSubject
                {
                    Id = tmp.Id,
                    Name = tmp.Name,
                    FileExtension = tmp.FileExtension,
                    Status = tmp.Status,
                    Comment = tmp.Comment,
                    UserId = tmp.UserId,
                    DepartmentId = tmp.DepartmentId,
                    SubjectId = tmp.SubjectId,
                    CreateAt = tmp.CreateAt
                };
                return Ok(subjectPlan);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        //GetPlanWithStatus
        [Authorize]
        [HttpGet("GetSubjectPlanWithStatus/{userId}/{subjectId}/{status}")]
        public IActionResult GetSubjectPlanWithStatus(int userId, int subjectId, Status status)
        {
            try
            {
                var tmp = _subjectPlanService.GetSubjectPlanByUserIdAndSubjectId(userId, subjectId, status);
                if (tmp == null)
                {
                    return Ok(new
                    {
                    });
                }
                var subjectPlan = new ResponseSubject
                {
                    Id = tmp.Id,
                    Name = tmp.Name,
                    FileExtension = tmp.FileExtension,
                    Status = tmp.Status,
                    Comment = tmp.Comment,
                    UserId = tmp.UserId,
                    SubjectId = tmp.SubjectId,
                    CreateAt = tmp.CreateAt
                };
                return Ok(subjectPlan);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpGet("GetDepartmentPlanWithStatus/{departmentId}/{status}")]
        public IActionResult GetDepartmentPlanWithStatus(int departmentId, Status status)
        {
            try
            {
                var tmp = _departmentPlanService.GetDepartmentPlanByDepartmentId(departmentId, status);
                if (tmp == null)
                {
                    return Ok(new
                    {
                    });
                }
                var plan = new ResponseDepartment
                {
                    Id = tmp.Id,
                    Name = tmp.Name,
                    FileExtension = tmp.FileExtension,
                    Status = tmp.Status,
                    Comment = tmp.Comment,
                    UserId = tmp.UserId,
                    DepartmentId = tmp.DepartmentId,
                    CreateAt = tmp.CreateAt
                };
                return Ok(plan);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpGet("GetDepartmentSubjectPlanWithStatus/{departmentId}/{subjectId}/{status}")]
        public IActionResult GetDepartmentSubjectPlanWithStatus(int departmentId, int subjectId, Status status)
        {
            try
            {
                var tmp = _departmentPlanService.GetDepartmentSubjectPlan(departmentId, subjectId, status);
                if (tmp == null)
                {
                    return Ok(new
                    {
                    });
                }
                var plan = new ResponseDepartmentSubject
                {
                    Id = tmp.Id,
                    Name = tmp.Name,
                    FileExtension = tmp.FileExtension,
                    Status = tmp.Status,
                    Comment = tmp.Comment,
                    UserId = tmp.UserId,
                    DepartmentId = tmp.DepartmentId,
                    SubjectId = tmp.SubjectId,
                    CreateAt = tmp.CreateAt
                };
                return Ok(plan);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpGet("GetLessonPlanWithStatus/{userId}/{lessonId}/{status}")]
        public IActionResult GetLessonPlanWithStatus(int userId, int lessonId, Status status)
        {
            try
            {
                var tmp = _lessonPlanService.GetLessonPlanByUserIdAndLessonId(userId, lessonId, status);
                if (!tmp.Any())
                {
                    return Ok(tmp);
                }
                List<ResponseLesson> list = new List<ResponseLesson>();
                foreach (var item in tmp)
                {
                    var lessonPlan = new ResponseLesson
                    {
                        Id = item.Id,
                        LessonId = item.LessonId,
                        Name = item.Name,
                        FileExtension = item.FileExtension,
                        Status = item.Status,
                        Comment = item.Comment,
                        UserId = item.UserId,
                        CreateAt = item.CreateAt
                    };
                    if (item.FileExtension.Equals(".zip"))
                    {
                        lessonPlan.StaticSiteUrl = _storageService.GetFilePublicURLInFolder(item.SavedName + "/");
                    }
                    list.Add(lessonPlan);
                }
                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        //GetAll
        [Authorize]
        [HttpGet("GetAllDepartmentPlan/{schoolId}/{status}")]
        public IActionResult GetAllDepartmentPlan(int schoolId, Status status)
        {
            try
            {
                var tmp = _departmentPlanService.GetAllDepartmentPlanByPlanId(schoolId, status);
                if (tmp == null)
                {
                    return Ok(new
                    {
                    });
                }
                List<ResponseDepartment> list = new List<ResponseDepartment>();
                foreach (var item in tmp)
                {
                    var plan = new ResponseDepartment
                    {
                        Id = item.Id,
                        Name = item.Name,
                        FileExtension = item.FileExtension,
                        Status = item.Status,
                        Comment = item.Comment,
                        UserId = item.UserId,
                        DepartmentId = item.DepartmentId,
                        CreateAt = item.CreateAt
                    };
                    list.Add(plan);
                }

                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpGet("GetAllDepartmentSubjectPlan/{schoolId}/{status}")]
        public IActionResult GetAllDepartmentSubjectPlan(int schoolId, Status status)
        {
            try
            {
                var tmp = _departmentPlanService.GetAllDepartmentSubjectPlan(schoolId, status);
                if (tmp == null)
                {
                    return Ok(new
                    {
                    });
                }
                List<ResponseDepartmentSubject> list = new List<ResponseDepartmentSubject>();
                foreach (var item in tmp)
                {
                    var plan = new ResponseDepartmentSubject
                    {
                        Id = item.Id,
                        Name = item.Name,
                        FileExtension = item.FileExtension,
                        Status = item.Status,
                        Comment = item.Comment,
                        UserId = item.UserId,
                        DepartmentId = item.DepartmentId,
                        SubjectId = item.SubjectId,
                        CreateAt = item.CreateAt
                    };
                    list.Add(plan);
                }
                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        //GetPlanURL
        [HttpGet("GetPlanFileUrl/{planId}/{typeId}")]
        public async Task<IActionResult> GetPlanFileUrl(int planId, int typeId)
        {
            try
            {
                PlanDTO plan;
                if (typeId == 1)
                {
                    plan = _departmentPlanService.GetDepartmentSubjectPlanByPlanId(planId);
                }
                else if (typeId == 2)
                {
                    plan = _departmentPlanService.GetDepartmentPlanByPlanId(planId);
                }
                else if (typeId == 3)
                {
                    plan = _subjectPlanService.GetSubjectPlanByPlanId(planId);
                }
                else if (typeId == 4)
                {
                    plan = _lessonPlanService.GetLessonPlanByPlanId(planId);
                }
                else
                {
                    return BadRequest("TypeId invalid");
                }
                string url = await _storageService.GetSignedUrlAsync(plan.SavedName + plan.FileExtension, typeId);
                return Ok(url);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPut("UpdatePlan")]
        public IActionResult UpdatePlan(UpdatePlanRequest updatePlan)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest("Invalid object");
                }
                PlanDTO? tmp;
                if (updatePlan.TypeId == 1)
                {
                    tmp = _departmentPlanService.GetDepartmentSubjectPlanByPlanId(updatePlan.PlanId);
                    if (tmp == null)
                    {
                        return NotFound("Can't Found Department Plan");
                    }
                    tmp.Status = (int)updatePlan.Status;
                    tmp.Comment = updatePlan.Comment;
                    _departmentPlanService.UpdateDepartmentSubjectPlan((DepartmentSubjectPlanDTO)tmp);
                }
                else if (updatePlan.TypeId == 2)
                {
                    tmp = _departmentPlanService.GetDepartmentPlanByPlanId(updatePlan.PlanId);
                    if (tmp == null)
                    {
                        return NotFound("Can't Found Department Plan");
                    }
                    tmp.Status = (int)updatePlan.Status;
                    tmp.Comment = updatePlan.Comment;
                    _departmentPlanService.UpdateDepartmentPlan((DepartmentPlanDTO)tmp);
                }
                else if (updatePlan.TypeId == 3)
                {
                    tmp = _subjectPlanService.GetSubjectPlanByPlanId(updatePlan.PlanId);
                    if (tmp == null)
                    {
                        return NotFound("Can't Found Subject Plan");
                    }
                    tmp.Status = (int)updatePlan.Status;
                    tmp.Comment = updatePlan.Comment;
                    _subjectPlanService.UpdateSubjectPlan((SubjectPlanDTO)tmp);
                }
                else if (updatePlan.TypeId == 4)
                {
                    tmp = _lessonPlanService.GetLessonPlanByPlanId(updatePlan.PlanId);
                    if (tmp == null)
                    {
                        return NotFound("Can't Found Lesson Plan");
                    }
                    tmp.Status = (int)updatePlan.Status;
                    tmp.Comment = updatePlan.Comment;
                    _lessonPlanService.UpdateLessonPlan((LessonPlanDTO)tmp);
                }
                else
                {
                    return BadRequest("TypeId is not Existed!!");
                }

                return Ok("Update Successfull!!");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPut("UpdateGroupPlan")]
        public IActionResult UpdateGroupPlan(List<UpdatePlanRequest> listPlan)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest("Invalid object");
                }
                foreach (var item in listPlan)
                {
                    var tmp = _lessonPlanService.GetLessonPlanByPlanId(item.PlanId);
                    if (tmp == null)
                    {
                        return NotFound("Can't Found Lesson Plan");
                    }
                    tmp.Status = (int)item.Status;
                    tmp.Comment = item.Comment;
                    _lessonPlanService.UpdateLessonPlan(tmp);
                }
                return Ok("Update Successfull!!");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("DeletePlan/{PlanId}/{TypeId}")]
        public async Task<IActionResult> DeletePlan(int PlanId, int TypeId)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest("Invalid object");
                }
                PlanDTO? tmp;
                if (TypeId == 1)
                {
                    tmp = _departmentPlanService.GetDepartmentSubjectPlanByPlanId(PlanId);
                    if (tmp == null)
                    {
                        return NotFound("Can't Found Department Plan");
                    }
                    await _storageService.DeleteFileAsync(tmp.SavedName + tmp.FileExtension, PlanType.Department);
                    _departmentPlanService.DeleteDepartmentSubjectPlan(tmp.Id);
                }
                else if (TypeId == 2)
                {
                    tmp = _departmentPlanService.GetDepartmentPlanByPlanId(PlanId);
                    if (tmp == null)
                    {
                        return NotFound("Can't Found Department Plan");
                    }
                    await _storageService.DeleteFileAsync(tmp.SavedName + tmp.FileExtension, PlanType.Department);
                    _departmentPlanService.DeleteDepartmentPlan(tmp.Id);
                }
                else if (TypeId == 3)
                {
                    tmp = _subjectPlanService.GetSubjectPlanByPlanId(PlanId);
                    if (tmp == null)
                    {
                        return NotFound("Can't Found Subject Plan");
                    }
                    await _storageService.DeleteFileAsync(tmp.SavedName + tmp.FileExtension, PlanType.Subject);
                    _subjectPlanService.DeleteSubjectPlan(tmp.Id);
                }
                else if (TypeId == 4)
                {
                    tmp = _lessonPlanService.GetLessonPlanByPlanId(PlanId);
                    if (tmp == null)
                    {
                        return NotFound("Can't Found Lesson Plan");
                    }
                    await _storageService.DeleteFileAsync(tmp.SavedName + tmp.FileExtension, PlanType.Lesson);
                    _lessonPlanService.DeleteLessonPlan(tmp.Id);
                }
                else
                {
                    return BadRequest("TypeId is not Existed!!");
                }

                return Ok("Delete Successfull!!");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpGet("GetSample")]
        public async Task<IActionResult> GetSample()
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest("Invalid file");
                }
                List<SamplePlan> list = new List<SamplePlan>();
                foreach (var item in await _storageService.GetSignedUrlSampleAppendixAsync(60))
                {
                    list.Add(new SamplePlan
                    {
                        Name = item.Item1,
                        URL = item.Item2
                    });
                }
                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest("Upload Failed!!" + ex.Message);
            }
        }

        [Authorize]
        [HttpPost("UploadSample")]
        [RequestSizeLimit(500 * 1024 * 1024)]
        public async Task<IActionResult> UploadSample(IFormFile file)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest("Invalid file");
                }
                string url = await UploadFile(file, file.FileName, 8);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest("Upload Failed!!" + ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("DeleteSample")]
        public async Task<IActionResult> DeleteSample(string fileName)
        {
            try
            {
                await _storageService.DeleteFileAsync(fileName, PlanType.Sample);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}