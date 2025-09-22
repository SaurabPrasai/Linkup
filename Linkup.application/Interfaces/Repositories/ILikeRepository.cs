using Linkup.domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkup.application.Interfaces.Repositories
{
    public interface ILikeRepository
    {
           Task AddLikeAsync(Like like); 
          Task<Like> GetByIdAsync(Guid postId);
        Task RemoveLikeAsync(Like like);
        Task<bool> HasUserLikedAsync(Guid postId, Guid userId);




    }
}
