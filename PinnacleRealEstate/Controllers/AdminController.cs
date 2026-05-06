using ClassLibrary.Interface;
using ClassLibrary.Models;
using Microsoft.AspNetCore.Mvc;

namespace PinnacleRealEstate.Controllers
{
    public class AdminController : Controller
    {
        public readonly iRepository _repo;

        public AdminController(iRepository iRepository)
        {
            this._repo = iRepository;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(AdminUser user)
        {
            var admin = _repo.ValidateAdminUser(user.EmailId, user.Password);

            if (admin != null)
                return RedirectToAction("Index");

            ViewBag.Error = "Invalid credentials";
            return View();
        }

        public IActionResult Index()
        {
            var users = _repo.GetUsersList();
            return View(users);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(UserDetail user)
        {
            if (ModelState.IsValid)
            {
                _repo.AddUserDetail(user);

                return RedirectToAction("Index");
            }

            return View(user);
        }

        public IActionResult Edit(int id)
        {
            var data = _repo.GetUser(id);

            return View(new UserDetail
            {
                Id = data.Id,
                FirstName = data.FirstName,
                LastName = data.LastName,
                EmailId = data.EmailId,
                Max_Budget = data.Max_Budget,
                Phone = data.Phone,
                Location = data.Location,
                Property_Type = data.Property_Type
            });
        }

        [HttpPost]
        public IActionResult Edit(UserDetail user)
        {
            _repo.EditUserDetail(user);

            return RedirectToAction("Index");
        }
    }
}
