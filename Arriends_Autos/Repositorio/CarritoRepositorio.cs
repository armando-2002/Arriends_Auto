using Arriends_Autos.Datos;
using System.Collections.Generic;
using System.Linq;

namespace Arriend_Autos.Repositorio
{
    public class CarritoRepository
    {
        private readonly ArriendoAutosContext context;

        public CarritoRepository()
        {
            context = new ArriendoAutosContext();
        }

        public List<Carrito> ObtenerCarritos()
        {
            return context.Carrito.ToList();
        }

        public Carrito ObtenerCarritoPorId(int id)
        {
            return context.Carrito.FirstOrDefault(c => c.IdCarrito == id);
        }

        public Carrito CrearCarrito(Carrito carrito)
        {
            context.Carrito.Add(carrito);
            context.SaveChanges();
            return carrito;
        }

        public bool ActualizarCarrito(Carrito carrito)
        {
            var existente = context.Carrito.Find(carrito.IdCarrito);
            if (existente == null) return false;

            context.Entry(existente).CurrentValues.SetValues(carrito);
            return context.SaveChanges() > 0;
        }

        public bool EliminarCarrito(int id)
        {
            var carrito = context.Carrito.Find(id);
            if (carrito == null) return false;

            context.Carrito.Remove(carrito);
            return context.SaveChanges() > 0;
        }
    }
}
