using Linkup.domain.Entities;
using Linkup.infrastructure;
using Linkup.web.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;


namespace Linkup.web.Controllers;

[Authorize]
public class NotificationController:Controller
{
    private readonly AppDbContext _context;
    public NotificationController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        string currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var notifications = await _context.Notifications.Where(n => n.SenderId.ToString() == currentUserId || n.ReceiverId.ToString() == currentUserId).Select(n => new NotificationPageViewModel
        {
           SenderId=n.SenderId.ToString(),
           ReceiverId=n.ReceiverId.ToString(),
           SenderName=n.Sender.Fullname,
           ReceiverName=n.Receiver.Fullname,
           Status=n.Status
        }).ToListAsync();

        return View(notifications); 
    }
}