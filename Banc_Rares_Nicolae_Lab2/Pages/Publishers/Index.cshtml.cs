using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Banc_Rares_Nicolae_Lab2.Data;
using Banc_Rares_Nicolae_Lab2.Models;

namespace Banc_Rares_Nicolae_Lab2.Pages.Publishers
{
    public class IndexModel : PageModel
    {
        private readonly Banc_Rares_Nicolae_Lab2.Data.Banc_Rares_Nicolae_Lab2Context _context;

        public IndexModel(Banc_Rares_Nicolae_Lab2.Data.Banc_Rares_Nicolae_Lab2Context context)
        {
            _context = context;
        }

        public IList<Publisher> Publisher { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Publisher = await _context.Publisher.Include(b =>b.PublisherName).ToListAsync();
        }
    }
}
