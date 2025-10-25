using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Georgiu_Ligia_Lab2.Data;
using Georgiu_Ligia_Lab2.Models;

namespace Georgiu_Ligia_Lab2.Pages.Books
{
    public class DetailsModel : PageModel
    {
        private readonly Georgiu_Ligia_Lab2.Data.Georgiu_Ligia_Lab2Context _context;

        public DetailsModel(Georgiu_Ligia_Lab2.Data.Georgiu_Ligia_Lab2Context context)
        {
            _context = context;
        }

        public Book Book { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }


            Book = await _context.Book
                .Include(b => b.Author)                    
                .Include(b => b.Publisher)                 
                .Include(b => b.BookCategories)           
                    .ThenInclude(bc => bc.Category)        
                .FirstOrDefaultAsync(m => m.ID == id);

            if (Book == null)
            {
                return NotFound();
            }

            return Page();
        }
    }
}