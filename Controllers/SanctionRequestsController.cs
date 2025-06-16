using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MesureDisciplinaire.Data;
using MesureDisciplinaire.Entities;
using MesureDisciplinaire.Interfaces;
using MesureDisciplinaire.Models;
using Microsoft.DotNet.Scaffolding.Shared.Messaging;
using SQLitePCL;

namespace MesureDisciplinaire.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SanctionRequestsController : ControllerBase
    {
        private readonly ISanctionRequestService _sanctionRequestService;
        private readonly IWebHostEnvironment _env;
        private readonly INotificationService _notificationService;

        public SanctionRequestsController( ISanctionRequestService sanctionRequestService, IWebHostEnvironment env, INotificationService notificationService)
        {
            _sanctionRequestService = sanctionRequestService;
            _env = env;
            _notificationService = notificationService;
        }



        [HttpGet]
        public async Task<ActionResult<IEnumerable<SanctionRequest>>> GetsanctionRequests()
        {
            IEnumerable<SanctionRequest> sanctionRequests = await _sanctionRequestService.GetSanctions();
            if (sanctionRequests == null)
            {
                return NotFound();
            }
            return Ok(sanctionRequests);
        }
        [HttpGet("BU")]
        public async Task<ActionResult<IEnumerable<SanctionRequest>>> GetsanctionRequestsByBU( string bu )
        {
            IEnumerable<SanctionRequest> sanctionRequests = await _sanctionRequestService.GetSanctionsByBU(bu);
            if (sanctionRequests == null)
            {
                return NotFound();
            }
            return Ok(sanctionRequests);
        }

        [HttpGet("/faults")]
        public async Task<ActionResult<IEnumerable<Fault>>> GetFaults()
        {
            IEnumerable<Fault> faults = await _sanctionRequestService.GetFaults();
            if (faults == null)
            {
                return NotFound();
            }
            return Ok(faults);
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<SanctionRequest>> GetSanctionRequest(int id)
        {
            SanctionRequest sanctionRequest = await _sanctionRequestService.GetSanctionRequest(id);
            if (sanctionRequest == null)
            {
                return NotFound();
            }

            return Ok(sanctionRequest);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSanctionRequest(int id, [FromForm] SanctionRequestModel model, [FromForm] List<IFormFile>? files)
        {
            try
            {
                Console.WriteLine($"Received model: {model}");
                // Upload files if any
                string? attachments = null;

                if (files != null && files.Count > 0)
                {
                    var filePaths = new List<string>();
                    foreach (var file in files)
                    {
                        if (file != null)
                        {
                            var savedPath = await loadFile(file);
                            filePaths.Add(savedPath);
                        }
                    }

                    attachments = string.Join("||", filePaths);
                }

                var result = await _sanctionRequestService.UpdateSanctionRequest(id, model, attachments);
                if (!result)
                {
                    return NotFound("Sanction request not found.");
                }

                return Ok(new { message = "Sanction request updated successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        //[HttpPost]
        //public async Task<ActionResult> PostSanctionRequest(
        //    [FromForm] SanctionRequestModel sanctionRequestModel)
        //        {
        //    var files = sanctionRequestModel.Attachments;

        //    try
        //            {
        //                string? attachments = null;

        //                // Gérer l'upload des fichiers
        //        if (files != null )
        //        {
        //            var filePaths = new List<string>();
        //            foreach (var file in files)
        //            {
        //                if (file != null)
        //                {
        //                    var savedPath = await loadFile(file);
        //                    filePaths.Add(savedPath);
        //                }
        //            }

        //            // Concaténer les chemins avec "||" comme séparateur
        //            attachments = string.Join("||", filePaths);
        //        }
        //        Console.WriteLine($"Attachments: {attachments}");

        //        // Appeler le service pour ajouter la demande
        //        await _sanctionRequestService.AddSanctionRequest(sanctionRequestModel, attachments);

        //        return Ok(new { Message = "Request added successfully" });
        //    }
        //    catch (DbUpdateException)
        //    {
        //        return Conflict("Database update failed (maybe duplicate ID or foreign key constraint).");
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, $"Internal server error: {ex.Message}");
        //    }
        //}
        [HttpPost]
        public async Task<ActionResult> PostSanctionRequest(
    [FromForm] SanctionRequestModel sanctionRequestModel,
    [FromForm] List<IFormFile> attachments)
        {
            try
            {
                string? savedPaths = null;

                if (attachments != null && attachments.Count > 0)
                {
                    var filePaths = new List<string>();
                    foreach (var file in attachments)
                    {
                        var savedPath = await loadFile(file);
                        filePaths.Add(savedPath);
                    }

                    savedPaths = string.Join("||", filePaths);
                }

                await _sanctionRequestService.AddSanctionRequest(sanctionRequestModel, savedPaths);
                return Ok(new { Message = "Request added successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        private async Task<string> loadFile(IFormFile file)
        {
            var uploadsFolderPath = Path.Combine(_env.WebRootPath, "Attachments");
            Directory.CreateDirectory(uploadsFolderPath);
            var uniqueFileName = Path.GetRandomFileName();
            var fileExtension = Path.GetExtension(file.FileName);
            var filePath = Path.Combine(uploadsFolderPath, uniqueFileName + fileExtension);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return Path.Combine("Attachments", uniqueFileName + fileExtension);
        }

        // DELETE: api/SanctionRequests/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSanctionRequest(int id)
        {
            try
            {
                await _sanctionRequestService.DeleteSanctionRequest(id);
                return Ok(new { message = "Sanction request deleted successfully" });
            }
            catch( Exception ex)
            {
                return NotFound(ex.Message);
            }
            
        }

        [HttpGet("/RequestStatuses")]
        public async Task<ActionResult<IEnumerable<RequestStatuses>>> GetRequestStatuses(int id)
        {
            IEnumerable<RequestStatuses> requestStatuses = await _sanctionRequestService.GetRequestStatuses(id);
            if (requestStatuses == null)
            {
                return NotFound();
            }
            return Ok(requestStatuses);
        }

        [HttpPost("/RequestStatuses")]
        public async Task<ActionResult<RequestStatuses>> PostRequestStatuses( RequestStatuses requestStatuses )
        {
            try
            {
                int result = await _sanctionRequestService.AddRequestStatuses(requestStatuses);
                if (result == 0)
                    return Conflict("this Request is already validated by this supevisor"); 
            }
            catch (DbUpdateException)
            {
                return Conflict("something went wrong ");
            }
            return Ok(new { Message = "Status has been added successfully !" });
        }


        [HttpGet("/usersRequests")]
        public async Task<ActionResult<IEnumerable<SanctionRequest>>> GetUsersRequests(string userId)
        {
            IEnumerable<SanctionRequest> sanctionRequests = await _sanctionRequestService.GetUserRequests(userId);
            if (sanctionRequests == null || !sanctionRequests.Any())
            {
                return NotFound();
            }
            return Ok(sanctionRequests);
        }

        [HttpGet("/GetRecievedRequests")]
        public async Task<ActionResult<IEnumerable<SanctionRequest>>> GetRecievedRequests(string userId)
        {
            IEnumerable<SanctionRequest> sanctionRequests = await _sanctionRequestService.GetRecievedRequests(userId);
            if (sanctionRequests == null || !sanctionRequests.Any())
            {   
                return NotFound();
            }
            return Ok(sanctionRequests);
        }

        [HttpGet("/GetPreparedRequests")]
        public async Task<ActionResult<IEnumerable<SanctionRequest>>> GetPreparedRequests()
        {
            IEnumerable<SanctionRequest> sanctionRequests = await _sanctionRequestService.GetPreparedRequests();
            if (sanctionRequests == null || !sanctionRequests.Any())
            {
                return NotFound();
            }
            return Ok(sanctionRequests);
        }

        [HttpGet("/GetPreparedRequests/BU")]
        public async Task<ActionResult<IEnumerable<SanctionRequest>>> GetPreparedRequestsByBU( string bu )
        {
            IEnumerable<SanctionRequest> sanctionRequests = await _sanctionRequestService.GetPreparedRequestsByBU( bu );
            if (sanctionRequests == null || !sanctionRequests.Any())
            {
                return NotFound();
            }
            return Ok(sanctionRequests);
        }


        [HttpGet("/GetCurrentSanctions")]
        public async Task<ActionResult<IEnumerable<Decision>>> GetCurrentSanctions(string userId) // means active sanctions that didn't exceed a year
        {

            return Ok(await _sanctionRequestService.GetCurrentSanctions(userId));
        }

        [HttpGet("/sendSanctionNotification")]
        public async Task<ActionResult<IEnumerable<Decision>>> sendSanctionNotification(string email, string decision)
        {
            string filePath = @"C:/Users/HP/Downloads/example.docx"; 
            return Ok(_notificationService.SendDecisionNotification(email, decision, filePath));
        }

        [HttpPost("/postDecision")] 
        public async Task<ActionResult<Decision>> PostDecsion( [FromForm] Decision decision, [FromForm] IFormFile? file , [FromForm] bool send)
        {
            if (decision == null)
            {
                return BadRequest("Invalid data.");
            }

            try
            {
                string attachment = "";
                string email = ""; 
                if (file != null )
                {
                    attachment +=   await loadSanctionFile(file) ;
                    attachment = "wwwroot/" + attachment; 
                }
                else
                    attachment = null;

                decision.Attachment = attachment;
                email = await _sanctionRequestService.CloseRequest(decision.SanctionId , true ); 
                await _sanctionRequestService.AddDecision(decision);
                if(send)
                    await _notificationService.SendDecisionNotification(email, decision.EmployeeNewStatus, attachment); 
            }
            catch (DbUpdateException)
            {
                return Conflict("Id already exists");
            }
            return Ok(new { Message = "Meeting Added successfully" });

        }

        [HttpPut("/refuseRequest")]
        public async Task<ActionResult<RequestStatuses>> RefuseRequest( int id )
        {
            var result  = await _sanctionRequestService.CloseRequest(id, false);
            if (result == null)
                return NotFound();

            return Ok(new { Message = "State saved successfully " });
        }

        private async Task<string> loadSanctionFile(IFormFile file)
        {
            var uploadsFolderPath = Path.Combine(_env.WebRootPath, "Sanctions");
            Directory.CreateDirectory(uploadsFolderPath);
            var fileName = Path.GetFileNameWithoutExtension(file.FileName);
            var fileExtension = Path.GetExtension(file.FileName);
            var filePath = Path.Combine(uploadsFolderPath, fileName + fileExtension);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return Path.Combine("Sanctions", fileName + fileExtension);
        }


        /* Handle Meeting  */

        [HttpPost("/postMeeting")]
        public async Task<ActionResult<Decision>> postMeeting([FromForm] Meeting meeting, [FromForm] IFormFile? file, [FromForm] bool send)
        {
            if (meeting == null)
            {
                return BadRequest("Invalid data.");
            }

            try
            {
                string attachment = "";
                string email = "";
                if (file != null)
                {
                    attachment += await loadMeetingFile(file);
                    attachment = "wwwroot/" + attachment;
                }
                else
                    attachment = null;

                meeting.Attachment = attachment;
                email = await _sanctionRequestService.GetEmailForMeeting(meeting.SanctionId); 
                await _sanctionRequestService.AddMeeting(meeting);
                if (send)
                    await _notificationService.SendDecisionNotification(email, "Entretien préalable", attachment);
            }
            catch (DbUpdateException)
            {
                return Conflict("Id already exists");
            }
            return Ok(new { Message = "Meeting Added successfully" });

        }
        private async Task<string> loadMeetingFile(IFormFile file)
        {
            var uploadsFolderPath = Path.Combine(_env.WebRootPath, "Meetings");
            Directory.CreateDirectory(uploadsFolderPath);
            var fileName = Path.GetFileNameWithoutExtension(file.FileName);
            var fileExtension = Path.GetExtension(file.FileName);
            var filePath = Path.Combine(uploadsFolderPath, fileName + fileExtension);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return Path.Combine("Meetings", fileName + fileExtension);
        }

        [HttpGet("/meetings")]
        public async Task<ActionResult<IEnumerable<Object>>> GetMeetings()
        {
            IEnumerable<object> meetings = await _sanctionRequestService.GetMeetings();
            if (meetings == null)
            {
                return NotFound();
            }
            return Ok(meetings);
        }

        [HttpGet("/meetings/BU")]
        public async Task<ActionResult<IEnumerable<Object>>> GetMeetingsByBU( string bu )
        {
            IEnumerable<object> meetings = await _sanctionRequestService.GetMeetingsByBU( bu );
            if (meetings == null)
            {
                return NotFound();
            }
            return Ok(meetings);
        }
    }
}
