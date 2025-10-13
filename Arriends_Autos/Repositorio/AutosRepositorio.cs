using Arriends_Autos.Datos;
using System.Collections.Generic;
using System.Linq;

namespace Arriends_Autos.Repositorio
{
    public class AutosRepositorio
    {
        private readonly ArriendoAutosContext context;

        public AutosRepositorio()
        {
            context = new ArriendoAutosContext();
        }

        public List<Autos> ObtenerAutosDisponibles()
        {
            return context.Autos.Where(a => a.Disponible == true).ToList();
        }

        public Autos ObtenerAutoPorId(int id)
        {
            return context.Autos.FirstOrDefault(a => a.IdAuto == id);
        }

        public Autos CrearAuto(Autos auto)
        {
            context.Autos.Add(auto);
            context.SaveChanges();
            return auto;
        }

        public bool ActualizarAuto(Autos auto)
        {
            var existente = context.Autos.Find(auto.IdAuto);
            if (existente == null) return false;

            context.Entry(existente).CurrentValues.SetValues(auto);
            return context.SaveChanges() > 0;
        }

        public bool EliminarAuto(int id)
        {
            var auto = context.Autos.Find(id);
            if (auto == null) return false;

            auto.Disponible = false;
            return context.SaveChanges() > 0;
        }
    }
}
