using MesureDisciplinaire.Data;
using MesureDisciplinaire.Entities;
using MesureDisciplinaire.Helpers;
using MesureDisciplinaire.Interfaces;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography.X509Certificates;

namespace MesureDisciplinaire.Services
{
    public class NotificationService : INotificationService
    {
        // email : gestiondiscipline.te@gmail.com
        // password : GestionDisciplinepfe2024
        private string smtpServer = "smtp.gmail.com";
        private string smtpUsername = "gestiondiscipline.te@gmail.com";
        private string smtpPassword = "krfl vhur zmmt qzfr";
        private readonly DataDbContext _dataDbContext;

        private SmtpClient smtpClient; 
        public NotificationService(DataDbContext dataDbContext)
        {
            _dataDbContext = dataDbContext;
            smtpClient = new SmtpClient(smtpServer)
            {
                Port = 587,
                Credentials = new NetworkCredential(smtpUsername, smtpPassword),
                EnableSsl = true,
                UseDefaultCredentials = false
            };
        }
        public string sendEmail(User user , string password)
        {
            
            var mailMessage = new MailMessage()
            {
                From = new MailAddress(smtpUsername),
                Subject = "Email notification from discipline management",
                Body = EmailBodies.userAccountNotification(user.Last_Name+" " + user.First_Name , user.Id, password),
                IsBodyHtml = true,
            };
            mailMessage.To.Add(user.Email);
            try
            {
                smtpClient.Send(mailMessage);
                Console.WriteLine("sended");
                return "successfully";
            }catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return ex.Message;
            }
        }
    
        public string sendNotificationToAdmin( ) {
            
            var mailMessage = new MailMessage()
            {
                From = new MailAddress(smtpUsername),
                Subject = "Confirmation email from discipline management",
                Body = EmailBodies.newRegistrationNotification(),
                IsBodyHtml = true,
            };
            mailMessage.To.Add("nbouadil@gmail.com");
            try
            {
                smtpClient.Send(mailMessage);
                Console.WriteLine("sended");
                return "successfully";
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return ex.Message;
            }
        }

        public string sendVerificationNotification(string email)
        {
            
            var mailMessage = new MailMessage()
            {
                From = new MailAddress(smtpUsername),
                Subject = "Verification email from discipline management",
                Body = EmailBodies.verificationAccountNotification(),
                IsBodyHtml = true,
            };
            mailMessage.To.Add(email);
            try
            {
                smtpClient.Send(mailMessage);
                Console.WriteLine("sended");
                return "successfully";
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return ex.Message;
            }
        }
    
        public async Task<bool> SendDecisionNotification(string email, string decision , string filePath )
        {
            var mailMessage = new MailMessage()
            {
                From = new MailAddress(smtpUsername),
                Subject = "Avis de Sanction Disciplinaires: " + decision,
                Body = EmailBodies.sendSanctionNotification(decision),
                IsBodyHtml = true
            };
            mailMessage.Attachments.Add(new Attachment(filePath));
            mailMessage.To.Add(email);
            try
            {
                smtpClient.Send(mailMessage);
                Console.WriteLine("sended");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return false;
            }
        }


        // signalR crap 
        public async Task<Notification> sendInternNotToAdmin()
        {
            Notification notification = new Notification();
            notification.dateTime = DateTime.Now;
            notification.Message = "A user was deleted";
            notification.UserId = "TE1510";
            await  _dataDbContext.Notifications.AddAsync(notification); 
            return notification; 
        }
    }
}
