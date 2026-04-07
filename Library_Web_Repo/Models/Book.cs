using System.ComponentModel.DataAnnotations;

namespace Library_Web_Repo.Models
{
    public class Book
    {
        [Key]
        public int BookId { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public string Author { get; set; }
        [Required]
        public int AvialableCopies { get; set; }
        public List<Borrow> Borrows { get; set; } = new List<Borrow>();

    }
}
