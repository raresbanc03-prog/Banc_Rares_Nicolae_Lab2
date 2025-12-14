using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Banc_Rares_Nicolae_Lab2.Data;
using Banc_Rares_Nicolae_Lab2.Models;

namespace Banc_Rares_Nicolae_Lab2.Pages.Books
{
    public class EditModel : BookCategoriesPageModel
    {
        private readonly Banc_Rares_Nicolae_Lab2Context _context;

        public EditModel(Banc_Rares_Nicolae_Lab2Context context)
        {
            _context = context;
        }

        [BindProperty] public Book Book { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync(int? id, string[] selectedCategories)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bookToUpdate = await _context.Book
                .Include(b => b.BookCategories)
                .ThenInclude(bc => bc.Category)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (bookToUpdate == null)
            {
                return NotFound();
            }

            if (await TryUpdateModelAsync<Book>(
                    bookToUpdate,
                    "Book",
                    b => b.Title,
                    b => b.AuthorID,
                    b => b.Price,
                    b => b.PublishingDate,
                    b => b.PublisherID))
            {
                UpdateBookCategories(_context, selectedCategories, bookToUpdate);
                await _context.SaveChangesAsync();
                return RedirectToPage("./Index");
            }

            UpdateBookCategories(_context, selectedCategories, bookToUpdate);
            PopulateAssignedCategoryData(_context, bookToUpdate);
            return Page();
        }
    }
}