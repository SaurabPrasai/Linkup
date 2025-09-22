using Linkup.application.Interfaces.Repositories;
using Linkup.application.Interfaces.Services;
using Linkup.domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkup.application.Services
{
    public class ChatService : IChatService
    {
        private readonly IChatRepository _chatRepository;

        public ChatService(IChatRepository chatRepository)
        {
            _chatRepository = chatRepository;
        }
        public async Task Add(string senderId, string receiverId, string message)
        {
           Chat chat=new Chat(Guid.Parse(senderId),Guid.Parse(receiverId),message);
           await  _chatRepository.AddAsync(chat);
        }
    }
}
