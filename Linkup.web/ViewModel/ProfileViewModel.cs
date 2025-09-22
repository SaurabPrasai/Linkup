using Linkup.domain.Entities;

namespace Linkup.web.ViewModel
{

    public class NotificationViewModel
    {
        public string  SenderId { get; set; }
        public string ReceiverId { get; set; }

        public FriendStatus Status { get; set; }
    }

    public class ProfileViewModel
    {
        public string Email { get; set; }
        public string Fullname { get; set; }
        public string Username { get; set; }

        public FriendStatus? Status { get; set; }

        public NotificationViewModel? notification { get; set; }
        public string ImageUrl { get; set; }
        public string UserId { get; set; }
        public List<PostViewModel> Posts { get; set; }

    }
}
