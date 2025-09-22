using Linkup.application.Interfaces.Services;
using Linkup.infrastructure;
using Linkup.web.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Linkup.web.Controllers
{
    public class CommentController : Controller
    {

        private readonly AppDbContext _context;
        private readonly ICommentService _commentService;
        public CommentController(AppDbContext context,ICommentService commentService)
        {
            _context = context;
            _commentService = commentService;
        }

        [HttpPost]
        public async Task<IActionResult>  CreateComment(PostDetailsViewModel vModel)
        {
            if (!ModelState.IsValid)
            {
               

                var post = await _context.Posts.Include(p => p.Comments).ThenInclude(c => c.User).Where(p => vModel.NewComment.PostId == p.Id.ToString()).Select(post => new PostViewModel
                {
                    Id = post.Id.ToString(),
                    UserId = post.UserId.ToString(),
                    Content = post.Content,
                    Fullname = post.User.Fullname,
                    Username = post.User.Username,
                    ImageUrl=post.User.ImageUrl,
                    LikeCount = post.LikeCount,
                    CommentCount = post.CommentCount,
                    Comments = post.Comments.Select(c => new CommentViewModel
                    {
                        Id = c.Id.ToString(),
                        Content = c.Content,
                        CreatedAt = c.CreatedAt,
                        UpdatedAt = c.UpdatedAt,
                        UserId = c.UserId.ToString(),
                        ImageUrl = post.User.ImageUrl,
                        Fullname = c.User.Fullname,
                        Username = c.User.Username
                    }).ToList()
                }).FirstOrDefaultAsync();


                if (post == null)
                {
                    return NotFound();
                }

                var model = new PostDetailsViewModel
                {
                    PostDetails = post
                };

                return View("~/Views/Post/Details.cshtml", model);

            }
            await _commentService.Create(vModel.NewComment.UserId, vModel.NewComment.PostId,vModel.NewComment.Content );
            return RedirectToAction("Details", "Post", new { id = vModel.NewComment.PostId } );
        }
    }
}
