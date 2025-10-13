using System.Web.Mvc;
using Arriends_Autos.Repositorio;

namespace Arriendo_Autos.Controllers
{
    public class AutoController : Controller
    {
        private readonly AutosRepositorio _repositorio;

        public AutoController()
        {
            _repositorio = new AutosRepositorio();
        }

        public ActionResult Detalles(int id)
        {
            var auto = _repositorio.ObtenerAutoPorId(id);
            if (auto == null)
            {
                return HttpNotFound();
            }

            return View(auto);
        }
    }
}