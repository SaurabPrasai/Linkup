namespace Linkup.web.ViewModel
{
    public class PostViewModel
    {
        public string? Id { get; set; }
        public string? Content { get; set; }
        public string? UserId { get; set; }

        public string? ImageUrl { get; set; }

        public string? PostImageUrl { get; set; }
        public int LikeCount { get; set; }

        public int CommentCount { get; set; }

        public List<CommentViewModel> Comments { get; set; } = new List<CommentViewModel>();

        public DateTime CreatedAt { get; set; }

        public string? Fullname { get; set; }

        public string? Username { get; set; }
    }
}
