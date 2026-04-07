using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Library_Web_Repo.Models
{
    public class Borrow
    {
        [Key]
        public int BorrowId { get; set; }
        [Required]
        public DateOnly BorrowDate { get; set; }
        [Required]
        public DateOnly ReturnDate { get; set; }
        [Required]
        public string Status { get; set; }


        public Book Book { get; set; }
        [ForeignKey("Book")]
        public int BookId { get; set; }

        public Member Member { get; set; }
        [ForeignKey("Member")]
        public int MemberId { get; set; }
    }
}
