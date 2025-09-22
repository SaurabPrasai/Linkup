using Linkup.infrastructure;
using Linkup.web.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace Linkup.web.Controllers;

[Authorize]
public class SearchController:Controller
{
    private readonly AppDbContext _context;
    public SearchController(AppDbContext context)
    {
        _context = context;
        
    }
    public async Task<IActionResult>  Index(string searchTerm)
    {
        if(string.IsNullOrEmpty(searchTerm))  return View(new SearchPageViewModel {});

        var users = await _context.Users.Where(u => u.Fullname.Contains(searchTerm)||u.Username.Contains(searchTerm))
          .Select(user => new SearchFoundViewModel
          {
              UserId = user.Id.ToString(),
              FullName = user.Fullname,
              UserName = user.Username,
              ImageUrl=user.ImageUrl,
              CreatedAt = user.CreatedAt
          }).ToListAsync();

        var model = new SearchPageViewModel
        {
            SearchFound = users,
            Title=users.Count > 0?$"{users.Count} user found":"No users found"
        };

        return View(model);
    }



 


}