using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkup.domain.Entities
{
    public class Chat
    {
        public Guid Id { get; private set; }

        public Guid SenderId { get; private set; }

        public Guid ReceiverId { get; private set; }

        public string Message { get; private set; }

        public DateTime Created_At { get; private set; }




        public Chat(Guid senderId,Guid receiverId,string message)
        {
            this.Id=Guid.NewGuid();
            this.SenderId=senderId;
            this.ReceiverId=receiverId;
            this.Message = message;
            var nepalTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Nepal Standard Time");
            this.Created_At = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, nepalTimeZone);
          

        }
    }
}
