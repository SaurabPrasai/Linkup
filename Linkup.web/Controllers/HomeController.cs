using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Linkup.web.Models;
using Microsoft.AspNetCore.Authorization;
using Linkup.infrastructure;
using Linkup.web.ViewModel;
using Microsoft.EntityFrameworkCore;

namespace Linkup.web.Controllers;



[Authorize]
public class HomeController : Controller
{
    private readonly AppDbContext _context;
    public HomeController(AppDbContext context)
    {
        _context = context;
    }


    public async Task<IActionResult> Index()
    {
        var posts =await _context.Posts.OrderByDescending(p=>p.CreatedAt).Select(post => new PostViewModel
        {
            Id = post.Id.ToString(),
            UserId = post.UserId.ToString(),
            Content = post.Content,
            Fullname = post.User.Fullname,
            ImageUrl=post.User.ImageUrl,
            PostImageUrl = post.ImageUrl,
            CommentCount =post.CommentCount,
            LikeCount = post.LikeCount,
            Username = post.User.Username,
            CreatedAt=post.CreatedAt,
        }).ToListAsync();

        var model= new HomePageViewModel
        {
            Posts = posts
          
        };
        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}