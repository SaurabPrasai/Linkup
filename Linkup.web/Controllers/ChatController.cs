using Linkup.infrastructure;
using Linkup.web.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Linkup.web.Controllers;

[Authorize]
public class ChatController:Controller
{
    private readonly AppDbContext _context;
    public ChatController(AppDbContext context)
    {
        _context = context;
    }
    public async Task<IActionResult> Index()
    {
        string currentUserId=User.FindFirstValue(ClaimTypes.NameIdentifier);

        var friends = await _context.Friendships.Where(f => f.FriendId == Guid.Parse(currentUserId)).Select(f => new FriendViewModel
        {
            FriendshipId = f.Id.ToString(),
            FriendId=f.UserId.ToString(),
            ImageUrl=f.User.ImageUrl,
            FriendName=f.User.Fullname
        })
        .ToListAsync();

        var model = new ChatPageViewModel
        {
            friends = friends
        };
        //return Json(model);
        return View(model);
    }

    public async Task<IActionResult> Details(string id)
    {
        string currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (currentUserId == null)
        {
            return NotFound();
        }

        var receiver=await _context.Users.FindAsync(Guid.Parse(id));

        var chats=await _context.Chats.OrderBy(c=>c.Created_At).Where(c=>(c.SenderId==Guid.Parse(currentUserId) && c.ReceiverId==Guid.Parse(id))|| (c.SenderId==Guid.Parse(id) && c.ReceiverId == Guid.Parse(currentUserId))).Select(c => new MessageViewModel
        {
            MessageId=c.Id.ToString(),
            SenderId=c.SenderId.ToString(),
            ReceiverId=c.ReceiverId.ToString(),
            Message=c.Message,
            CreatedAt=c.Created_At
        }).ToListAsync();

        var model = new ChatDetailsPageViewModel
        {
            UserId=id,
            Fullname=receiver.Fullname,
            Username=receiver.Username,
            ImageUrl=receiver.ImageUrl,
            chats = chats,

        };

   
        return View(model);
    }
}