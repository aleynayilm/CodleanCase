using Entities.DTOs;
using Microsoft.AspNetCore.Mvc;
using Services.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IServiceManager _manager;
        public AuthController(IServiceManager manager)
        {
            _manager = manager;
        }
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto loginDto)
        {
            var token = _manager.UserService.Login(loginDto.Email, loginDto.Password);
            return Ok(new { Token = token });
        }
    }
}
