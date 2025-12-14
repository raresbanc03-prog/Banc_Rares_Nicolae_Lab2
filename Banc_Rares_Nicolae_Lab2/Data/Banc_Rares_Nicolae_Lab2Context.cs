using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Banc_Rares_Nicolae_Lab2.Models;

namespace Banc_Rares_Nicolae_Lab2.Data
{
    public class Banc_Rares_Nicolae_Lab2Context : DbContext
    {
        public Banc_Rares_Nicolae_Lab2Context(DbContextOptions<Banc_Rares_Nicolae_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Banc_Rares_Nicolae_Lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Banc_Rares_Nicolae_Lab2.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Banc_Rares_Nicolae_Lab2.Models.Author> Author { get; set; } = default!;
        public DbSet<Banc_Rares_Nicolae_Lab2.Models.Category> Category { get; set; } = default!;
    }
}

