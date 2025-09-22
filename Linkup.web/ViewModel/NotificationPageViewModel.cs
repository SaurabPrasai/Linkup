using Linkup.domain.Entities;

namespace Linkup.web.ViewModel
{
    public class NotificationPageViewModel
    {
        public string SenderId { get; set; }
        public string SenderName { get; set; }

        public string ReceiverName { get; set; }

        public FriendStatus Status { get; set; }

        public string ReceiverId { get; set; }


    }
}
