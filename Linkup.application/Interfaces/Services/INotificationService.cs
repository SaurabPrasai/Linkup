using Linkup.domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkup.application.Interfaces.Services
{
    public interface INotificationService
    {
        Task<FriendStatus> SendFriendRequest(string senderId,string receiverId);
        Task<FriendStatus> RespondToFriendRequest(string senderId, string receiverId);

        Task<FriendStatus> acceptFriendRequest(string senderId,string receiverId);
        Task CancelFriendRequest(string senderId, string receiverId);
    }
}
