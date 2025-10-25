using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Georgiu_Ligia_Lab2.Data;
using Georgiu_Ligia_Lab2.Models;

namespace Georgiu_Ligia_Lab2.Pages.Categories
{
    public class EditModel : PageModel
    {
        private readonly Georgiu_Ligia_Lab2Context _context;

        public EditModel(Georgiu_Ligia_Lab2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public Category Category { get; set; } = default!;

     
        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Category = await _context.Category.FirstOrDefaultAsync(m => m.ID == id);

            if (Category == null)
            {
                return NotFound();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var categoryToUpdate = await _context.Category.FirstOrDefaultAsync(c => c.ID == id);

            if (categoryToUpdate == null)
            {
                return NotFound();
            }

            if (await TryUpdateModelAsync<Category>(
                categoryToUpdate,
                "Category",
                c => c.CategoryName))
            {
                await _context.SaveChangesAsync();
                return RedirectToPage("./Index");
            }

            return Page();
        }

        private bool CategoryExists(int id)
        {
            return _context.Category.Any(e => e.ID == id);
        }
    }
}
