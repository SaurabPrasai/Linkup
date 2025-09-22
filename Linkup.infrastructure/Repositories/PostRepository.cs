using Linkup.application.Interfaces.Repositories;
using Linkup.domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkup.infrastructure.Repositories
{
    public class PostRepository:IPostRepository
    {   
        private readonly AppDbContext _context;
        public PostRepository(AppDbContext context)
        {
            _context = context;
        }

      public async Task CreateAsync(Post post)
        {
           _context.Posts.Add(post);
            await _context.SaveChangesAsync();
        }

        public async Task<Post> GetByIdAsync(Guid id)
        {
           Post post= await _context.Posts.FindAsync(id);
            return post;
        }

        public async Task RemoveAsync(Post post)
        {
            _context.Posts.Remove(post);
            await _context.SaveChangesAsync();
        }
    }
}
