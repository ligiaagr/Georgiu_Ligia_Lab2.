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

        public IList<Book> Book { get; set; } = default!;
        public BookData BookD { get; set; }
        public int BookID { get; set; }
        public int CategoryID { get; set; }

        public string TitleSort { get; set; }
        public string AuthorSort { get; set; }

        public string CurrentFilter { get; set; }


        public async Task OnGetAsync(int? id, int? categoryID, int? filterAuthorID, string sortOrder, string
searchString)
        {

            ViewData["AuthorID"] = new SelectList(
                _context.Author
                    .Select(a => new { a.ID, FullName = a.LastName + ", " + a.FirstName })
                    .ToList(),
                "ID",
                "FullName");


            BookD = new BookData();

            TitleSort = String.IsNullOrEmpty(sortOrder) ? "title_desc" : "";
            AuthorSort = sortOrder == "author" ? "author_desc" : "author";

            CurrentFilter = searchString;


            var query = _context.Book
                .Include(b => b.Author)
                .Include(b => b.Publisher)
                .Include(b => b.BookCategories)
                    .ThenInclude(bc => bc.Category)
                .AsNoTracking()
                .AsQueryable();

            if (!String.IsNullOrEmpty(searchString))
            {
                BookD.Books = BookD.Books.Where(s => s.Author.FirstName.Contains(searchString)

          || s.Author.LastName.Contains(searchString)
          || s.Title.Contains(searchString));
            }

                if (filterAuthorID.HasValue)
                {
                    query = query.Where(b => b.AuthorID == filterAuthorID.Value);
                }


            BookD.Books = await query
                .OrderBy(b => b.Title)
                .ToListAsync();


            if (id != null)
            {
                BookID = id.Value;
                Book book = BookD.Books
                    .Where(i => i.ID == id.Value)
                    .SingleOrDefault();

                if (book != null)
                {
                    BookD.Categories = book.BookCategories.Select(s => s.Category);
                }

                switch (sortOrder)
                {
                    case "title_desc":
                        BookD.Books = BookD.Books.OrderByDescending(s =>
    s.Title);
                        break;
                    case "author_desc":
                        BookD.Books = BookD.Books.OrderByDescending(s =>
    s.Author.FullName);
                        break;
                    case "author":
                        BookD.Books = BookD.Books.OrderBy(s =>
              s.Author.FullName);
                        break;
                    default:
                        BookD.Books = BookD.Books.OrderBy(s => s.Title);
                        break;
                }
            }
        }
    }
}