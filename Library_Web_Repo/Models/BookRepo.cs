namespace Library_Web_Repo.Models
{
    public class BookRepo : Ibook
    {
        private readonly My_AppContext c;
        public BookRepo(My_AppContext _c)
        {
            c = _c;
        }
        public List<Book> GetAllBooks()
        {
            return c.Books.ToList();
        }
        public Book GetBookById(int id)
        {
            return c.Books.Find(id);
        }

        public void AddBook(Book book)
        {
            c.Books.Add(book);
            c.SaveChanges();
        }
        public void UpdateBook(Book book)
        {
            c.Books.Update(book);
            c.SaveChanges();
        }
        public void DeleteBook(int id)
        {
            var res = c.Books.Find(id);
            if (res != null)
            {
                c.Books.Remove(res);
                c.SaveChanges();
            }
        }
    }
}
