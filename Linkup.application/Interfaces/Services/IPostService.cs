using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkup.application.Interfaces.Services
{
    public interface IPostService
    {
        Task Create(string content, Guid userId,string? fileName);

        Task Remove(string postId);
    }
}
