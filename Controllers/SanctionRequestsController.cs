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
        private readonly DataDbContext _dataDbContext;
        private readonly ISanctionRequestService _sanctionRequestService;
        private readonly IWebHostEnvironment _env;
        private readonly INotificationService _notificationService;

        public SanctionRequestsController( ISanctionRequestService sanctionRequestService, IWebHostEnvironment env, INotificationService notificationService, DataDbContext _dataDbContext)
        {
            _sanctionRequestService = sanctionRequestService;
            _env = env;
            _notificationService = notificationService;
            this._dataDbContext = _dataDbContext;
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
            Console.WriteLine($"GetSanctionRequest called with ID: {id}");
            SanctionRequest sanctionRequest = await _sanctionRequestService.GetSanctionRequest(id);
            if (sanctionRequest == null)
            {
                return NotFound();
            }

            return Ok(sanctionRequest);
        }
        [HttpGet("employee/{employeeId}")]
        public async Task<ActionResult<List<SanctionRequest>>> GetSanctionsByEmployeeId(string employeeId)
        {
            Console.WriteLine($"GetSanctionsByEmployeeId called with Employee ID: {employeeId}");
            if (string.IsNullOrEmpty(employeeId))
                return BadRequest("Employee ID is required");

            var sanctions = await _sanctionRequestService.GetSanctionsByEmployeeIdAsync(employeeId);

            if (sanctions == null || sanctions.Count == 0)
                return NotFound("No sanctions found for this employee.");

            return Ok(sanctions);
        }


        //[HttpPut("{id}")]
        //public async Task<IActionResult> UpdateSanctionRequest(int id, [FromForm] SanctionRequestModel model, [FromForm] List<IFormFile>? files)
        //{
        //    try
        //    {
        //        Console.WriteLine($"Received model: {model}");
        //        // Upload files if any
        //        string? attachments = null;

        //        if (files != null && files.Count > 0)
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

        //            attachments = string.Join("||", filePaths);
        //        }

        //        var result = await _sanctionRequestService.UpdateSanctionRequest(id, model, attachments);
        //        if (!result)
        //        {
        //            return NotFound("Sanction request not found.");
        //        }

        //        return Ok(new { message = "Sanction request updated successfully." });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, $"Internal server error: {ex.Message}");
        //    }
        //}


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

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSanctionRequest(int id, [FromForm] UpdateSanctionRequest model)
        {
            if (model == null)
            {
                return BadRequest("Invalid model data.");
            }
            Console.WriteLine($"Sanction update request for ID: {id}");
            Console.WriteLine(model.ToString());

            try
            {
                var existingRequest = await _sanctionRequestService.GetSanctionRequest(id);

                if (existingRequest == null)
                {
                    return NotFound($"SanctionRequest with ID {id} not found.");
                }
                else
                {
                    Console.WriteLine($"Existing request found: {existingRequest}");
                }


                // Proceed with updates safely
                existingRequest.Description = model.Description ?? existingRequest.Description;
                existingRequest.Type = model.Type ?? existingRequest.Type;
                existingRequest.Request_Date = model.Request_Date;
                existingRequest.ValidationLevel = model.ValidationLevel ?? existingRequest.ValidationLevel;
                existingRequest.validate = model.validate ?? existingRequest.validate;
                existingRequest.IsCancelled = model.IsCancelled ?? existingRequest.IsCancelled;

                if (model.FaultId.HasValue)
                    existingRequest.FaultId = model.FaultId.Value;

                existingRequest.EmployeeId = model.EmployeeId ?? existingRequest.EmployeeId;
                existingRequest.RequesterId = model.RequesterId ?? existingRequest.RequesterId;
                existingRequest.LastValidatorId = model.LastValidatorId ?? existingRequest.LastValidatorId;

                if (model.File != null && model.File.Length > 0)
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "uploads");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    var uniqueFileName = Guid.NewGuid().ToString() + "_" + model.File.FileName;
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.File.CopyToAsync(stream);
                    }

                    existingRequest.Attachments = uniqueFileName;
                }
                else if (!string.IsNullOrEmpty(model.Attachments))
                {
                    existingRequest.Attachments = model.Attachments;
                }
                await _dataDbContext.SaveChangesAsync();

                return Ok(new
                {
                    message = "Sanction updated successfully",
                    data = existingRequest
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception during update: {ex}");
                return StatusCode(500, new
                {
                    message = "Internal server error",
                    error = ex.Message
                });
            }
        }


        [HttpPut("{id}/refuse")]
        public async Task<IActionResult> RefuseSanction(int id, [FromBody] Dtos.SanctionStatusUpdateDto dto)
        {
            var sanction = await _dataDbContext.SanctionRequests.FindAsync(id);
            if (sanction == null)
                return NotFound(new { message = "Sanction not found" });

            sanction.validate = dto.Validate;
            sanction.IsCancelled = dto.IsCancelled;

            await _dataDbContext.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Sanction refused successfully",
                sanctionId = id,
                validate = dto.Validate,
                isCancelled = dto.IsCancelled
            });
        }
        [HttpPut("{id}/validate")]
        public async Task<IActionResult> ValidateSanction(int id, [FromBody] Dtos.SanctionValidationDto dto)
        {
            var sanction = await _dataDbContext.SanctionRequests.FindAsync(id);
            if (sanction == null)
                return NotFound(new { message = "Sanction not found" });

            sanction.validate = dto.Validate;
            sanction.IsCancelled = dto.IsCancelled;

            await _dataDbContext.SaveChangesAsync();

            // Optional: Send email
            if (dto.Send)
            {
                // EmailService.SendSanctionValidatedEmail(sanction);
                Console.WriteLine($"Email triggered for sanction {id}");
            }

            return Ok(new
            {
                success = true,
                message = "Sanction validated successfully",
                sanctionId = id,
                validate = dto.Validate,
                isCancelled = dto.IsCancelled,
                emailSent = dto.Send
            });
        }
        [HttpPut("{id}/validate-ep")]
        public async Task<IActionResult> ValidateEpSanction(int id, [FromBody] Dtos.EpSanctionDto dto)
        {
            using var transaction = await _dataDbContext.Database.BeginTransactionAsync();
            try
            {
                var sanction = await _dataDbContext.SanctionRequests.FindAsync(id);
                if (sanction == null)
                    return NotFound(new { message = "Sanction not found" });

                sanction.validate = dto.Validate;
                sanction.IsCancelled = dto.IsCancelled;

                await _dataDbContext.SaveChangesAsync();

                // Create meeting
                var meeting = new Meeting
                {
                    SanctionId = id,
                    Meeting_Date = dto.MeetingDate,
                };

                _dataDbContext.Meetings.Add(meeting);
                await _dataDbContext.SaveChangesAsync();

                await transaction.CommitAsync();

                // Optional: Send email
                if (dto.Send)
                {
                    // EmailService.SendEpSanctionEmail(sanction, meeting);
                    Console.WriteLine($"Email sent for EP sanction {id}, meeting {meeting.Id}");
                }

                return Ok(new
                {
                    success = true,
                    message = "EP sanction validated and meeting created",
                    sanctionId = id,
                    meetingId = meeting.Id,
                    validate = dto.Validate,
                    isCancelled = dto.IsCancelled,
                    meetingDate = dto.MeetingDate,
                    emailSent = dto.Send
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new
                {
                    message = "Internal server error",
                    error = ex.Message
                });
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

        [HttpPost("add-decision")]
        public async Task<ActionResult<Decision>> PostDecision([FromBody] Decision decision)
        {
            Console.WriteLine("Decision received: " + decision.ToString());

            if (decision == null || string.IsNullOrEmpty(decision.EmployeeNewStatus))
                return BadRequest("Missing required fields.");

            try
            {
                var email = await _sanctionRequestService.CloseRequest(decision.SanctionId, true);
                var savedDecision = await _sanctionRequestService.AddDecision(decision);

                return Ok(savedDecision);
            }
            catch (DbUpdateException)
            {
                return Conflict("ID already exists.");
            }
        }
        [HttpPut("updateMeeting/{meetingId}/decision/{decisionId}")]
        public async Task<IActionResult> UpdateMeetingDecision(int meetingId, int decisionId)
        {
            var meeting = await _dataDbContext.Meetings.FindAsync(meetingId);
            if (meeting == null)
                return NotFound("Meeting not found");
            else
                Console.WriteLine("Meeting found: " + meeting.ToString());

            meeting.DecisionId = decisionId;
            await _dataDbContext.SaveChangesAsync();

            return Ok(meeting);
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
        public async Task<ActionResult<Meeting>> postMeeting([FromForm] Meeting meeting, [FromForm] IFormFile? file, [FromForm] bool send)
        {
            // Log l'ID de sanction reçu pour le débogage
            Console.WriteLine($"postMeeting: SanctionId reçu: {meeting.SanctionId}");
            Console.WriteLine($"postMeeting: Meeting_Date reçu: {meeting.Meeting_Date}");
            Console.WriteLine($"postMeeting: Send parameter: {send}");

            if (meeting == null)
            {
                Console.WriteLine("postMeeting: Erreur - L'objet Meeting est null.");
                return BadRequest("Invalid data.");
            }

            if (meeting.SanctionId <= 0)
            {
                Console.WriteLine($"postMeeting: Erreur - SanctionId invalide: {meeting.SanctionId}");
                return BadRequest("SanctionId invalide.");
            }

            try
            {
                string? attachmentPath = null;
                string email = string.Empty;

                if (file != null)
                {
                    Console.WriteLine($"postMeeting: Fichier reçu - Nom: {file.FileName}, Taille: {file.Length} bytes");
                    attachmentPath = await loadMeetingFile(file);
                    attachmentPath = "wwwroot/" + attachmentPath;
                    Console.WriteLine($"postMeeting: Fichier sauvegardé: {attachmentPath}");
                }
                else
                {
                    Console.WriteLine("postMeeting: Aucun fichier attaché.");
                }

                meeting.Attachment = attachmentPath;

                // Récupérer l'email pour la notification
                try
                {
                    email = await _sanctionRequestService.GetEmailForMeeting(meeting.SanctionId);
                    Console.WriteLine($"postMeeting: Email pour notification: {email}");
                }
                catch (Exception emailEx)
                {
                    Console.Error.WriteLine($"postMeeting: Erreur lors de la récupération de l'email: {emailEx.Message}");
                    // Continuer même si l'email n'est pas trouvé
                }

                // Tenter de récupérer le DecisionId
                var decisionId = await _dataDbContext.Decisions
                                        .Where(d => d.SanctionId == meeting.SanctionId)
                                        .Select(d => d.Id)
                                        .FirstOrDefaultAsync();

                Console.WriteLine($"postMeeting: DecisionId récupéré pour SanctionId {meeting.SanctionId}: {decisionId}");
                meeting.DecisionId = decisionId == 0 ? null : decisionId; // Assigner null si pas trouvé

                Console.WriteLine($"postMeeting: Objet Meeting avant ajout: {meeting.ToString()}");

                // Ajouter la réunion via le service
                var addedMeeting = await _sanctionRequestService.AddMeeting(meeting);
                Console.WriteLine($"postMeeting: Réunion ajoutée avec succès. ID généré: {addedMeeting.Id}");

                // Envoyer la notification si 'send' est vrai
                if (send && !string.IsNullOrEmpty(email))
                {
                    try
                    {
                        await _notificationService.SendDecisionNotification(email, "Entretien préalable", attachmentPath);
                        Console.WriteLine("postMeeting: Notification envoyée avec succès.");
                    }
                    catch (Exception notifEx)
                    {
                        Console.Error.WriteLine($"postMeeting: Erreur lors de l'envoi de la notification: {notifEx.Message}");
                        // Ne pas faire échouer la requête si la notification échoue
                    }
                }
                else if (send)
                {
                    Console.WriteLine("postMeeting: Notification demandée mais email non disponible.");
                }

                return Ok(new
                {
                    Message = "Meeting Added successfully",
                    MeetingId = addedMeeting.Id,
                    MeetingDate = addedMeeting.Meeting_Date,
                    Success = true
                });
            }
            catch (DbUpdateException ex)
            {
                Console.Error.WriteLine($"postMeeting: Erreur DbUpdateException: {ex.Message}");
                Console.Error.WriteLine($"postMeeting: StackTrace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    Console.Error.WriteLine($"postMeeting: InnerException: {ex.InnerException.Message}");
                }
                return Conflict("Erreur lors de la mise à jour de la base de données. Vérifiez les contraintes ou les doublons.");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"postMeeting: Erreur inattendue: {ex.Message}");
                Console.Error.WriteLine($"postMeeting: StackTrace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    Console.Error.WriteLine($"postMeeting: InnerException: {ex.InnerException.Message}");
                }
                return StatusCode(500, "Une erreur interne du serveur est survenue.");
            }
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
