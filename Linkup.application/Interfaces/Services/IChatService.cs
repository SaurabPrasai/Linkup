using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkup.application.Interfaces.Services
{
    public interface IChatService
    {
        Task Add(string senderId, string receiverId, string message);
    }
}
