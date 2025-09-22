using Linkup.application.Interfaces.Repositories;
using Linkup.domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkup.infrastructure.Repositories
{
    public class FriendshipRepository:IFriendshipRepository
    {
        private readonly AppDbContext _context;
        public FriendshipRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Friendship entity)
        {
            _context.Friendships.Add(entity);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
