using Arriends_Autos.Datos;
using System.Collections.Generic;
using System.Linq;

namespace Arriends_Autos.Repositorio
{
    public class FacturaRepository
    {
        private readonly ArriendoAutosContext context;

        public FacturaRepository()
        {
            context = new ArriendoAutosContext();
        }

        // Obtener todas las facturas
        public List<Facturas> ObtenerFacturas()
        {
            return context.Facturas.ToList();
        }

        // Obtener factura por Id
        public Facturas ObtenerFacturaPorId(int id)
        {
            return context.Facturas.FirstOrDefault(f => f.IdFactura == id);
        }

        // Crear una nueva factura
        public Facturas CrearFactura(Facturas factura)
        {
            context.Facturas.Add(factura);
            context.SaveChanges();
            return factura;
        }

        // Actualizar una factura existente
        public bool ActualizarFactura(Facturas factura)
        {
            var existente = context.Facturas.Find(factura.IdFactura);
            if (existente == null) return false;

            context.Entry(existente).CurrentValues.SetValues(factura);
            return context.SaveChanges() > 0;
        }

        // Eliminar (anular) factura
        public bool EliminarFactura(int id)
        {
            var factura = context.Facturas.Find(id);
            if (factura == null) return false;

            factura.Estado = "Anulada";
            return context.SaveChanges() > 0;
        }
    }
}
