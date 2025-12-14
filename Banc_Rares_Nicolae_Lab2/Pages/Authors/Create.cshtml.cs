using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Banc_Rares_Nicolae_Lab2.Models;

namespace Banc_Rares_Nicolae_Lab2.Pages.Authors
{
    public class CreateModel : PageModel
    {
        private readonly Banc_Rares_Nicolae_Lab2.Data.Banc_Rares_Nicolae_Lab2Context _context;

        public CreateModel(Banc_Rares_Nicolae_Lab2.Data.Banc_Rares_Nicolae_Lab2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public Author Author { get; set; }

        public IActionResult OnGet()
        {
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Author.Add(Author);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}