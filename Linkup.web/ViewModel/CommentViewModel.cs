using Linkup.domain.Entities;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Linkup.web.ViewModel
{
    public class CommentViewModel
    {
        public string Id { get; set; }
        public string Content { get; set; }

        public string ImageUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string UserId { get; set; }
        public string Fullname { get; set; }
        public string Username
        {
            get; set;
        }
    }
}

