using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Banc_Rares_Nicolae_Lab2.Models
{
    public class Book
    {
        public int Id { get; set; }
        [Display(Name = "Book Title")]
        public string? Title { get; set; } = string.Empty;
        public string? Author { get; set; } = string.Empty;
        [Column(TypeName = "decimal(6, 2)")]
        public decimal Price { get; set; }
        
        [DataType(DataType.Date)]
        public DateTime PublishingDate { get; set; }

        public int? PublisherID { get; set; }
        
        public  Publisher? Publisher { get; set; }
    } //navigation property
    }

