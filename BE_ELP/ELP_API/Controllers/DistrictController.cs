using AutoMapper;
using ELP_BussinessLogic.DTOs.ProvinceAndDistrictDTOs;
using ELP_BussinessLogic.IService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ELP_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DistrictController : ControllerBase
    {
        private readonly IDistrictService _service;
        private readonly INotificationService notificationService;
        private readonly IMapper _mapper;

        public DistrictController(IDistrictService service, INotificationService notificationService, IMapper mapper)
        {
            _service = service;
            this.notificationService = notificationService;
            _mapper = mapper;
        }

        [Authorize]
        [HttpGet("GetAllDistrictsByProvinceId")]
        public IActionResult GetDistrictsByProvinceId(string provinceId)
        {
            var p = _service.GetDistrictsByProvinceId(provinceId);
            var result = _mapper.Map<List<ListDistrictByProvinceIdDTO>>(p);
            return Ok(result);
        }
    }
}