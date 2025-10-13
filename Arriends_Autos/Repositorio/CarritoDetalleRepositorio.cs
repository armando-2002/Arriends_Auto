using Arriends_Autos.Datos;
using System.Collections.Generic;
using System.Linq;

namespace Arriend_Autos.Repositorio
{
    public class CarritoDetalleRepository
    {
        private readonly ArriendoAutosContext context;

        public CarritoDetalleRepository()
        {
            context = new ArriendoAutosContext();
        }

        public List<CarritoDetalle> ObtenerDetalles()
        {
            return context.CarritoDetalle.ToList();
        }

        public CarritoDetalle ObtenerDetallePorId(int id)
        {
            return context.CarritoDetalle.FirstOrDefault(d => d.IdDetalle == id);
        }

        public CarritoDetalle CrearDetalle(CarritoDetalle detalle)
        {
            context.CarritoDetalle.Add(detalle);
            context.SaveChanges();
            return detalle;
        }

        public bool ActualizarDetalle(CarritoDetalle detalle)
        {
            var existente = context.CarritoDetalle.Find(detalle.IdDetalle);
            if (existente == null) return false;

            context.Entry(existente).CurrentValues.SetValues(detalle);
            return context.SaveChanges() > 0;
        }

        public bool EliminarDetalle(int id)
        {
            var detalle = context.CarritoDetalle.Find(id);
            if (detalle == null) return false;

            context.CarritoDetalle.Remove(detalle);
            return context.SaveChanges() > 0;
        }
    }
}
