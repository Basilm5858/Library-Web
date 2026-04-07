using System.ComponentModel.DataAnnotations.Schema;

namespace Library_Web_Repo.Models
{
    public class BorrowViewModel
    {
        public int Id { get; set; }
        public int MemberId { get; set; }
        public int BookId { get; set; }


        public DateOnly BorrowDate { get; set; }

        public DateOnly ReturnDate { get; set; }
        public string Status { get; set; }
        public List<Book> books { get; set; } = new List<Book>();
        public List<Member> members { get; set; } = new List<Member>();

        public Book Book { get; set; }
        public Member Member { get; set; }


    }
}
