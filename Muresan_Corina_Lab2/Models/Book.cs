using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Policy;

namespace Muresan_Corina_Lab2.Models
{
    public class Book
    {
        public int ID { get; set; }

        [Display(Name = "Book Title")]
        [Required(ErrorMessage = "Book Title is required.")]
        [StringLength(150, MinimumLength = 3,
    ErrorMessage = "Book Title must have between 3 and 150 characters.")]
        public string Title { get; set; } = string.Empty;

        [Column(TypeName = "decimal(6, 2)")]
        public decimal Price { get; set; }

        [DataType(DataType.Date)]
        public DateTime PublishingDate { get; set; }

        public int? PublisherID { get; set; }
        public Publisher? Publisher { get; set; }

        public int? AuthorID { get; set; }
        public Author? Author { get; set; } //navigation property

        public ICollection<BookCategory>? BookCategories { get; set; }

        public ICollection<Borrowing>? Borrowings { get; set; }

    }
}
