
using MesureDisciplinaire.Entities;

namespace MesureDisciplinaire.Interfaces
{
    public interface INotificationService
    {
        public string sendEmail(User user, string password);
        public string sendNotificationToAdmin();
        public string sendVerificationNotification(string email);
        public Task<bool> SendDecisionNotification(string email, string decision, string filePath); 

        public Task<Notification> sendInternNotToAdmin(); 

    }
}
