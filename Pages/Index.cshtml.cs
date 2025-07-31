using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Razor_08.Model;

namespace Razor_08.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly MyBlogContext blogContext;

        public IndexModel(ILogger<IndexModel> logger, MyBlogContext _blogContext)
        {
            blogContext = _blogContext;
            _logger = logger;
        }

        public void OnGet()
        {
            var posts = (from a in blogContext.articles
                        orderby a.Created descending
                        select a).ToList();
            ViewData["postd"] = posts;
        }
    }
}
