using Arriends_Autos.Datos;
using System.Collections.Generic;
using System.Linq;

namespace Arriend_Autos.Repositorio
{
    public class ReservaRepository
    {
        private readonly ArriendoAutosContext context;

        public ReservaRepository()
        {
            context = new ArriendoAutosContext();
        }

        public List<Reservas> ObtenerReservas()
        {
            return context.Reservas.ToList();
        }

        public Reservas ObtenerReservaPorId(int id)
        {
            return context.Reservas.FirstOrDefault(r => r.IdReserva == id);
        }

        public Reservas CrearReserva(Reservas reserva)
        {
            context.Reservas.Add(reserva);
            context.SaveChanges();
            return reserva;
        }

        public bool ActualizarReserva(Reservas reserva)
        {
            var existente = context.Reservas.Find(reserva.IdReserva);
            if (existente == null) return false;

            context.Entry(existente).CurrentValues.SetValues(reserva);
            return context.SaveChanges() > 0;
        }

        public bool EliminarReserva(int id)
        {
            var reserva = context.Reservas.Find(id);
            if (reserva == null) return false;

            reserva.Estado = "Cancelada";
            return context.SaveChanges() > 0;
        }
    }
}
