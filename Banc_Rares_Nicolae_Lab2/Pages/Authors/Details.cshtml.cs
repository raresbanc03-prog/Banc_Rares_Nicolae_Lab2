using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Banc_Rares_Nicolae_Lab2.Models;

namespace Banc_Rares_Nicolae_Lab2.Pages.Authors
{
    public class DetailsModel : PageModel
    {
        private readonly Banc_Rares_Nicolae_Lab2.Data.Banc_Rares_Nicolae_Lab2Context _context;

        public DetailsModel(Banc_Rares_Nicolae_Lab2.Data.Banc_Rares_Nicolae_Lab2Context context)
        {
            _context = context;
        }

        public Author Author { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Author = await _context.Author
                .Include(a => a.Books)
                .FirstOrDefaultAsync(a => a.ID == id);

            if (Author == null)
                return NotFound();

            return Page();
        }
    }
}