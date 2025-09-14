using Microsoft.AspNetCore.Mvc;
using finance_cal.Models;

namespace finance_cal.Controllers
{
    public class LoanController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(LoanModel model)
        {
            if (ModelState.IsValid)
            {
                return View("Result", model);
            }

            return View(model);
        }
    }
}
