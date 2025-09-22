using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkup.domain.Entities
{
    public class VerificationToken
    {
        public Guid TokenId { get; private set; }
        public Guid UserId { get; private set; }

        public User User { get; private set; }

        public VerificationToken(Guid userId)
        {
            this.TokenId = Guid.NewGuid();
            this.UserId = userId;
        }


    }
}
