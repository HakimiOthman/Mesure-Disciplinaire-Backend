using AutoMapper;
using MesureDisciplinaire.Data;
using MesureDisciplinaire.Entities;
using MesureDisciplinaire.Interfaces;
using MesureDisciplinaire.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MesureDisciplinaire.Services
{
    public class SanctionRequestService : ISanctionRequestService
    {
        private readonly DataDbContext _context;
        private readonly IMapper _mapper;

        public SanctionRequestService(DataDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SanctionRequest>> GetSanctions()
        {
            return await _context.SanctionRequests
                .Include(s => s.Employee)
                .Include(s => s.Requester)
                .Include(s => s.Fault)
                .ToListAsync();
        }

        public async Task<IEnumerable<SanctionRequest>> GetSanctionsByBU(string bu)
        {
            return await _context.SanctionRequests
                .Include(s => s.Employee)
                .Include(s => s.Requester)
                .Include(s => s.Fault)
                .Where(s => s.Employee.Business_Unit == bu)
                .ToListAsync();
        }

        public async Task<IEnumerable<Fault>> GetFaults()
        {
            return await _context.Faults
                .Where(f => f.IsValidated == true)
                .ToListAsync();
        }

        public async Task<SanctionRequest> GetSanctionRequest(int id)
        {
            return await _context.SanctionRequests
                    .Include(s => s.Employee)
                    .Include(s => s.LastValidator)
                    .Include(s => s.Requester)
                    .Include(s => s.Fault)
                    .FirstOrDefaultAsync(s => s.Id == id);
        }
        public async Task<List<SanctionRequest>> GetSanctionsByEmployeeIdAsync(string employeeId)
        {
            Console.WriteLine("=============> employeeId  = " + employeeId);
            return await _context.SanctionRequests
                .Where(sr => sr.EmployeeId == employeeId)
                .ToListAsync();
        }

        //public async Task UpdateSanctionRequest(int id, SanctionRequest sanctionRequest)
        //{
        //    _context.Entry(sanctionRequest).State = EntityState.Modified;
        //    await _context.SaveChangesAsync();
        //}
        public async Task<bool> UpdateSanctionRequest(int id, SanctionRequestModel model, string? attachments)
        {
            var existingRequest = await _context.SanctionRequests.FindAsync(id);
            if (existingRequest == null)
                return false;

            // Update basic fields
            existingRequest.Description = model.Description;
            existingRequest.Details = model.Details;
            existingRequest.Request_Date = model.Request_Date;
            existingRequest.EmployeeId = model.EmployeeId;
            existingRequest.RequesterId = model.RequesterId;

            // Update fault if needed
            if (model.FaultId != null)
            {
                existingRequest.FaultId = model.FaultId;
            }
            else if (!string.IsNullOrEmpty(model.FaultTitle))
            {
                var newFault = new Fault
                {
                    Title = model.FaultTitle,
                    TitleAr = model.FaultTitleAr,
                    Type = model.FaultType,
                    IsValidated = model.FaultIsValidated ?? true
                };

                await _context.Faults.AddAsync(newFault);
                await _context.SaveChangesAsync();
                existingRequest.FaultId = newFault.Id;
            }

            // Update attachments if provided
            if (!string.IsNullOrEmpty(attachments))
            {
                existingRequest.Attachments = attachments;
            }

      
            await _context.SaveChangesAsync();
            return true;
        }
       

        public async Task<int> AddSanctionRequest(SanctionRequestModel sanctionRequestModel, string attachments)
        {
            Console.WriteLine("=============> SanctionRequestModel  = " + sanctionRequestModel.ToString());
            // Mapper le modèle vers l'entité SanctionRequest
            SanctionRequest sanctionRequest = _mapper.Map<SanctionRequest>(sanctionRequestModel);
            // Gérer la création d'une nouvelle faute si FaultId est null
            if (sanctionRequestModel.FaultId == null)
            {
                var fault = new Fault
                {
                    Title = sanctionRequestModel.FaultTitle,
                    TitleAr = sanctionRequestModel.FaultTitleAr,
                    Type = sanctionRequestModel.FaultType,
                    IsValidated = sanctionRequestModel.FaultIsValidated ?? true
                };
                    
                await _context.Faults.AddAsync(fault);
                await _context.SaveChangesAsync();

                sanctionRequest.FaultId = fault.Id; // Lier la faute créée à la requête
            }

            // Ajouter les pièces jointes si disponibles
            sanctionRequest.Attachments = attachments;  

            // Calculer les superviseurs nécessaires à la validation
            int supNum = await getSupervisorsNumber(sanctionRequestModel.EmployeeId);
            sanctionRequest.ValidationLevel = $"0/{supNum}";

            // Déterminer le premier validateur (le premier superviseur direct ayant un compte utilisateur valide)
            var firstValidator = await getFirstSupervisorUser(sanctionRequestModel.EmployeeId);
             var user = await _context.Users
                                         .FirstOrDefaultAsync(u => u.EmployeeId == firstValidator.Id);
            sanctionRequest.LastValidatorId = user.Id;
            Console.WriteLine("=============> LastValidatorId  = " + sanctionRequest.LastValidatorId);
            sanctionRequest.Type = sanctionRequestModel.Type;

            Console.WriteLine("=============> Progress  = " + sanctionRequest.ToString());
            // Ajouter la requête de sanction
            await _context.SanctionRequests.AddAsync(sanctionRequest);
            return await _context.SaveChangesAsync();
        }
        private async Task<Employee?> getFirstSupervisorUser(string EmployeeId)
        {
            var user = await _context.Employees
                //.Include(u => u.Employee)
                .Include(e => e.Supervisor)
                .FirstOrDefaultAsync(u => u.Id == EmployeeId);

            if (user?.Supervisor == null)
                return null;



            Employee currentSupervisor = user?.Supervisor;
            Console.WriteLine("=============> getFirstSupervisorUser  = " + currentSupervisor.Id);
            if (currentSupervisor == null)
                return null;
            else
                return currentSupervisor;


            //while (currentSupervisor != null)
            //{
            //    if (currentSupervisor.Id == user.Id)
            //        break; // éviter boucle infinie

            //    // 🟢 Comparer avec EmployeeId (champ string)
            //    var supUser = await _context.Employees
            //         .FirstOrDefaultAsync(u => u.Id == currentSupervisor.Id);


            //    //if (supUser != null && supUser.Role != "admin" && supUser.Role != "superadmin")
            //    //    return supUser;

            //    currentSupervisor = currentSupervisor.Supervisor;
            //}

        }

        
        public async Task<int> getSupervisorsNumber(string EmployeeId)
        {
            Console.WriteLine("=============> employeeId  = " + EmployeeId);
            int supNum = 0;

            Employee user = await _context.Employees
                .Include(e => e.Supervisor)
                .SingleOrDefaultAsync(u => u.Id == EmployeeId);

            if (user?.Supervisor == null)
            {
                Console.WriteLine("Has no Supervisor !!!!!");
                return supNum;
            }

            var visited = new HashSet<string>();
            Employee currentSupervisor = user.Supervisor;

            while (currentSupervisor != null)
            {
                if (!visited.Add(currentSupervisor.Id))
                {
                    Console.WriteLine("Cycle detected, breaking loop.");
                    break; // éviter boucle infinie
                }

                supNum++;
                Console.WriteLine($"=> Supervisor: {currentSupervisor.Id} - SupervisorId: {currentSupervisor.SupervisorId}");

                if (currentSupervisor.SupervisorId == null)
                    break;

                currentSupervisor = await _context.Employees
                    .Include(e => e.Supervisor)
                    .FirstOrDefaultAsync(e => e.Id == currentSupervisor.SupervisorId);
            }

            Console.WriteLine("=============> Total Supervisors  = " + supNum);
            return supNum;
        }





        public async Task<object> DeleteSanctionRequest(int id)
        {
            var sanctionRequest = await _context.SanctionRequests.FindAsync(id);
            if (sanctionRequest != null)
            {
                _context.SanctionRequests.Remove(sanctionRequest);
                await _context.SaveChangesAsync();
                return new { message = "Sanction request deleted successfully" };

            }
            throw new InvalidOperationException("Sanction request with the specified id does not exist");

        }

        // get all supervisors that need to verify: 
        
        //public async Task<int> getSupervisorsNumber(string requesterId)
        //{
        //    int supNum = 0;
        //    User user = await _context.Users
        //                              .Include(u => u.Supervisor)
        //                              .SingleOrDefaultAsync(u => u.EmployeeId == requesterId);
        //    User supervisor = await _context.Users.SingleOrDefaultAsync(u => u.EmployeeId == user.Supervisor.Id);

        //    while (supervisor != null)
        //    {
        //        if (supervisor.Role == "superadmin" || supervisor.Role == "admin")
        //            break;

        //        supNum++;

        //        if (supervisor.SupervisorId != null)
        //        {
        //            supervisor = await _context.Users
        //                                       .Include(u => u.Supervisor)
        //                                       .FirstOrDefaultAsync(u => u.Id == supervisor.SupervisorId);
        //        }
        //        else
        //        {
        //            supervisor = null;
        //        }
        //    }
        //    return supNum;
        //}
        public async Task SetLevel(SanctionRequestModel sanctionRequestModel)
        {
            SanctionRequest sanctionRequest = _mapper.Map<SanctionRequest>(sanctionRequestModel);

            int supNum = await getSupervisorsNumber(sanctionRequest.RequesterId);

            int valNum = await _context.RequestStatuses.CountAsync(rs => rs.SanctionId == sanctionRequest.Id);
            Console.WriteLine("=============> Progress  = " + valNum + "/" + supNum);
            await SetSanctionRequestLevel(sanctionRequest.Id, valNum + "/" + supNum);

        }

        // to set the progress level of a request, and if we upgrade
        public async Task SetSanctionRequestLevel(int? sanctionRequestId, string level)
        {
            var sanction = await _context.SanctionRequests.FirstOrDefaultAsync(s => s.Id == sanctionRequestId);
            if (sanction != null)
            {
                sanction.ValidationLevel = level;
                //sanction.LastValidatorId = sanction.LastValidator?.SupervisorId;
                _context.Update(sanction);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<RequestStatuses>> GetRequestStatuses(int id)
        {
            return await _context.RequestStatuses.Where(rs => rs.SanctionId == id).ToListAsync();
        }

        public async Task<int> AddRequestStatuses(RequestStatuses requestStatus)
        {
            var existingStatus = await _context.RequestStatuses
                                    .FirstOrDefaultAsync(rs => rs.ValidatorId == requestStatus.ValidatorId
                                                            && rs.SanctionId == requestStatus.SanctionId);

            if (existingStatus != null)
                return 0;

            await _context.RequestStatuses.AddAsync(requestStatus);
            await _context.SaveChangesAsync();

            // Puis upgrade le niveau
            await UpgradeSanctionRequest(requestStatus.SanctionId);

            return 1;
        }


        public async Task<int> UpgradeSanctionRequest(int sanctionRequestId)
        {
            var sanction = await _context.SanctionRequests
                                        .Include(s => s.LastValidator)
                                        .FirstOrDefaultAsync(s => s.Id == sanctionRequestId);

            if (sanction == null)
                return 0;

            string[] parts = sanction.ValidationLevel.Split('/');
            int currentLevel = int.Parse(parts[0]);
            int totalLevel = int.Parse(parts[1]);

            // Incrémenter la partie validée
            currentLevel++;

            // Mettre à jour ValidationLevel
            sanction.ValidationLevel = $"{currentLevel}/{totalLevel}";

            // Trouver le superviseur suivant
            var currentValidatorEmployeeId = sanction.LastValidator?.EmployeeId;

            // Récupérer l'employé validateur actuel
            var currentValidatorEmployee = await _context.Employees
                                                        .Include(e => e.Supervisor)
                                                        .FirstOrDefaultAsync(e => e.Id == currentValidatorEmployeeId);

            // Trouver le superviseur suivant dans la chaîne
            Employee nextSupervisor = currentValidatorEmployee?.Supervisor;

            // Mettre à jour LastValidatorId avec le prochain valideur, s'il existe
            if (nextSupervisor != null)
            {
                // Récupérer l'utilisateur lié au superviseur
                var nextUser = await _context.Users.FirstOrDefaultAsync(u => u.EmployeeId == nextSupervisor.Id);
                sanction.LastValidatorId = nextUser?.Id;
            }
            else
            {
                // Plus de superviseur, donc validation complète, on peut choisir de mettre à null ou autre logique
                sanction.LastValidatorId = null;
                sanction.validate = true; // Optionnel, marque la demande comme validée complètement
            }

            _context.SanctionRequests.Update(sanction);
            return await _context.SaveChangesAsync();
        }



        // users requests 
        public async Task<IEnumerable<SanctionRequest>> GetUserRequests(string userId)
        {
            return await _context.SanctionRequests
                    .Include(s => s.Employee)
                    .Include(s => s.Requester)
                    .Include(s => s.Fault)
                    .Where(s => s.Requester.Id == userId)
                    .ToListAsync();
        }

        // all requests that a user will recieve
        public async Task<IEnumerable<SanctionRequest>> GetRecievedRequests(string userId)
        {
            //return await _context.SanctionRequests
            //    .Include (s => s.Statuses )
            //    .Include( s => s.Employee )
            //    .Include(s => s.Requester)
            //    .Include( s => s.Fault)
            //    .Where( s => s.RequesterId!=userId & (s.LastValidatorId == userId 
            //        || s.LastValidator.SupervisorId == userId 
            //        || s.Statuses.Any( st => st.ValidatorId == userId ))
            //        )
            //        .ToListAsync();

            // a better way to get status of recieved request, si that the user can see if he accepted, refused or none yet respond a request 
            
            var requests = await _context.SanctionRequests
               .Include(s => s.Statuses)
               .Include(s => s.Employee)
               .Include(s => s.Requester)
               .Include(s => s.Fault)
               .Include(s => s.LastValidator )
               .Where(s => s.RequesterId != userId
                   && (s.LastValidatorId == userId
                   //|| s.LastValidator.SupervisorId == userId
                   || s.Statuses.Any(st => st.ValidatorId == userId)))
               .ToListAsync();

            foreach (var request in requests)
            {
                request.Statuses = request.Statuses.Where(st => st.ValidatorId == userId).ToList();
            }

            return requests;
        }

        public async Task<IEnumerable<SanctionRequest>> PendingRequests()
        {
            return await _context.SanctionRequests
                                .Include(r => r.Statuses)
                                .Where(r => r.validate == null)
                                .ToListAsync();
        }

        public async Task<IEnumerable<SanctionRequest>> GetPreparedRequests()
        {
            return await _context.SanctionRequests
                                .Include(s => s.Statuses)
                                .Include(s => s.Employee)
                                .Include(s => s.Requester)
                                .Include(s => s.Fault)
                                //.Where(s => s.LastValidator.SupervisorId == null || s.LastValidatorId == s.RequesterId)
                                .ToListAsync();
        }

        public async Task<IEnumerable<SanctionRequest>> GetPreparedRequestsByBU( string bu )
        {
            return await _context.SanctionRequests
                                .Include(s => s.Statuses)
                                .Include(s => s.Employee)
                                .Include(s => s.Requester)
                                .Include(s => s.Fault)
                                //.Where(s => s.LastValidator.SupervisorId == null && (s.Employee.Business_Unit == bu || s.Employee.Business_Unit == ""))
                                .ToListAsync();
        }

        public async Task<IEnumerable<Decision>> GetCurrentSanctions(string userId)
        {
            var lastAvertissementDecision = await _context.Decisions
            .Where(d => d.EmployeeNewStatus == "avertissement" && d.Sanction.EmployeeId == userId)
            .OrderByDescending(d => d.Decision_Date)
            .FirstOrDefaultAsync();

            if (lastAvertissementDecision == null)
            {
                return null;
            }

            var oneYearAgo = DateTime.Now.AddYears(-1);

            if (lastAvertissementDecision.Decision_Date < oneYearAgo)
            {
                return null;
            }

            return await _context.Decisions
                .Where(d => d.Decision_Date >= lastAvertissementDecision.Decision_Date && d.Sanction.EmployeeId == userId)
                .OrderBy(d => d.Decision_Date)
                .Include(d => d.Sanction).
                    ThenInclude(s => s.Fault)
                .ToListAsync();
        }

        public async Task<Decision> AddDecision(Decision decision)
        { 
            await _context.Decisions.AddAsync(decision);
            await _context.SaveChangesAsync();
            return decision;
        }


        // here we need to finally validate or refuse a request by the HR or SuperAdmin ( property : Validate  
        public async Task<string> CloseRequest(int sanctionId, bool isValidate )
        {
            var sanction = await _context.SanctionRequests
                .Include(sr => sr.Employee)
                .FirstOrDefaultAsync(sr => sr.Id == sanctionId && sr.validate == null ); // to make sure the request has been never validated or refused before
            if (sanction != null)
            {
                sanction.validate = isValidate;
                await _context.SaveChangesAsync(); 
                return sanction.Employee.Email;
            }
            return null; 
        }

        // Service amélioré
        public async Task<Meeting> AddMeeting(Meeting meeting)
        {
            Console.WriteLine($"AddMeeting Service: Ajout de la réunion - SanctionId: {meeting.SanctionId}, Date: {meeting.Meeting_Date}");

            try
            {
                await _context.Meetings.AddAsync(meeting);
                await _context.SaveChangesAsync();

                Console.WriteLine($"AddMeeting Service: Réunion ajoutée avec succès. ID: {meeting.Id}");
                return meeting;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"AddMeeting Service: Erreur lors de l'ajout: {ex.Message}");
                throw; // Re-lancer l'exception pour qu'elle soit gérée par le contrôleur
            }
        }


        public async Task<string> GetEmailForMeeting(int sanctionId)
        {
            var sr = await _context.SanctionRequests
                .Include( s => s.Employee)
                .FirstOrDefaultAsync( s => s.Id == sanctionId);
            return sr.Employee.Email; 
        }

        public async Task<List<object>> GetMeetings()
        {
            var meetings = await _context.Meetings
                .Include(m => m.Sanction)
                    .ThenInclude(s => s.Employee)
                .Include(m => m.Sanction)
                    .ThenInclude(s => s.Fault)
                .ToListAsync();

            var result = meetings.Select(m => (object)new
            {
                m.Id,
                m.Meeting_Date,
                Sanction = m.Sanction == null ? null : new
                {
                    m.Sanction.Id,
                    EmployeeName = m.Sanction.Employee == null ? null : m.Sanction.Employee.First_Name + " " + m.Sanction.Employee.Last_Name,
                    FaultTitle = m.Sanction.Fault == null ? null : m.Sanction.Fault.Title
                },
                // Include other properties as needed
            }).ToList();

            return result;
        }
        public async Task<List<object>> GetMeetingsByBU(string bu)
        {
            var meetings = await _context.Meetings
                .Include(m => m.Sanction)
                    .ThenInclude(s => s.Employee)
                .Include(m => m.Sanction)
                    .ThenInclude(s => s.Fault)
                .Where( m => m.Sanction.Employee.Business_Unit == bu || m.Sanction.Employee.Business_Unit == null )
                .ToListAsync();

            var result = meetings.Select(m => (object)new
            {
                m.Id,
                m.Meeting_Date,
                Sanction = m.Sanction == null ? null : new
                {
                    m.Sanction.Id,
                    EmployeeName = m.Sanction.Employee == null ? null : m.Sanction.Employee.First_Name + " " + m.Sanction.Employee.Last_Name,
                    FaultTitle = m.Sanction.Fault == null ? null : m.Sanction.Fault.Title
                },
                // Include other properties as needed
            }).ToList();

            return result;
        }


        
    }
}
