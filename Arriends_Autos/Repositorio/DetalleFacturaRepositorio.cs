using Arriends_Autos.Datos;
using System.Collections.Generic;
using System.Linq;

namespace Arriend_Autos.Repositorio
{
    public class DetalleFacturaRepository
    {
        private readonly ArriendoAutosContext context;

        public DetalleFacturaRepository()
        {
            context = new ArriendoAutosContext();
        }

        // Obtener todos los detalles
        public List<DetalleFactura> ObtenerDetalles()
        {
            return context.DetalleFactura.ToList();
        }

        // Obtener detalle por Id
        public DetalleFactura ObtenerDetallePorId(int id)
        {
            return context.DetalleFactura.FirstOrDefault(d => d.IdDetalleFactura == id);
        }

        // Obtener detalles por factura
        public List<DetalleFactura> ObtenerDetallesPorFactura(int idFactura)
        {
            return context.DetalleFactura.Where(d => d.IdFactura == idFactura).ToList();
        }

        // Crear detalle
        public DetalleFactura CrearDetalle(DetalleFactura detalle)
        {
            context.DetalleFactura.Add(detalle);
            context.SaveChanges();
            return detalle;
        }

        // Actualizar detalle
        public bool ActualizarDetalle(DetalleFactura detalle)
        {
            var existente = context.DetalleFactura.Find(detalle.IdDetalleFactura);
            if (existente == null) return false;

            context.Entry(existente).CurrentValues.SetValues(detalle);
            return context.SaveChanges() > 0;
        }

        // Eliminar detalle
        public bool EliminarDetalle(int id)
        {
            var detalle = context.DetalleFactura.Find(id);
            if (detalle == null) return false;

            context.DetalleFactura.Remove(detalle);
            return context.SaveChanges() > 0;
        }
    }
}
