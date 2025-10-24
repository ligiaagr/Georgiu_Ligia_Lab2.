using Georgiu_Ligia_Lab2.Data;
using Georgiu_Ligia_Lab2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Georgiu_Ligia_Lab2.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly Georgiu_Ligia_Lab2.Data.Georgiu_Ligia_Lab2Context _context;

        public IndexModel(Georgiu_Ligia_Lab2.Data.Georgiu_Ligia_Lab2Context context)
        {
            _context = context;
        }

        public IList<Book> Book { get;set; } = default!;

        public async Task OnGetAsync(int? filterAuthorID)
        {
            Book = await _context.Book
            .Include(b=>b.Publisher)
            .ToListAsync();

            ViewData["AuthorID"] = new SelectList(_context.Author
                .Select(a => new { a.ID, FullName = a.LastName + ", " + a.FirstName })
                .ToList(), "ID", "FullName");

            var query = _context.Book.Include(b => b.Publisher).Include(b => b.Author).AsQueryable();

            if (filterAuthorID.HasValue)
            {
                query = query.Where(b => b.AuthorID == filterAuthorID.Value);
            }

            Book = await query.ToListAsync();
        
    }
     
    }
}
