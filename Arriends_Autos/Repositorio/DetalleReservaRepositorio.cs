using Arriends_Autos.Datos;
using System.Collections.Generic;
using System.Linq;

namespace Arriend_Autos.Repositorio
{
    public class DetalleReservaRepository
    {
        private readonly ArriendoAutosContext context;

        public DetalleReservaRepository()
        {
            context = new ArriendoAutosContext();
        }

        public List<DetalleReserva> ObtenerDetalles()
        {
            return context.DetalleReserva.ToList();
        }

        public DetalleReserva ObtenerDetallePorId(int id)
        {
            return context.DetalleReserva.FirstOrDefault(d => d.IdDetalleReserva == id);
        }

        public DetalleReserva CrearDetalle(DetalleReserva detalle)
        {
            context.DetalleReserva.Add(detalle);
            context.SaveChanges();
            return detalle;
        }

        public bool ActualizarDetalle(DetalleReserva detalle)
        {
            var existente = context.DetalleReserva.Find(detalle.IdDetalleReserva);
            if (existente == null) return false;

            context.Entry(existente).CurrentValues.SetValues(detalle);
            return context.SaveChanges() > 0;
        }

        public bool EliminarDetalle(int id)
        {
            var detalle = context.DetalleReserva.Find(id);
            if (detalle == null) return false;

            context.DetalleReserva.Remove(detalle);
            return context.SaveChanges() > 0;
        }
    }
}
