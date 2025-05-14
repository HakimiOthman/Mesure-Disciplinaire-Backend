using MesureDisciplinaire.Data;
using Microsoft.AspNetCore.SignalR;

namespace MesureDisciplinaire.Hubs
{
    // Notification Logic 
    public class NotificationHub : Hub
    {
        //private readonly DataDbContext _dataDbContext;
        //public async Task askServer( string message ) // this function name is how we will call this fnnction from frontend 
        //{
        //    Console.WriteLine( message );
        //    var authorization = Context.GetHttpContext().Request.Headers["Authorization"].ToString();
        //    Console.WriteLine(" ----------> this is it : " +  authorization);
        //    await Clients.Clients(this.Context.ConnectionId).SendAsync("TransferNotification", "Ahlan Ahlan");
        //}

        //public async Task SendNotification( string message)
        //{
        //    await Clients.All.SendAsync("RecievNotification",message);
        //}

    }
}
