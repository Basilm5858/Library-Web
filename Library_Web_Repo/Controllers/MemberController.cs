using Library_Web_Repo.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Library_Web_Repo.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMember repo;
        public MemberController(IMember _repo)
        {
            repo = _repo;
        }

        // GET: MemberController
        public IActionResult Index()
        {
            var res = repo.GetAllMembers();
            return View(res);
        }

        // GET: MemberController/Details/5
        public IActionResult Details(int id)
        {
            var res = repo.GetMemberById(id);
            if (res == null)
            {
                return NotFound();
            }
            return View(res);
        }

        // GET: MemberController/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: MemberController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Member collection)
        {
            repo.AddMember(collection);
            return RedirectToAction("Index");
        }

        // GET: MemberController/Edit/5
        public IActionResult Edit(int id)
        {
            var res = repo.GetMemberById(id);
            if (res == null)
            {
                return NotFound();
            }
            return View(res);
        }

        // POST: MemberController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Member collection)
        {
            repo.UpdateMember(collection);
            return RedirectToAction(nameof(Index));
        }

        // GET: MemberController/Delete/5
        public IActionResult Delete(int id)
        {
            var res = repo.GetMemberById(id);
            if (res == null)
            {
                return NotFound();
            }
            return View(res);
        }

        // POST: MemberController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, IFormCollection collection)
        {
            repo.DeleteMember(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
