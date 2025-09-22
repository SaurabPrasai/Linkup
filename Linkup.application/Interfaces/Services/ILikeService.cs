using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkup.application.Interfaces.Services
{
    public interface ILikeService
    {
        Task<int> Toggle(string postId, string userId);
    }
}
