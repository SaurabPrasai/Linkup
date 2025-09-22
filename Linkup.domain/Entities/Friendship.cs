using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkup.domain.Entities
{
    public class Friendship
    {
        public Guid Id { get; set; }
        public Guid UserId { get; protected set; }
        public User User { get; protected set; }

        public Guid FriendId { get; protected set; }

        public DateTime CreatedAt { get; protected set; } 

        public Friendship(Guid userId,Guid friendId) {
           this.Id= Guid.NewGuid();
           this.UserId= userId;
           this.FriendId= friendId;
            var nepalTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Nepal Standard Time");
            this.CreatedAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, nepalTimeZone);

        }


    }
}
