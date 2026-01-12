using System.ComponentModel.DataAnnotations;

namespace Muresan_Corina_Lab2.Models
{
    public class Member
    {
        public int ID { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Adress { get; set; }
        public string? Email { get; set; }
        [Display(Name = "Phone")]
        [Required(ErrorMessage = "Phone is required.")]
        [RegularExpression(@"^0\d{9}$",
     ErrorMessage = "Phone number must start with 0 and have exactly 10 digits (ex: 07XXXXXXXX).")]
        public string Phone { get; set; } = string.Empty;

        [Display(Name = "Full Name")]
        public string? FullName
        {
            get { return FirstName + " " + LastName; }
        }

        public ICollection<Borrowing>? Borrowings { get; set; }
    }
}
