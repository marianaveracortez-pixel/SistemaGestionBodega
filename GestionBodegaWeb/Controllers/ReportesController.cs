using Microsoft.AspNetCore.Mvc;

namespace GestionBodegaWeb.Controllers
{
    public class ReportesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
