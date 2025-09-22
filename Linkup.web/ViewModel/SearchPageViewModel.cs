using Microsoft.AspNetCore.Mvc;

namespace Linkup.web.ViewModel
{
    public class SearchPageViewModel
    {

        public string Title { get; set; } 
        public List<SearchFoundViewModel> SearchFound { get; set; } = new List<SearchFoundViewModel>();
    }
}
