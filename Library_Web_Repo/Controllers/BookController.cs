using Library_Web_Repo.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Library_Web_Repo.Controllers
{
    public class BookController : Controller
    {
        private readonly Ibook repo;
        public BookController(Ibook repo)
        {
            this.repo = repo;
        }
        // GET: BookController
        public IActionResult Index()
        {
            var res = repo.GetAllBooks();
            return View(res);
        }

        // GET: BookController/Details/5
        public IActionResult Details(int id)
        {
            var res = repo.GetBookById(id);
            if (res == null)
            {
                return NotFound();
            }
            return View(res);
        }

        // GET: BookController/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: BookController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Book collection)
        {
            repo.AddBook(collection);
            return RedirectToAction(nameof(Index));
        }

        // GET: BookController/Edit/5
        public IActionResult Edit(int id)
        {
            var res = repo.GetBookById(id);
            return View(res);
        }

        // POST: BookController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Book collection)
        {
            repo.UpdateBook(collection);
            return RedirectToAction(nameof(Index));
        }

        // GET: BookController/Delete/5
        public IActionResult Delete(int id)
        {
            var res = repo.GetBookById(id);
            return View(res);
        }

        // POST: BookController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            repo.DeleteBook(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
