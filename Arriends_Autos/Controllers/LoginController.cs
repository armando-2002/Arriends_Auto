using System.Web.Mvc;

namespace Arriends_Autos.Controllers
{
    public class LoginController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Index(string username, string password)
        {
            // Validación simple (puedes reemplazar con tu base de datos)
            if (!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password))
            {
                // Aquí puedes agregar tu lógica de usuario y contraseña
                // Por ahora, siempre redirige a Home/Index
                return RedirectToAction("Principal", "Principal");
            }
            else
            {
                ViewBag.Error = "Usuario o contraseña incorrectos.";
                return View();
            }
        }
    }
}
