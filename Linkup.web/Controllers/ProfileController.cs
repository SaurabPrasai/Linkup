using Linkup.domain.Entities;
using Linkup.infrastructure;
using Linkup.web.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;


namespace Linkup.web.Controllers;

[Authorize]
public class ProfileController:Controller
{
    private readonly AppDbContext _context;
    public ProfileController(AppDbContext context)
    {
        _context = context;
    }
    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        var user=await _context.Users.Include(u=>u.Posts).FirstOrDefaultAsync(u=>u.Id.ToString()==userId);

        if(user==null)
        {
            return NotFound();
        }

        var model = new ProfileViewModel
        {
            Fullname = user.Fullname,
            Username = user.Username,
            Email = user.Email,
            ImageUrl=user.ImageUrl,
            Posts = user.Posts.Select(post=>new PostViewModel
            {
                Id = post.Id.ToString(),
                Fullname = user.Fullname,
                Username = user.Username,
                Content = post.Content,
                ImageUrl=post.User.ImageUrl,
                PostImageUrl=post.ImageUrl,
                UserId = post.UserId.ToString(),
                LikeCount = post.LikeCount,
                CommentCount = post.CommentCount,
                CreatedAt=post.CreatedAt
            }).ToList(),
            UserId=user.Id.ToString(),

        };
        

        return View(model);  
    }
    public async Task<IActionResult> Details(string userId)
    {

        var currentUser = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        var user = await _context.Users.Include(u => u.Posts).FirstOrDefaultAsync(u => u.Id == Guid.Parse(userId));
        var model = new ProfileViewModel
        {
            Fullname = user.Fullname,
            Username = user.Username,
            ImageUrl = user.ImageUrl,
            Email = user.Email,
            Posts = user.Posts.Select(post => new PostViewModel
            {
                Id = post.Id.ToString(),
                Fullname = user.Fullname,
                Username = user.Username,
                ImageUrl = post.User.ImageUrl,
                Content = post.Content,
                UserId = post.UserId.ToString(),
                LikeCount = post.LikeCount,
                CommentCount = post.CommentCount,
                CreatedAt = post.CreatedAt
            }).ToList(),
            UserId = user.Id.ToString(),
        };

        var isFriends=await _context.Friendships.AnyAsync(f=>f.UserId.ToString() == userId && currentUser==f.FriendId.ToString());

        if (isFriends)
        {
            model.Status = FriendStatus.ACCEPT;
            return View("Index", model);
            //return Json(model);
        }

     var notification = await _context.Notifications.Where(n => (n.SenderId.ToString() == currentUser && n.ReceiverId.ToString() == userId) || (n.SenderId.ToString() == userId && n.ReceiverId.ToString() == currentUser))
    .Select(n => new NotificationViewModel
    {
        SenderId = n.Sender.Id.ToString(),
        ReceiverId = n.Receiver.Id.ToString(),
        Status = n.Status
    })
    .FirstOrDefaultAsync();

        model.notification = notification;
        return View("Index",model);
        //return Json(model);
    }
}