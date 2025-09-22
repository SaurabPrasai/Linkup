using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Linkup.web.ViewModel
{

    public class NewCommentViewModel
    {
        public string PostId { get; set; }

        [Required(ErrorMessage = "Comment body is required")]
        public string Content { get; set; }

        public string UserId { get; set; }
    }

    public class PostDetailsViewModel 
    {
        public PostViewModel PostDetails { get; set; }= new ();


        public NewCommentViewModel NewComment { get; set; } = new ();


    }
}
