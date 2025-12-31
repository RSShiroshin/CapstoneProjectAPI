using AutoMapper;
using ELP_BussinessLogic.DTOs.RoleDTOs;
using ELP_BussinessLogic.IService;
using ELP_DataAccess.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ELP_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserRoleController : ControllerBase
    {
        private readonly IUserRoleService _service;
        private readonly INotificationService notificationService;
        private readonly IMapper _mapper;

        public UserRoleController(IUserRoleService service, INotificationService notificationService, IMapper mapper)
        {
            _service = service;
            this.notificationService = notificationService;
            _mapper = mapper;
        }

        [Authorize]
        [HttpPost("AddRoleForPrincipal")]
        public IActionResult AddRoleForPrincipal(AddRoleForPrincipalDTO s)
        {
            UserRole u = _mapper.Map<UserRole>(s);
            _service.AddRoleForPrincipal(u);
            return NoContent();
        }
    }
}