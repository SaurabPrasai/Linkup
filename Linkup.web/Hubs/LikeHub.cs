using Linkup.application.Interfaces.Repositories;
using Linkup.application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace Linkup.web.Hubs
{
    public class LikeHub :Hub
    {
        private readonly ILikeService _likeService;

        public LikeHub(ILikeService likeService)
        {
            _likeService = likeService;
        }

        public async Task ToggleLike(string postId,string userId)
        {
           int likeCount=await _likeService.Toggle(postId, userId);
            await Clients.All.SendAsync("ReceiveLikeUpdate", postId, likeCount);
        }

    }
}
