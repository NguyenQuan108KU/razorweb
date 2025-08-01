using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Razor_08.Model;

namespace Razor_08.Pages_Blog
{
    public class IndexModel : PageModel
    {
        private readonly Razor_08.Model.MyBlogContext _context;

        public IndexModel(Razor_08.Model.MyBlogContext context)
        {
            _context = context;
        }

        public IList<Article> Article { get;set; } = default!;
        public const int ITEMS_PER_PAGE = 10;
        [BindProperty(SupportsGet =true, Name ="p")]
        public int currentPage {  get; set; }
        public int countPages {  get; set; }

        public async Task OnGetAsync(string SerachString)
        {
            //Article = await _context.articles.ToListAsync();
            int totalArticle = await _context.articles.CountAsync();
            countPages = totalArticle / ITEMS_PER_PAGE;

            if (currentPage < 1)
                currentPage = 1;
            if (currentPage > countPages)
                currentPage = countPages;

            var qr = (from a in _context.articles
                     orderby a.Created descending
                     select a)
                     .Skip((currentPage - 1) * ITEMS_PER_PAGE)
                     .Take(ITEMS_PER_PAGE); 
            if(!String.IsNullOrEmpty(SerachString))
            {
                Article = qr.Where(a => a.Title.Contains(SerachString)).ToList();
            }
            else
            {
                Article = await qr.ToListAsync();
            }
        }
    }
}
