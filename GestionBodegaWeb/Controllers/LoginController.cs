using Microsoft.AspNetCore.Mvc;

namespace GestionBodegaWeb.Controllers
{
    public class LoginController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Ingresar(string usuario, string password)
        {
            if (usuario == "admin" && password == "1234")
            {
                HttpContext.Session.SetString("usuario", usuario);

                return RedirectToAction("Index", "Dashboard");
            }

            ViewBag.Error = "Usuario o contraseña incorrectos";

            return View("Index");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Index","Dashboard");
        }
    }
}