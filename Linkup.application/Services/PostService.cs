using Linkup.application.Interfaces.Repositories;
using Linkup.application.Interfaces.Services;
using Linkup.domain.Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkup.application.Services
{
    public class PostService : IPostService
    {
        private readonly IPostRepository _postRepository;
        public PostService(IPostRepository postRepository)
        {
            _postRepository = postRepository;
            
        }
       public async Task Create(string content, Guid userId,string? fileName)
        {
          Post post = new Post(content, userId,fileName);
          await _postRepository.CreateAsync(post);

        }

        public async Task Remove(string postId)
        {
            Post post = await _postRepository.GetByIdAsync(Guid.Parse(postId));
            await _postRepository.RemoveAsync(post);
        }
    }
}
