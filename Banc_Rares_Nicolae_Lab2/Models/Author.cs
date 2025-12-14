using System.Collections.Generic;
namespace Banc_Rares_Nicolae_Lab2.Models
{
    public class Author
    {
        public int ID { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;
        public string FullName => FirstName + " " + LastName;

        // NAVIGATION
        public ICollection<Book>? Books { get; set; }
    }
}