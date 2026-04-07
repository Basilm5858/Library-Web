using Library_Web_Repo.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Library_Web_Repo.Controllers
{
    public class BorrowController : Controller
    {
        private readonly IBorrow borrowRepo;
        private readonly Ibook bookRepo;
        private readonly IMember memberRepo;
        public BorrowController(IBorrow repo, IMember member, Ibook ibook)
        {
            borrowRepo = repo;
            memberRepo = member;
            bookRepo = ibook;
        }

        // GET: BorrowController
        public IActionResult Index()
        {
            var res = borrowRepo.GetAllBorrows();
            return View(res);
        }

        // GET: BorrowController/Details/5
        public IActionResult Details(int id)
        {
            var res = borrowRepo.GetBorrowById(id);
            return View(res);
        }

        // GET: BorrowController/Create
        public IActionResult Create()
        {
            var vm = new BorrowViewModel
            {
                members = memberRepo.GetAllMembers(),
                books = bookRepo.GetAllBooks(),
                BorrowDate = DateOnly.FromDateTime(DateTime.Now),
                ReturnDate = DateOnly.FromDateTime(DateTime.Now)
            };
            return View(vm);
        }

        // POST: BorrowController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(BorrowViewModel borrow)
        {
            var book = bookRepo.GetBookById(borrow.BookId);

            if (book != null && book.AvialableCopies > 0)
            {
                var newBorrow = new Borrow
                {
                    BorrowDate = borrow.BorrowDate,
                    ReturnDate = borrow.ReturnDate,
                    Status = borrow.Status ?? "Borrowed",
                    BookId = borrow.BookId,
                    MemberId = borrow.MemberId
                };

                book.AvialableCopies--;

                borrowRepo.AddBorrow(newBorrow);

            }
            return RedirectToAction(nameof(Index));
        }

        // GET: BorrowController/Edit/5
        public IActionResult Edit(int id )
        {
            var borrow = borrowRepo.GetBorrowById(id);
            if (borrow == null)
            {
                return NotFound();
            }
            var data = new BorrowViewModel
            {
                Id = borrow.BorrowId,
                BookId = borrow.BookId,
                MemberId = borrow.MemberId,
                BorrowDate = borrow.BorrowDate,
                Status = borrow.Status,
                ReturnDate = borrow.ReturnDate,
                books = bookRepo.GetAllBooks(),
                members = memberRepo.GetAllMembers()
            };

            return View(data);
        }

        // POST: BorrowController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, BorrowViewModel collection)
        {
            if (id != collection.Id)
            {
                return NotFound();
            }
            if (collection.Status == "Returned")
            {
                var book = bookRepo.GetBookById(collection.BookId);
                if (book != null)
                {
                    book.AvialableCopies++;
                }
            
            }
            borrowRepo.UpdateBorrow(collection);
            return RedirectToAction(nameof(Index));
        }

        // GET: BorrowController/Delete/5
        public ActionResult Delete(int id)
        {
            
            return View();
        }

        // POST: BorrowController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, BorrowViewModel collection)
        {
            if (id != collection.Id)
            {
                return NotFound();
            }
            if (collection.Status != "Returned")
            {
                var book = bookRepo.GetBookById(collection.BookId);
                if (book != null)
                {
                    book.AvialableCopies++;
                }

            }
            borrowRepo.DeleteBorrow(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
