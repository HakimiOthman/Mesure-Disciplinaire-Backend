using MesureDisciplinaire.Data;
using MesureDisciplinaire.Entities;
using MesureDisciplinaire.Helpers;
using MesureDisciplinaire.Hubs;
using MesureDisciplinaire.Interfaces;
using MesureDisciplinaire.Models;
using MesureDisciplinaire.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Server.IIS;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using MesureDisciplinaire.DTOs;
using System;
using Newtonsoft.Json;
using System.Text.Json;
using System.Security.Cryptography;
using System.Data;

namespace MesureDisciplinaire.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;
        private readonly IUserService _userService;
        private readonly INotificationService _notificationService;
        private readonly IHubContext<NotificationHub> _hub;
        private readonly TimerManager _timer;
        private readonly IWebHostEnvironment _env;
        private readonly DataDbContext _dataDbContext;
        private const int keySize = 32;
        private const int iteration = 10000;
        private static readonly HashAlgorithmName _hashAlgorithm = HashAlgorithmName.SHA256;
        private const char delimiter = ';';
        private const int saltSize = 16;


        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployees()
        {

            List<Entities.Employee> result = await _employeeService.GetEmployees();
            if (result == null)
                return Ok(new { message = "No Employees Found" });

            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Employee>> getEmployeeById(string id)
        {
            var employee = await _employeeService.getEmployeeById(id);
            if (employee == null)
            {
                return NotFound();
            }
            return Ok(employee);

        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(string id)
        {
            try
            {
                //Console.WriteLine("iohoihoihoihn");
                //await _hub.Clients.All.SendAsync("RecievNotification", _notificationService.sendInternNotToAdmin());
                //Console.WriteLine("UIGIUGIUIUGUI");
                await _employeeService.DeleteEmployee(id);


                //Console.WriteLine("=========> notification sent ");
            }
            catch (Exception e)
            {
                Console.WriteLine("==========> " + e);
                Console.WriteLine("============");
                return NotFound();
            }
            return Ok(new { message = "Employee Deleted Successfully!", success = true });

        }
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEmployee(string id, [FromBody] Employee employee)
        {
            try
            {
                
                if (id != employee.Id)
                    return BadRequest("ID mismatch");
                employee.SupervisorId = employee.Supervisor.Id;
                //var employeeJson = System.Text.Json.JsonSerializer.Serialize(employee);
                //Console.WriteLine($"Full employee object: {employeeJson}");
                var response = await _employeeService.UpdateEmployee(id, employee);

                return response switch
                {
                    "No changes made" => NoContent(),
                    "Success" => Ok(new { message = "Employee updated Successfully!", success = true }),
                    _ => StatusCode(500, response)
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine("=============> exception " + ex.Message);
                return BadRequest("Invalid request format");
            }
        }


        [HttpDelete("removeEmployee/{id}")]
        public async Task<IActionResult> RemoveEmployee(string id)
        {
            try
            {
                await _employeeService.RemoveEmployee(id);
            }
            catch (Exception e)
            {
                return NotFound();
            }
            return Ok(new { message = "Employee Removed Successfully!", success = true });
        }

        [HttpGet("BU")]
        public async Task<IActionResult> GetEmployeesByBU(string bu)
        {

            List<Entities.Employee> result = await _employeeService.getEmployeesByBU(bu);
            if (result == null)
                return NotFound();

            return Ok(result);
        }
        [HttpPost]
        public async Task<ActionResult<Employee>> createEmployee([FromForm] Employee employee)
        {
            var employeex = await _employeeService.getEmployeeById(employee.Id);


            if (employeex == null)
            {
                await _employeeService.createEmployee(employee);
                return Ok(new { Message = "Created Successfully" });
            }
            else
            {
                return Ok(new { Message = "Already exists !" });
            }

        }
        //[HttpPost("addAccount")]
        //public async Task<IActionResult> AddEmployeeAccount([FromForm] User user)
        //{
        //    if (user == null)
        //    {
        //        return BadRequest("User object is null");
        //    }
        //    Console.WriteLine("ana f controller");
        //    var result = await _employeeService.addEmployeeAccount(user);

        //    if (result == "added")
        //    {
        //        return Ok(new { message = "Account added successfully" });
        //    }
        //    else if (result.Contains("already exists"))
        //    {
        //        return Conflict(new { message = result }); // 409 Conflict
        //    }
        //    else
        //    {
        //        return StatusCode(500, new { message = "Failed to add account: " + result });
        //    }
        //}
        [HttpPost("addFullEmployee")]
        public async Task<ActionResult> AddFullEmployee([FromBody] AddEmployeeWithAccountDto dto)
        {
                    Console.WriteLine("befor transtaction");
            
                try
                {
                    //                using var transaction = await _dataDbContext.Database.BeginTransactionAsync();
                    //                Console.WriteLine("after transtaction");
                    // your code
                    var employee = new Employee
                    {
                        Id = dto.employeeData.Id ?? string.Empty,
                        Cin = dto.employeeData.Cin ?? string.Empty,
                        Gender = dto.employeeData.Gender ?? string.Empty,
                        Last_Name = dto.employeeData.Last_Name ?? string.Empty,
                        First_Name = dto.employeeData.First_Name ?? string.Empty,
                        Birth_Date = dto.employeeData.Birth_Date ?? DateTime.Now,
                        Address = dto.employeeData.Address ?? string.Empty,
                        Tel = dto.employeeData.Tel ?? string.Empty,
                        Position = dto.employeeData.Position ?? string.Empty,
                        Site = dto.employeeData.Site ?? string.Empty,
                        Department = dto.employeeData.Department ?? string.Empty,
                        Business_Unit = dto.employeeData.Business_Unit ?? string.Empty,
                        Segment = dto.employeeData.Segment ?? string.Empty,
                        Local_Job_Title = dto.employeeData.Local_Job_Title ?? string.Empty,
                        Hiring_Date = dto.employeeData.Hiring_Date ?? DateTime.Now,
                        Email = dto.employeeData.WithAccount && dto.userData != null ?
                                       dto.userData.Email : dto.employeeData.Email ?? string.Empty,
                        Status = dto.employeeData.Status ?? string.Empty,
                        SupervisorId = dto.employeeData.SupervisorId ?? string.Empty,
                        WithAccount = dto.employeeData.WithAccount,
                        Deleted = false
                    };
                var user = new User
                {
                    Id = dto.employeeData.Id ?? string.Empty, // Same ID as employee
                    CIN = dto.employeeData.Cin ?? string.Empty,
                    First_Name = dto.employeeData.First_Name ?? string.Empty,
                    Last_Name = dto.employeeData.Last_Name ?? string.Empty,
                    Address = dto.employeeData.Address ?? string.Empty,
                    Email = dto.userData.Email ?? string.Empty,
                    Password = hashPassword(dto.userData.Password ?? string.Empty),
                    Hiring_Date = dto.employeeData.Hiring_Date ?? DateTime.Now,
                    Gender = dto.employeeData.Gender ?? string.Empty,
                    Tel = dto.employeeData.Tel ?? string.Empty,
                    Status = dto.employeeData.Status ?? string.Empty,
                    Position = dto.employeeData.Position ?? string.Empty,
                    Local_Job_Title = dto.employeeData.Local_Job_Title ?? string.Empty,
                    Site = dto.employeeData.Site ?? string.Empty,
                    Department = dto.employeeData.Department ?? string.Empty,
                    Business_Unit = dto.employeeData.Business_Unit ?? string.Empty,
                    Segment = dto.employeeData.Segment ?? string.Empty,
                    Account_Status = dto.userData.Account_Status ?? string.Empty,
                    SupervisorId = dto.userData.SupervisorId ?? dto.employeeData.SupervisorId ?? string.Empty,
                    Role = dto.userData.Role ?? string.Empty,
                    Deleted = false,
                    CreationDate = DateTime.Now
                };
                var createdEmployee = await _employeeService.createEmployeeAccount(employee, user); 
                // Create employee
                if (createdEmployee != null)
                {
                    return Ok(new { message = "Employee and account created successfully" });

                }



            }
            catch
                {
                    throw;
                }
                Console.WriteLine("after transtaction");
            
            return Ok();
            //        try
            //        {
            //            Console.WriteLine("DTO Received: " + System.Text.Json.JsonSerializer.Serialize(dto));
            //            Console.WriteLine("DTO ;,sfj: " +  dto.employeeData.Id);
            //            using (IDbTransaction tran = conn.BeginTransaction())
            //            {
            //                try
            //                {
            //                    // your code
            //                    tran.Commit();
            //                }
            //                catch
            //                {
            //                    tran.Rollback();
            //                    throw;
            //                }
            //            }
            //            // Add null checks
            //            if (dto == null)
            //            {
            //                return BadRequest(new { error = "DTO is null" });
            //            }

            //            if (dto.employeeData == null)
            //            {
            //                return BadRequest(new { error = "Employee data is required" });
            //            }

            //                Console.WriteLine("befor transtaction" );
            //                using var transaction = await _dataDbContext.Database.BeginTransactionAsync();
            //                Console.WriteLine("after transtaction");
            //                // Create employee entity with null checks
            //                var employee = new Employee
            //                {
            //                    Id = dto.employeeData.Id ?? string.Empty,
            //                    Cin = dto.employeeData.Cin ?? string.Empty,
            //                    Gender = dto.employeeData.Gender ?? string.Empty,
            //                    Last_Name = dto.employeeData.Last_Name ?? string.Empty,
            //                    First_Name = dto.employeeData.First_Name ?? string.Empty,
            //                    Birth_Date = dto.employeeData.Birth_Date ?? DateTime.Now,
            //                    Address = dto.employeeData.Address ?? string.Empty,
            //                    Tel = dto.employeeData.Tel ?? string.Empty,
            //                    Position = dto.employeeData.Position ?? string.Empty,
            //                    Site = dto.employeeData.Site ?? string.Empty,
            //                    Department = dto.employeeData.Department ?? string.Empty,
            //                    Business_Unit = dto.employeeData.Business_Unit ?? string.Empty,
            //                    Segment = dto.employeeData.Segment ?? string.Empty,
            //                    Local_Job_Title = dto.employeeData.Local_Job_Title ?? string.Empty,
            //                    Hiring_Date = dto.employeeData.Hiring_Date ?? DateTime.Now,
            //                    Email = dto.employeeData.WithAccount && dto.userData != null ?
            //                           dto.userData.Email : dto.employeeData.Email ?? string.Empty,
            //                    Status = dto.employeeData.Status ?? string.Empty,
            //                    SupervisorId = dto.employeeData.SupervisorId ?? string.Empty,
            //                    WithAccount = dto.employeeData.WithAccount,
            //                    Deleted = false
            //                };

            //                // Create employee
            //                var createdEmployee = await _employeeService.createEmployee(employee);
            //                //if (createdEmployee == null)
            //                //{
            //                //    await transaction.RollbackAsync();
            //                //    return BadRequest(new { error = "Failed to create employee" });
            //                //}

            //                //// Create user account if WithAccount is true
            //                //if (dto.employeeData.WithAccount && dto.userData != null)
            //                //{
            //                //    // Validate user data
            //                //    if (string.IsNullOrEmpty(dto.userData.Email) || string.IsNullOrEmpty(dto.userData.Password))
            //                //    {
            //                //        await transaction.RollbackAsync();
            //                //        return BadRequest(new { error = "Email and password are required for account creation" });
            //                //    }

            //                //    var user = new User
            //                //    {
            //                //        Id = dto.employeeData.Id ?? string.Empty, // Same ID as employee
            //                //        CIN = dto.employeeData.Cin ?? string.Empty,
            //                //        First_Name = dto.employeeData.First_Name ?? string.Empty,
            //                //        Last_Name = dto.employeeData.Last_Name ?? string.Empty,
            //                //        Address = dto.employeeData.Address ?? string.Empty,
            //                //        Email = dto.userData.Email ?? string.Empty,
            //                //        Password = hashPassword(dto.userData.Password ?? string.Empty),
            //                //        Hiring_Date = dto.employeeData.Hiring_Date ?? DateTime.Now,
            //                //        Gender = dto.employeeData.Gender ?? string.Empty,
            //                //        Tel = dto.employeeData.Tel ?? string.Empty,
            //                //        Status = dto.employeeData.Status ?? string.Empty,
            //                //        Position = dto.employeeData.Position ?? string.Empty,
            //                //        Local_Job_Title = dto.employeeData.Local_Job_Title ?? string.Empty,
            //                //        Site = dto.employeeData.Site ?? string.Empty,
            //                //        Department = dto.employeeData.Department ?? string.Empty,
            //                //        Business_Unit = dto.employeeData.Business_Unit ?? string.Empty,
            //                //        Segment = dto.employeeData.Segment ?? string.Empty,
            //                //        Account_Status = dto.userData.Account_Status ?? string.Empty,
            //                //        SupervisorId = dto.userData.SupervisorId ?? dto.employeeData.SupervisorId ?? string.Empty,
            //                //        Role = dto.userData.Role ?? string.Empty,
            //                //        Deleted = false,
            //                //        CreationDate = DateTime.Now
            //                //    };

            //                //    var createdUser = await _userService.createUser(user);
            //                //    if (createdUser == null)
            //                //    {
            //                //        await transaction.RollbackAsync();
            //                //        return BadRequest(new { error = "User account already exists or failed to create" });
            //                //    }
            //                //}

            //                // Commit transaction
            //                //await transaction.CommitAsync();
            //                return Ok(new { message = "Employee and account created successfully" });

            //        }
            //        catch (Exception ex)
            //        {
            //             //await transaction.RollbackAsync();
            //    Console.WriteLine($"Transaction error: {ex.Message}");
            //                Console.WriteLine($"Stack trace: {ex.StackTrace}");
            //                return StatusCode(500, new { error = "Transaction failed: " + ex.Message
            //});
            //            Console.WriteLine($"General error: {ex.Message}");
            //            Console.WriteLine($"Stack trace: {ex.StackTrace}");
            //            return StatusCode(500, new { error = "An error occurred: " + ex.Message });
            //        }
        }
        public string hashPassword(string password)
        {
            // create salt
            var salt = RandomNumberGenerator.GetBytes(saltSize);
            var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, iteration, _hashAlgorithm, keySize);
            return string.Join(delimiter, Convert.ToBase64String(salt), Convert.ToBase64String(hash));
        }


        //[HttpPost]
        //public async Task<IActionResult> AddArabicInfo([FromBody] UserAr userAr)
        //{
        //    if (userAr is null )
        //        return BadRequest("object is empty or null ");

        //    await _employeeService.AddUserArs(userAr);
        //    return Ok("Done");
        //}


        //[HttpGet("getArInfotest")]
        //public async Task<IActionResult> GetEmployeesArInfo(string userId)
        //{

        //    UserAr result = await _employeeService.GetUserArs(userId);
        //    if (result == null)
        //        return NotFound();

        //    return Ok(result);
        //}

        //[HttpGet("getArInfo")]
        //public async Task<IActionResult> GetDocumentParams(int sanctionId)
        //{
        //    var result = await _employeeService.GetDocumentParams(sanctionId);

        //    if (result == null)
        //    {
        //        return NotFound();
        //    }

        //    return Ok(result);
        //}

        [HttpGet("GetEmployeeWithStatistics")]
        public async Task<IActionResult> GetEmployeeWithStatistics( string userId)
        {
            var employee = await _employeeService.GetEmployeeWithStatistics(userId);
            if (employee == null )
            {
                return NotFound(); 
            }
            return Ok(employee);
        }

        [HttpPost("addMultiple")]
        public async Task<IActionResult> ImportMultipleEmployees([FromBody] List<Entities.Employee> employees)
        {
            Console.WriteLine("waaaaaaaleadaaaaaaaaw");
            Console.WriteLine(employees);
            if (employees == null || employees.Count == 0)
                return BadRequest("No employees provided.");

            await _employeeService.AddMultipleEmployeesAsync(employees);
            return Ok(true);
        }



    }
}
