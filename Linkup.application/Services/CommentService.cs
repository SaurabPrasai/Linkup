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
    public class CommentService : ICommentService
    {
        private readonly IPostRepository _postRepository;
        private readonly ICommentRepository _commentRepository;
        public CommentService(ICommentRepository commentRepository,IPostRepository postRepository)
        {   
            _commentRepository = commentRepository;
            _postRepository = postRepository;
        }
        public async Task Create(string userId,string postId,string content)
        {
            Post post=await _postRepository.GetByIdAsync(Guid.Parse(postId));
            post.CommentCount += 1;
            Comment comment=new Comment(userId.ToString(), postId.ToString(), content);
            await _commentRepository.CreateAsync(comment);
        }
    }
}
