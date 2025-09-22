using Linkup.application.Interfaces.Repositories;
using Linkup.application.Interfaces.Services;
using Linkup.domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkup.application.Services
{
    public class NotificationService:INotificationService
    {
         private readonly INotificationRepository _notificationRepository;
         private readonly IFriendshipRepository _friendshipRepository;
        public NotificationService(INotificationRepository notificationRepository,IFriendshipRepository friendshipRepository)
        {
            _notificationRepository = notificationRepository;
            _friendshipRepository = friendshipRepository;
        }

        public async Task CancelFriendRequest(string senderId, string receiverId)
        {
           var notification=await _notificationRepository.GetByIdAsync(Guid.Parse(senderId), Guid.Parse(receiverId));
            await _notificationRepository.RemoveNotificationAsync(notification);
        }

        public Task<FriendStatus> RespondToFriendRequest(string senderId, string receiverId)
        {
            throw new NotImplementedException();
        }

        public async Task<FriendStatus> SendFriendRequest(string senderId, string receiverId)
        {
            Notification notification = new Notification(Guid.Parse(senderId), Guid.Parse(receiverId));
            await _notificationRepository.AddNotificationAsync(notification);
            return FriendStatus.PENDING;

        }
       public async Task<FriendStatus> acceptFriendRequest(string senderId, string receiverId)
        {
            Notification notification = await _notificationRepository.GetByIdAsync(Guid.Parse(senderId), Guid.Parse(receiverId));

            notification.UpdateStatusToAccept();

            Friendship entity1=new Friendship(Guid.Parse(senderId),Guid.Parse(receiverId));
            Friendship entity2=new Friendship(Guid.Parse(receiverId),Guid.Parse(senderId));
            
            await  _friendshipRepository.AddAsync(entity1);
            await _friendshipRepository.AddAsync(entity2);

            await _friendshipRepository.SaveChangesAsync();

            return FriendStatus.ACCEPT;


        }

    }
}
