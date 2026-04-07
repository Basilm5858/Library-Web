using System.ComponentModel.DataAnnotations;

namespace Library_Web_Repo.Models
{
    public class Member
    {
        [Key]
        public int MemberId { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Email { get; set; }
        public List<Borrow> Borrows { get; set; } = new List<Borrow>();
    }
}
