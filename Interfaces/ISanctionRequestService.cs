using MesureDisciplinaire.Entities;
using MesureDisciplinaire.Models;
using static MesureDisciplinaire.Controllers.SanctionRequestsController;

namespace MesureDisciplinaire.Interfaces
{
    public interface ISanctionRequestService
    {
        public Task<IEnumerable<SanctionRequest>> GetSanctions();
        public Task<bool> UpdateSanctionRequest(int id, SanctionRequestModel model, string? attachments);

        public Task<SanctionRequest> GetSanctionRequest(int id);
        public Task<IEnumerable<SanctionRequest>> GetSanctionsByBU(string bu);

        //public Task UpdateSanctionRequest(int id, SanctionRequest sanctionRequest);

        public Task<int> AddSanctionRequest(SanctionRequestModel sanctionRequest, string attachments);
        public Task<object> DeleteSanctionRequest(int id);

        public Task<IEnumerable<Fault>> GetFaults();

        public Task SetLevel(SanctionRequestModel sanctionRequestModel);
        Task<List<SanctionRequest>> GetSanctionsByEmployeeIdAsync(string employeeId);


        public Task<IEnumerable<RequestStatuses>> GetRequestStatuses(int id);

        public Task<int> AddRequestStatuses(RequestStatuses requestStatuses);

        public Task<IEnumerable<SanctionRequest>> GetUserRequests(string userId);
        public Task<IEnumerable<SanctionRequest>> GetRecievedRequests(string userId);
        public Task<IEnumerable<SanctionRequest>> PendingRequests();

        public Task<IEnumerable<SanctionRequest>> GetPreparedRequests();
        public Task<IEnumerable<SanctionRequest>> GetPreparedRequestsByBU(string bu);
        public Task<IEnumerable<Decision>> GetCurrentSanctions(string userId);
        public Task<Decision> AddDecision(Decision decision);
        public Task<string> CloseRequest(int sanctionId, bool isValidate);
        public Task<Meeting> AddMeeting(Meeting meeting);
        public Task<string> GetEmailForMeeting(int sanctionId);
        public Task<List<object>> GetMeetings();
        public Task<List<object>> GetMeetingsByBU(string bu);
    }
}
