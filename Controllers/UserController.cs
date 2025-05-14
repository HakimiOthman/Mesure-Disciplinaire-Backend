using MesureDisciplinaire.Interfaces;
using Microsoft.AspNetCore.Mvc;
using MesureDisciplinaire.Entities;
using Microsoft.AspNetCore.SignalR;
using MesureDisciplinaire.Hubs;
using MesureDisciplinaire.Helpers;
using MesureDisciplinaire.Models;
using MesureDisciplinaire.Services;
using Microsoft.AspNetCore.Hosting;

namespace MesureDisciplinaire.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IAuthService _authService;
        private readonly INotificationService _notificationService;
        private readonly IHubContext<NotificationHub> _hub;
        private readonly TimerManager _timer;
        private readonly IWebHostEnvironment _env;
        public UserController(IUserService userService, IAuthService authService, INotificationService notificationService, IHubContext<NotificationHub> hub, TimerManager timer ,IWebHostEnvironment env)
        {
            _userService = userService;
            _authService = authService;
            _notificationService = notificationService;
            _hub = hub;
            _timer = timer;
            _env = env;
        }

        [HttpGet]
        public async Task<List<User>> getUsers()
        {
            return await _userService.getUsers();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<User>> getUserById(string id)
        {
            var user = await _userService.getUserById(id);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        
        }

        [HttpGet("BU")]
        public async Task<List<User>> getUsersByBU(string bu)
        {
            var users = await _userService.getUsersByBU(bu);
            return users; 
        }

        [HttpPost]
        public async Task<ActionResult<User>> CreateUser([FromForm] User user, [FromForm] IFormFile? photo  , bool send = false)
        {
            
            string password = user.Password;
            Console.Write("teeeeeeeeeeeeeeeeeeeeeeeeeeeee1");

            if (photo != null && photo.Length > 0)
            {
                var uploadsFolderPath = Path.Combine(_env.WebRootPath, "Profiles");

                Directory.CreateDirectory(uploadsFolderPath);

                var uniqueFileName = Path.GetRandomFileName();
                var fileExtension = Path.GetExtension(photo.FileName);
                var filePath = Path.Combine(uploadsFolderPath, uniqueFileName + fileExtension);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await photo.CopyToAsync(stream);
                }

                user.photo = Path.Combine("Profiles", uniqueFileName + fileExtension);

            }
            if (user.Password != null)
                user.Password = _authService.hashPassword(user.Password);
            Console.Write(user);
            var userx = await _userService.createUser(user);
            if (userx == null)
            {
                return BadRequest("User is already existed");
            }

            if (send)
            {
                sendEmail(user , password);
            }

            return Ok(new { Message = "Created Successfully" });

        }

        [HttpPost("createOrUpdate")]
        public async Task<ActionResult<User>> CreateOrUpdateUser(User user, bool send = false)
        {
            var userx = await _userService.getUserById(user.Id);


            if (userx == null)
            {
                user.Password = _authService.hashPassword(user.Password);
                await _userService.createUser(user);
                return Ok(new { Message = "Created Successfully" });
            }
            else
            {
                _userService.updateUser(userx, user);
                return Ok(new { Message = "Updated Successfully" });
            }

        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutUser(string id, [FromForm] User user, [FromForm] IFormFile? photo, bool send = false)
        {
            if( user.photo  == null )
            {
                user.photo = Path.GetRandomFileName(); 
            }
            try
            {
                if (photo != null && photo.Length > 0)
                {
                    var uploadsFolderPath = Path.Combine(_env.WebRootPath, "Profiles");

                    Directory.CreateDirectory(uploadsFolderPath);

                    var uniqueFileName = Path.GetRandomFileName();
                    var fileExtension = Path.GetExtension(photo.FileName);
                    var filePath = Path.Combine(uploadsFolderPath, uniqueFileName + fileExtension);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await photo.CopyToAsync(stream);
                    }

                    user.photo = Path.Combine("Profiles", uniqueFileName + fileExtension);

                }
                if (user.Password != null )
                    user.Password = _authService.hashPassword(user.Password);

                String response = await _userService.UpdateUser(id, user);
                if (response == "NoContent")
                {
                    return NoContent();
                }
                else if (response == "Success")
                {
                    return Ok();
                }
                return StatusCode(500, response);
            }
            catch (Exception ex )
            {
                Console.WriteLine("=============> exception " + ex.Message); 
                return BadRequest();
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(string id)
        {
            try
            {
                await _hub.Clients.All.SendAsync("RecievNotification", _notificationService.sendInternNotToAdmin());
                await _userService.DeleteUser(id);

                Console.WriteLine("=========> notification sent ");
            }
            catch (Exception e)
            {
                Console.WriteLine("==========> " + e);
                Console.WriteLine("============");
                return NotFound();
            }
            return NoContent();
        }
        [HttpDelete("removeUser/{id}")]
        public async Task<IActionResult> RemoveUser(string id)
        {
            try
            {
                await _userService.RemoveUser(id);
            }
            catch (Exception e)
            {
                return NotFound();
            }
            return NoContent();
        }
        [HttpPost("id")]
        public async Task<IActionResult> VerifyAccount(string id)
        {
            try
            {
                string email = await _userService.VerifyAccount(id);
                _notificationService.sendVerificationNotification(email);
                return Ok("Account verified successufully");
            } catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }

        }
        [HttpPut("updateAccount/{id}")]
        public async Task<IActionResult> PutUserAccount(string id, [FromBody] dynamic data )
        {

            

            try
            {
                //if (password != null || password != "")
                //    password = _authService.hashPassword(password);

                //var user = new
                //{
                //    Email = email,
                //    Password = password,
                //    AccountStatus = accountStatus,
                //    Role = role,
                //    Send = send
                //};
                String response = await _userService.UpdateUserAccount(id, data);
                if (response == "NoContent")
                {
                    return NoContent();
                }
                else if (response == "Success")
                {
                    return Ok();
                }
                return StatusCode(500, response);
            }
            catch (ArgumentException)
            {
                return BadRequest();
            }

            return Ok(data);
        }

        [HttpGet("/sendEmail")]
        public IActionResult sendEmail(User user, string password)
        {
            _notificationService.sendEmail(user, password);
            return Ok("email sended");

        }




        [HttpGet("/Notifications")]
        public async Task<IActionResult> GetNotifications(string id)
        {

            var notifications = await _userService.getNotifications(id);
            if (notifications == null)
            {
                return NotFound();
            }
            return Ok(notifications);

        }

        [HttpGet("/notify")]
        public IActionResult Notify()
        {

            //if (!_timer.IsTimerStarted)
            //    _timer.prepareTimer(() => _hub.Clients.All.SendAsync("TransferNotification", "userId", "Notification list"));

            _hub.Clients.All.SendAsync("TransferNotification", "userId", "Message de multi notification ");

            return Ok(new { Message = "Notifying" });

        }

        [HttpGet("/notifyOnAction")]
        public IActionResult notifyOnAction()
        {
            _hub.Clients.All.SendAsync("TransferNotification", "userId", "Message");

            return Ok();
        }

        [HttpPut("addAccount/{id}")]
        public async Task<IActionResult> AddAccount(string id, Account account, bool send = false)
        {
            string password = account.Password; 
            var result = await _userService.addAccount(id, account);
            if (result == "email exists")
                return Conflict(new { Message = "L'email est déja utilisé" });
            if (result == "has account")
                return Conflict(new { Message = "Cet utilisateur a déja un compte" });
            if ( result == null)
                return NotFound();

            if (send)
            {
                User user = await _userService.getUserById(id);
                sendEmail(user, password);
            }
            return Ok( new {Message = "Done"});
        }

    }

}
