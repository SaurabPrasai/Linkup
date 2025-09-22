using Linkup.domain.Entities;

namespace Linkup.web.ViewModel
{
    public class SuggestionViewModel
    {
        public string UserId { get; set; }

        public string FullName { get; set; }
        public string UserName { get; set; }
        public string ImageUrl { get; set; }

        public Notification notification { get; set; }
    }
}
