using Microsoft.EntityFrameworkCore;

namespace Library_Web_Repo.Models
{
    public class BorrowRepo : IBorrow
    {
        private readonly My_AppContext c;
        public BorrowRepo(My_AppContext _c)
        {
            c = _c;
        }
        public void AddBorrow(Borrow borrow)
        {
            c.Borrows.Add(borrow);
            c.SaveChanges();

        }

        public void UpdateBorrow(BorrowViewModel VM)
        {

            var existborrow = c.Borrows.Find(VM.Id);
            if (existborrow != null)
            {
                existborrow.Status = VM.Status;
                existborrow.BookId = VM.BookId;
                existborrow.MemberId = VM.MemberId;
                existborrow.BorrowDate = VM.BorrowDate;
                existborrow.ReturnDate = VM.ReturnDate;
                c.SaveChanges();
            }
        }
        public void DeleteBorrow(int id)
        {
            var res = c.Borrows.Find(id);
            if (res != null)
            {
                c.Borrows.Remove(res);
                c.SaveChanges();
            }
        }
        public List<Borrow> GetAllBorrows()
        {
            return c.Borrows
                .Include(x => x.Member)
                .Include(x => x.Book)
                .ToList();
        }
        public Borrow GetBorrowById(int id)
        {
            return c.Borrows
                    .Include(b => b.Book)
                    .Include(b => b.Member)
                    .FirstOrDefault(b => b.BorrowId == id);
        }
    }
}
