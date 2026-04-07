using Microsoft.EntityFrameworkCore;

namespace Library_Web_Repo.Models
{
    public class My_AppContext : DbContext
    {
        public My_AppContext(DbContextOptions<My_AppContext> options) : base(options)
        {
        }
        public DbSet<Book> Books { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Borrow> Borrows { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Borrow>()
                 .HasOne(b => b.Book)
                 .WithMany(b => b.Borrows)
                 .HasForeignKey(b => b.BookId);
            modelBuilder.Entity<Borrow>()
                .HasOne(x => x.Member)
                .WithMany(x => x.Borrows)
                .HasForeignKey(x => x.MemberId);
        }

    }
}
