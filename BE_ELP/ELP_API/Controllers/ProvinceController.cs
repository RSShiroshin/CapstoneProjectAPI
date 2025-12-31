using AutoMapper;
using ELP_BussinessLogic.DTOs.ProvinceAndDistrictDTOs;
using ELP_BussinessLogic.IService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ELP_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProvinceController : ControllerBase
    {
        private readonly IProvinceService _service;
        private readonly IMapper _mapper;

        public ProvinceController(IProvinceService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [Authorize]
        [HttpGet("GetAllProvinces")]
        public IActionResult GetProvinces()
        {
            var p = _service.GetProvinces();
            var result = _mapper.Map<List<ListProvincesDTO>>(p);
            return Ok(result);
        }
    }
}