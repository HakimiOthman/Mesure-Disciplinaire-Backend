using MesureDisciplinaire.Entities;
using MesureDisciplinaire.Interfaces;
using MesureDisciplinaire.Models;
using MesureDisciplinaire.Services;
using Microsoft.AspNetCore.Mvc;

namespace MesureDisciplinaire.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService; 

        public EmployeeController(IEmployeeService employeeService) 
        { 
            _employeeService = employeeService;
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployees()
        {

            List<Entities.Employee> result = await _employeeService.GetEmployees();
            if (result == null)
                return NotFound();

            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Entities.Employee>> getEmployeeById(string id)
        {
            var employee = await _employeeService.getEmployeeById(id);
            if (employee == null)
            {
                return NotFound();
            }
            return Ok(employee);

        }

        [HttpGet("BU")]
        public async Task<IActionResult> GetEmployeesByBU( string bu )
        {

            List<Entities.Employee> result = await _employeeService.getEmployeesByBU(bu);
            if (result == null)
                return NotFound();

            return Ok(result);
        }
        [HttpPost]
        public async Task<ActionResult<Entities.Employee>> createEmployee([FromForm] Entities.Employee employee)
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
