using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkup.domain.Entities
{
    public class Post
    {
        public Guid Id { get; private set; }
        public string Content { get; private set; }

        public int LikeCount { get;  set; }
        public int CommentCount { get;  set; }

        public string? ImageUrl { get; set; }

        public Guid UserId { get; private set; }
        public User User { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }

        public ICollection<Comment> Comments { get; private set; }= new List<Comment>();





        public Post(string content,Guid userId, string? imageUrl)
        {
            this.Id = Guid.NewGuid();
            SetContent(content);
            this.UserId = userId;
            this.ImageUrl = imageUrl;
            var nepalTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Nepal Standard Time");
            this.CreatedAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, nepalTimeZone);
            this.LikeCount = 0;
            this.CommentCount = 0;
            ImageUrl = imageUrl;
        }



        protected Post() { }

        public void SetContent(string content)
        {
            if (string.IsNullOrWhiteSpace(content) )
            {
                throw new ArgumentException("Content cannot be empty");
            }
            this.Content = content;
        }

    }
}
