using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkup.domain.Entities
{
    public class Like
    {
        public Guid Id { get; private set; }
        public Guid PostId { get; private set; }

        public Guid UserId { get; private set; }


        public User User { get; private set; }

        public Post Post { get; private set; }

        public DateTime LikedAt { get; private set; }

        public Like(string postId,string userId)
        {
            Id=Guid.NewGuid();
            this.PostId=Guid.Parse(postId);
            this.UserId=Guid.Parse(userId);
            var nepalTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Nepal Standard Time");
            this.LikedAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, nepalTimeZone);
        }
        protected Like() { }

    }
}
