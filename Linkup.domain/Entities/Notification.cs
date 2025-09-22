using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace Linkup.domain.Entities
{
    public enum FriendStatus
    {
       ACCEPT,
       PENDING,
       REJECT
    }

    public class Notification
    {
        public Guid Id { get; private set; }
        public Guid SenderId { get; private set; }
        public User Sender { get; private set; }
        public Guid ReceiverId { get; private set; }

        public User Receiver { get; private set; }

        public FriendStatus Status { get; private set; }
        public DateTime CreatedAt { get; private set; }

        public Notification(Guid senderId,Guid receiverId,FriendStatus status=FriendStatus.PENDING) {
            this.Id = Guid.NewGuid();
            this.SenderId = senderId;
            this.ReceiverId = receiverId;
            this.Status = status;
            var nepalTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Nepal Standard Time");
            this.CreatedAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, nepalTimeZone);

        }

        public void UpdateStatusToAccept()
        {
            Status = FriendStatus.ACCEPT;
        }

    }
}
