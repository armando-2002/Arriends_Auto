using Arriends_Autos.Datos;
using System.Collections.Generic;
using System.Linq;

namespace Arriend_Autos.Repositorio
{
    public class PagosRepository
    {
        private readonly ArriendoAutosContext context;

        public PagosRepository()
        {
            context = new ArriendoAutosContext();
        }

        public List<Pagos> ObtenerPagos()
        {
            return context.Pagos.ToList();
        }

        public Pagos ObtenerPagoPorId(int id)
        {
            return context.Pagos.FirstOrDefault(p => p.IdPago == id);
        }

        public Pagos CrearPago(Pagos pago)
        {
            context.Pagos.Add(pago);
            context.SaveChanges();
            return pago;
        }

        public bool ActualizarPago(Pagos pago)
        {
            var existente = context.Pagos.Find(pago.IdPago);
            if (existente == null) return false;

            context.Entry(existente).CurrentValues.SetValues(pago);
            return context.SaveChanges() > 0;
        }

        public bool EliminarPago(int id)
        {
            var pago = context.Pagos.Find(id);
            if (pago == null) return false;

            pago.Estado = "Rechazado";
            return context.SaveChanges() > 0;
        }
    }
}
