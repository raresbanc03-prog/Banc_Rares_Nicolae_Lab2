using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Banc_Rares_Nicolae_Lab2.Data;
using Banc_Rares_Nicolae_Lab2.Models;

namespace Banc_Rares_Nicolae_Lab2.Pages.Authors
{
    public class DeleteModel : PageModel
    {
        private readonly Banc_Rares_Nicolae_Lab2.Data.Banc_Rares_Nicolae_Lab2Context _context;

        public DeleteModel(Banc_Rares_Nicolae_Lab2.Data.Banc_Rares_Nicolae_Lab2Context context)
        {
            _context = context;
        }

        [BindProperty] public Author Author { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var author = await _context.Author.FirstOrDefaultAsync(m => m.ID == id);
            if (author == null)
            {
                return NotFound();
            }
            else
            {
                Author = author;
            }
            return Page();
        }
    }
}
