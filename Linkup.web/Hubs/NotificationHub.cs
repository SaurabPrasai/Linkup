using Linkup.application.Interfaces.Services;
using Linkup.domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace Linkup.web.Hubs
{
    
    public class NotificationHub : Hub
    {
        private readonly INotificationService _notificationService;

        //public override async Task OnConnectedAsync()
        //{
        //    // Get current user ID from claims
        //    string senderId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        //    Console.WriteLine($"User connected: {senderId}");

        //    await base.OnConnectedAsync();
        //}
        
        public NotificationHub(INotificationService notificationService)
        {
            _notificationService = notificationService;

        }

        public async Task SendFriendRequest(string receiverId)
        {
            string senderId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            FriendStatus status= await _notificationService.SendFriendRequest(senderId, receiverId);
            await Clients.User(receiverId).SendAsync("ReceiveNewFriendRequest",status.ToString(),senderId );
            await Clients.Caller.SendAsync("UpdateButtonStatus", new {receiverId=receiverId,status=status.ToString()});
        }

        public async Task CancelFriendRequest(string receiverId)
        {
            await _notificationService.CancelFriendRequest(Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value, receiverId);
            await Clients.User(receiverId).SendAsync("ReceiveCancelFriendRequest", Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            await Clients.Caller.SendAsync("UpdateButtonStatus", new { receiverId = receiverId, status = "NONE" });
        }

        public async Task acceptFriendRequest(string senderId)
        {
            string receiverId =Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            FriendStatus status=await _notificationService.acceptFriendRequest(senderId, receiverId);
            await Clients.User(senderId).SendAsync("friendRequestAcceptedOnSenderSide",status.ToString(),receiverId);
            await Clients.Caller.SendAsync("friendRequestAcceptedOnReceiverSide", status.ToString(),senderId);
            
        }

        public async Task rejectFriendRequest (string senderId)
        {
            string receiverId =Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            await _notificationService.CancelFriendRequest(senderId, receiverId);
            await Clients.User(senderId).SendAsync("friendRequestRejectedOnSenderSide", receiverId);
            await Clients.Caller.SendAsync("friendRequestRejectedOnReceiverSide",senderId);
        }
    }
}
