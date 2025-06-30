using MesureDisciplinaire.Entities;
using MesureDisciplinaire.Helpers;
using MesureDisciplinaire.Interfaces;
using MesureDisciplinaire.Models;
using Microsoft.AspNetCore.Mvc;

namespace MesureDisciplinaire.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly INotificationService _notificationService;
        public AuthController(IAuthService authService, INotificationService notificationService)
        {
            _authService = authService;
            _notificationService = notificationService;
        }

        [HttpGet("test")]
        public ActionResult Test()
        {
            Console.WriteLine("get API ");
          
            return StatusCode(200, "Hello World ");
        }

        [HttpPost("register")]
        public async Task<IActionResult> registerAsync([FromBody] RegisterModel model)
        {
            Console.WriteLine("==============> Register : ");
            if( !ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.registration(model);
            
            if( !result.IsAuthenticated )
                return BadRequest(result.Message);

            _notificationService.sendNotificationToAdmin();
            return Ok(result);
        }
        [HttpPost("login")]
        public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.login(model);

            if (!result.IsAuthenticated)
                return BadRequest(result.Message);

            return Ok(result);
        }

    }
}
