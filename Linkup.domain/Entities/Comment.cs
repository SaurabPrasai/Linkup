using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkup.domain.Entities
{
    public class Comment
    {
        public Guid Id { get; private set; }
        public string Content { get; private set; }
        public Guid UserId { get; private set; }
        public Guid PostId { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }
        public User User { get; private  set; }
        public Post Post { get; private  set; }

        public Comment(string userId,string postId,string content)
        {
            this.Id = Guid.NewGuid();
            this.Content = content;
            this.UserId = Guid.Parse(userId);
            this.PostId = Guid.Parse(postId);
            var nepalTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Nepal Standard Time");
            this.CreatedAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, nepalTimeZone);
            this.UpdatedAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, nepalTimeZone);

        }

        protected Comment() { }
    }
}
