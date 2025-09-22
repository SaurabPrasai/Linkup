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
    public class LikeService : ILikeService
    {
        private readonly ILikeRepository _likeRepository;
        private readonly IPostRepository _postRepository;
        public LikeService(ILikeRepository likeRepository,IPostRepository postRepository)
        {
            _likeRepository = likeRepository;
            _postRepository = postRepository;

        }
        public async Task<int> Toggle(string postId, string userId)
        {
          var post=await _postRepository.GetByIdAsync(Guid.Parse(postId));
            if (post == null) throw new Exception("Post not found");

            bool isPostAlredyLikedByUser = await _likeRepository.HasUserLikedAsync(Guid.Parse(postId), Guid.Parse(userId));
            if (!isPostAlredyLikedByUser)
            {
                Like like=new Like(postId, userId);
                post.LikeCount++;
                await _likeRepository.AddLikeAsync(like);
                return post.LikeCount;
            }
            var likeToRemove = await _likeRepository.GetByIdAsync(Guid.Parse(postId));
            post.LikeCount--;
            await _likeRepository.RemoveLikeAsync(likeToRemove);
            return post.LikeCount;
        }
    }
}
