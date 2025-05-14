using MesureDisciplinaire.Entities;
using MesureDisciplinaire.Models;

namespace MesureDisciplinaire.Interfaces
{
    public interface IUserService
    {
        public Task<List<User>> getUsers();
        public Task<User?> getUserById(string id);
        public Task<List<User>> getUsersByBU(string bu);

        public Task<User> createUser(User user);

        public Task<String> UpdateUser(string id, User user);
        public Task<String> UpdateUserAccount(string id, dynamic user);
        public Task DeleteUser(string id);
        public  Task RemoveUser(string id);
        public Task<string> VerifyAccount(string id);

        public Task<List<Notification>> getNotifications(string user);
        public void updateUser(User user, User updated);
        public Task<string> addAccount(string id, Account account);
    }
}
