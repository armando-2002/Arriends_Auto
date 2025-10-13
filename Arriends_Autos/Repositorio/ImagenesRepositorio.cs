using Arriends_Autos.Datos;
using System.Collections.Generic;
using System.Linq;

namespace Arriend_Autos.Repositorio
{
    public class ImagenesRepository
    {
        private readonly ArriendoAutosContext context;

        public ImagenesRepository()
        {
            context = new ArriendoAutosContext();
        }

        public List<Imagenes> ObtenerImagenes()
        {
            return context.Imagenes.ToList();
        }

        public Imagenes ObtenerImagenPorId(int id)
        {
            return context.Imagenes.FirstOrDefault(i => i.IdImagen == id);
        }

        public Imagenes CrearImagen(Imagenes imagen)
        {
            context.Imagenes.Add(imagen);
            context.SaveChanges();
            return imagen;
        }

        public bool ActualizarImagen(Imagenes imagen)
        {
            var existente = context.Imagenes.Find(imagen.IdImagen);
            if (existente == null) return false;

            context.Entry(existente).CurrentValues.SetValues(imagen);
            return context.SaveChanges() > 0;
        }

        public bool EliminarImagen(int id)
        {
            var imagen = context.Imagenes.Find(id);
            if (imagen == null) return false;

            context.Imagenes.Remove(imagen);
            return context.SaveChanges() > 0;
        }
    }
}
