using System.Web.Mvc;
using Arriend_Autos.Repositorio;
using Arriends_Autos.Datos;

namespace Arriends_Autos.Controllers
{
    public class LoginController : Controller
    {
        private readonly UsuarioRepositorio usuarioRepo = new UsuarioRepositorio();

        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Index(string Cedula, string Clave)
        {
            if (string.IsNullOrEmpty(Cedula) || string.IsNullOrEmpty(Clave))
            {
                ViewBag.Error = "Debe ingresar cédula y contraseña.";
                return View();
            }

            var usuario = usuarioRepo.ObtenerUsuarioPorCedula(Cedula);

            if (usuario == null)
            {
                ViewBag.Error = "Usuario no encontrado.";
                return View();
            }

            if (usuario.Clave != Clave)
            {
                ViewBag.Error = "Contraseña incorrecta.";
                return View();
            }

            if (usuario.Estado == false)
            {
                ViewBag.Error = "Usuario inactivo.";
                return View();
            }
            Session["UsuarioId"] = usuario.IdCliente;
            Session["UsuarioNombre"] = usuario.Nombres;
            Session["UsuarioRol"] = usuario.Rol;

            return RedirectToAction("Principal", "Principal");
        }
    }
}
