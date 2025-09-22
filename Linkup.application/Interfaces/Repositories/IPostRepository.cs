using Linkup.domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkup.application.Interfaces.Repositories
{
    public interface IPostRepository
    {
        Task<Post> GetByIdAsync(Guid id);
        Task CreateAsync(Post post);
        Task RemoveAsync(Post post);
    }
}
