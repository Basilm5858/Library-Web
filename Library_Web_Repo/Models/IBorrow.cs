namespace Library_Web_Repo.Models
{
    public interface IBorrow
    {
        List<Borrow> GetAllBorrows();
        Borrow GetBorrowById(int id);
        void AddBorrow(Borrow borrow);
        void UpdateBorrow(BorrowViewModel borrow);
        void DeleteBorrow(int id);
    }
}
