using Linkup.application.Interfaces.Repositories;
using Linkup.domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkup.infrastructure.Repositories
{
    public class ChatRepository : IChatRepository
    {
        private readonly AppDbContext _context;
        public ChatRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Chat chat)
        {
           _context.Chats.Add(chat);
           await _context.SaveChangesAsync();
        }
    }
}
