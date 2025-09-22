namespace Linkup.web.ViewModel
{

    public class MessageViewModel
    {
        public string MessageId { get; set; }
        public string SenderId { get; set; }
        public string Message { get; set; }
        public string ReceiverId { get; set; }

        public DateTime CreatedAt { get; set; }
    }
    public class ChatDetailsPageViewModel
    {
        public string UserId { get; set; }
        public string Fullname { get; set; }

        public string Username { get; set; }

        public string ImageUrl { get; set; }

        public List<MessageViewModel> chats { get; set; }= new List<MessageViewModel>();
    }
}
