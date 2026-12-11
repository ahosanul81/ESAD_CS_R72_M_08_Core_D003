using ESAD_CS_R72_M_08_Core_D003.Models;
using Microsoft.AspNetCore.Mvc;

namespace ESAD_CS_R72_M_08_Core_D003.Controllers
{
    public class TraineeController : Controller
    {
        private readonly TraineeDbContext db;
        public TraineeController(TraineeDbContext db)
        {
            this.db = db;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Create()
        {
            ViewBag.Batches = db.Batches.ToList();
            return View();
        }
        [HttpPost]
        public IActionResult Create(Trainee t)
        {
            if (ModelState.IsValid)
            {
                db.Trainees.Add(t);
                db.SaveChanges();
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

    }
}
