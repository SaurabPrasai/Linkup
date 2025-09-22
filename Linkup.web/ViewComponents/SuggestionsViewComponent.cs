using Linkup.domain.Entities;
using Linkup.infrastructure;
using Linkup.web.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Linkup.web.ViewComponents
{
    [Authorize]
    public class SuggestionsViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;

        public SuggestionsViewComponent(AppDbContext context)
        {
            _context = context;
        }
        //public IActionResult Index()
        //{
        //    return View();
        //}

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var userId = (User as ClaimsPrincipal)?.FindFirstValue(ClaimTypes.NameIdentifier);
            var currentUserId = Guid.Parse(userId);

            // Step 1: Get IDs of friends of current user
            var friendIds = await _context.Friendships
                .Where(f => f.UserId == currentUserId)
                .Select(f => f.FriendId)
                .ToListAsync();

            // Step 2: Get 4 random users who are not current user and not friends
            var users = await _context.Users
                .Where(u => u.Id != currentUserId && !friendIds.Contains(u.Id))
                .OrderBy(u => Guid.NewGuid())
                .Take(4)
                .Select(u => new SuggestionViewModel
                {
                    UserId = u.Id.ToString(),
                    FullName = u.Fullname,
                    UserName = u.Username,
                    ImageUrl = u.ImageUrl,
                    notification = null // fill later
                })
                .ToListAsync();

            // Step 3: Get notifications between current user and those 4 users
            var userGuids = users.Select(u => Guid.Parse(u.UserId)).ToList();

            var notifications = await _context.Notifications
                .Where(n =>
                    (n.SenderId == currentUserId && userGuids.Contains(n.ReceiverId)) ||
                    (n.ReceiverId == currentUserId && userGuids.Contains(n.SenderId)))
                .GroupBy(n => n.SenderId == currentUserId ? n.ReceiverId : n.SenderId)
                .Select(g => g.OrderByDescending(n => n.CreatedAt).First())
                .ToListAsync();

            // Step 4: Attach notifications to the users in memory
            foreach (var user in users)
            {
                user.notification = notifications.FirstOrDefault(n =>
                    (n.SenderId == currentUserId && n.ReceiverId.ToString() == user.UserId) ||
                    (n.ReceiverId == currentUserId && n.SenderId.ToString() == user.UserId));
            }

            return View(users);
        }


    }


}