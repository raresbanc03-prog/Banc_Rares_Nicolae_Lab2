using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Banc_Rares_Nicolae_Lab2.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public DateTime PublishingDate { get; set; }
        
        public int AuthorID { get; set; }     // FK
        public Author? Author { get; set; } 

        // Foreign key către Publisher
        public int PublisherID { get; set; }
        public Publisher? Publisher { get; set; }
        public ICollection<BookCategory>? BookCategories { get; set; }

        
        
    }
}