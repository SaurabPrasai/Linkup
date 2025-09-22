using Linkup.application.Interfaces.Services;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;


namespace Linkup.web.Hubs
{
    public class ChatHub:Hub
    {
        private readonly IChatService _chatService;
        public ChatHub(IChatService chatService)
        {
            _chatService = chatService;
        }

        public async Task SendMessage(string msg,string receiverId)
        {
            string currentUserId = Context.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(currentUserId))
                throw new Exception("User not authenticated");
            await _chatService.Add(currentUserId, receiverId, msg);

            //This is the time that both sender and receiver receive
            await Clients.Caller.SendAsync("OnMessageSend",new {
           senderId = currentUserId,
          message = msg,
          timestamp = DateTime.Now
      });
            await Clients.Users(receiverId)
      .SendAsync("OnReceiveMessage", new
      {
          receiverId = receiverId,
          message = msg,
          timestamp = DateTime.Now
      });


        }
    }
}
