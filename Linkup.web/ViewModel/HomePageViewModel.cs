using System.ComponentModel.DataAnnotations;

namespace Linkup.web.ViewModel
{
    public class NewPostViewModel
    {
        [Required(ErrorMessage = "Content body is required")]
        public string Content { get; set; }
    }

    public class HomePageViewModel
    {
        public List<PostViewModel> Posts { get; set; } = new List<PostViewModel>();
        public NewPostViewModel NewPost { get; set; } = new ();
    }
}
