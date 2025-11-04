using Linkup.application.Interfaces.Services;
using Linkup.infrastructure;
using Linkup.web.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Linkup.web.Controllers
{

    [Authorize]
    public class PostController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IPostService _postService;

        public PostController(AppDbContext context,IPostService postService)
        {
            _context = context;
            _postService = postService;

        }

        [HttpPost]
        public async Task<IActionResult> CreatePost(HomePageViewModel vModel)
        {

            if (!ModelState.IsValid)
            {
              
                var posts = await _context.Posts.OrderByDescending(p => p.CreatedAt).Select(post => new PostViewModel
                {
                    Id = post.Id.ToString(),
                    UserId = post.UserId.ToString(),
                    Content = post.Content,
                    Fullname = post.User.Fullname,
                    ImageUrl=post.User.ImageUrl,
                    PostImageUrl=post.ImageUrl,
                    Username = post.User.Username,
                    LikeCount=post.LikeCount,
                    CommentCount=post.CommentCount
                }).ToListAsync();

                var model = new HomePageViewModel
                {
                    Posts = posts
                
                };
                return View("~/Views/Home/Index.cshtml", model);
            }
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if(vModel.NewPost.Image!=null && vModel.NewPost.Image.Length>0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var extension = Path.GetExtension(vModel.NewPost.Image.FileName);
                var uniqueFileName = Guid.NewGuid().ToString() + extension;

                var file = Path.Combine(uploadsFolder, uniqueFileName);

                using var stream = new FileStream(file, FileMode.Create);
                await vModel.NewPost.Image.CopyToAsync(stream);
                await _postService.Create(vModel.NewPost.Content, Guid.Parse(userId), uniqueFileName);

            }
            else
            {
                await _postService.Create(vModel.NewPost.Content, Guid.Parse(userId), null);
            }

                return RedirectToAction("Index", "Home");
        }



        public async Task<IActionResult> Details(string id)
        {

            var post=await _context.Posts.Include(p=>p.Comments).ThenInclude(c=>c.User).Where(p=>p.Id.ToString()==id).Select(post => new PostViewModel
            {
                Id = post.Id.ToString(),
                UserId = post.UserId.ToString(),
                Content = post.Content,
                Fullname = post.User.Fullname,
                Username = post.User.Username,
                ImageUrl=post.User.ImageUrl,
                PostImageUrl=post.ImageUrl,
                LikeCount =post.LikeCount,
                CommentCount=post.CommentCount,
                Comments=post.Comments.Select(c=>new CommentViewModel
                {
                    Id=c.Id.ToString(),
                    Content=c.Content,
                    CreatedAt=c.CreatedAt,
                    UpdatedAt=c.UpdatedAt,
                    UserId=c.UserId.ToString(),
                    ImageUrl=c.User.ImageUrl,
                    Fullname =c.User.Fullname,
                    Username=c.User.Username
                }).ToList()
            }).FirstOrDefaultAsync();



            if (post == null)
            {
                return NotFound();
            }

            var model= new PostDetailsViewModel
            {
                PostDetails = post,
                NewComment = new NewCommentViewModel
                {
                    PostId = post.Id,
                    UserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                }
            };

            return View(model);

        }

        public async Task<IActionResult> Delete(string id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var post = await _context.Posts.FirstOrDefaultAsync(p => p.Id.ToString() == id && p.UserId.ToString() == userId);
            if (post == null)
            {
                return NotFound();
            }
          _postService.Remove(id);
         return RedirectToAction("Index", "Profile");
        }



    }
}
