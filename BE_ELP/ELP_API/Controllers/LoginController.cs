using ELP_BussinessLogic.DTOs.RoleDTOs;
using ELP_BussinessLogic.DTOs.UserDTOs;
using ELP_BussinessLogic.IService;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ELP_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly IUserService service;
        private IConfiguration _configJWT, _configGoogle, _configCrypt;

        public class Login
        {
            public string email { get; set; } = null!;
            public string password { get; set; } = null!;
        }
        public class GoogleUserToken
        {
            public string token { get; set; } = null!;
        }

        public class RefreshToken
        {
            public string token { get; set; } = null!;
        }
        public LoginController(IUserService service)
        {
            this.service = service;
            _configJWT = new ConfigurationBuilder()
                .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "Config"))
                .AddJsonFile("JWTConfig.json")
                .Build();
            _configGoogle = new ConfigurationBuilder()
                .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "Config"))
                .AddJsonFile("client_secret_654099406675-posg3antbgrkq172osrobie69tlba67f.apps.googleusercontent.com.json")
                .Build();
            _configCrypt = new ConfigurationBuilder()
                .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "Config"))
                .AddJsonFile("secret_key.json")
                .Build();
        }
        [AllowAnonymous]
        [HttpPost("Login")]
        public ActionResult<UserLoginDTO> GetUserLogin(Login login)
        {
            try
            {
                var User = service.GetUserLogin(login.email, login.password);
                if (User == null)
                {
                    return NotFound();
                }
                var tokenString = GenerateJSONWebToken(User);

                return Ok(new
                {
                    token = tokenString,
                    userId = User.Id,
                    userRole = User.Roles.Select(r => r.Id).ToList(),
                    schoolId = User.SchoolId,
                    schoolLevel = User.SchoolLevel,
                    refreshToken = User.RefreshToken
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        private string GenerateJSONWebToken(UserLoginDTO user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configJWT["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            var claims = new List<Claim>() {
                new Claim(JwtRegisteredClaimNames.Sub,user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email,user.Email),
                new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString()),
            };

            List<RoleDTO> role = new List<RoleDTO>
            {
                new RoleDTO
                {
                    Id = 1,
                    RoleName = "Principal"
                },
                new RoleDTO
                {
                    Id = 2,
                    RoleName = "HeadOfDepartment"
                },
                new RoleDTO
                {
                    Id = 3,
                    RoleName = "Teacher"
                },
                new RoleDTO
                {
                    Id = 4,
                    RoleName = "Administrator"
                },
            };
            foreach (var item in user.Roles)
            {
                var r = role.FirstOrDefault(x => x.Id == item.Id);
                if (r != null)
                {
                    claims.Add(new Claim(r.RoleName, r.Id.ToString()));
                }
            }

            var token = new JwtSecurityToken(_configJWT["Jwt:Issuer"],
                 _configJWT["Jwt:Audience"],
                 claims,
                 expires: DateTime.Now.AddMinutes(60),
                 signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        [AllowAnonymous]
        [HttpPost("RegenerateToken")]
        public ActionResult<UserLoginDTO> RegenerateToken(RefreshToken refreshToken)
        {
            try
            {
                var User = service.GetUserLogin(refreshToken.token, false);
                if (User == null)
                {
                    return NotFound();
                }
                var tokenString = GenerateJSONWebToken(User);

                return Ok(new
                {
                    token = tokenString,
                    userId = User.Id,
                    userRole = User.Roles.Select(r => r.Id).ToList(),
                    schoolId = User.SchoolId,
                    schoolLevel = User.SchoolLevel,
                    refreshToken = User.RefreshToken
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetClientId")]
        public string GetGoogleClientId()
        {
            return _configGoogle["web:client_id"];
        }
        [AllowAnonymous]
        [HttpPost("GoogleLogin")]
        public IActionResult GoogleLogin(GoogleUserToken googleUserToken)
        {
            try
            {
                var handler = new JwtSecurityTokenHandler();
                var jsonToken = handler.ReadJwtToken(googleUserToken.token);
                // Đọc các claim khác từ token
                string email = "";
                foreach (var claim in jsonToken.Claims)
                {
                    if (claim.Type.Equals("email"))
                    {
                        email = claim.Value;
                    }
                }
                if (email.Equals(""))
                {
                    return BadRequest("Dont have email");
                }
                else
                {
                    var User = service.GetUserLogin(email, true);
                    if (User == null)
                    {
                        return NotFound("User doesn't exist!");
                    }
                    var tokenString = GenerateJSONWebToken(User);

                    return Ok(new
                    {
                        token = tokenString,
                        userId = User.Id,
                        userRole = User.Roles.Select(r => r.Id).ToList(),
                        schoolId = User.SchoolId,
                        schoolLevel = User.SchoolLevel,
                        refreshToken = User.RefreshToken
                    });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("Logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            try
            {
                await HttpContext.SignOutAsync();
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("test")]
        [Authorize]
        public ActionResult<IEnumerable<string>> Get()
        {
            return new string[] { "value1", "value2", "value3", "value4", "value5" };
        }
    }
}