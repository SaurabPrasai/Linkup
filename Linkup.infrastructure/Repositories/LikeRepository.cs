using Linkup.application.Interfaces.Repositories;
using Linkup.domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkup.infrastructure.Repositories
{
    public class LikeRepository : ILikeRepository
    {
        private readonly AppDbContext _context;

        public LikeRepository(AppDbContext context)
        {
          _context= context;
        }

        public async Task AddLikeAsync(Like like)
        {
           _context.Likes.Add(like);
            await _context.SaveChangesAsync();
        }

        public async Task<Like> GetByIdAsync(Guid postId)
        {
            return await _context.Likes.FirstOrDefaultAsync(l=>l.PostId==postId);
        }

        public async Task<bool> HasUserLikedAsync(Guid postId, Guid userId)
        {
            return await _context.Likes.AnyAsync(l=>l.UserId==userId && l.PostId==postId);
        }

        public async Task RemoveLikeAsync(Like like)
        {
            _context.Likes.Remove(like);
            await _context.SaveChangesAsync();
        }
    }
}
