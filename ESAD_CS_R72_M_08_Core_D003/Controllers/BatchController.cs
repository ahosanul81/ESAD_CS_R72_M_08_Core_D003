using ESAD_CS_R72_M_08_Core_D003.Models;
using Microsoft.AspNetCore.Mvc;

namespace ESAD_CS_R72_M_08_Core_D003.Controllers
{
    public class BatchController : Controller
    {
        private readonly TraineeDbContext db;
        public BatchController(TraineeDbContext db)
        {
            this.db = db;
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Create()
        {
            return View();
        }

        // POST : api/Batch/Create
        [HttpPost]
        public IActionResult Create(Batch b)
        {
            if (ModelState.IsValid)
            {
                db.Batches.Add(b);
                db.SaveChanges();
                return RedirectToAction("Index", "Home");
            }
            return NotFound("Something not found");
        }
    }
}
