using ESAD_CS_R72_M_08_Core_D003.Models;
using ESAD_CS_R72_M_08_Core_D003.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ESAD_CS_R72_M_08_Core_D003.Controllers
{
    public class HomeController : Controller
    {
        private readonly TraineeDbContext db;
        public HomeController(TraineeDbContext db)
        {
            this.db = db;
        }
        public IActionResult Index(int SelectedBatch = 0)
        {

            BatchViewModel bv = new BatchViewModel()
            {
                SelectedBatch = SelectedBatch,
                Batches = db.Batches.ToList(),
                Trainees = db.Trainees.Where(x => x.BatchId == SelectedBatch).ToList() 
            };
            if (SelectedBatch == 0)
            {

                bv.Trainees = db.Trainees.ToList();
            }
           
            return View(bv);
        }
    }
}
