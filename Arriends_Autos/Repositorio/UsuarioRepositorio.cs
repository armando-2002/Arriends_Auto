using Arriends_Autos.Datos;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Arriend_Autos.Repositorio
{
    public class UsuarioRepositorio
    {
        private readonly ArriendoAutosContext context;

        public UsuarioRepositorio()
        {
            context = new ArriendoAutosContext();
        }

        // Obtener todos los usuarios activos
        //public List<Usuarios> ObtenerUsuarios()
        //{
        //    return context.Usuarios
        //                  .Where(u => u.Estado == true AND )
        //                  .ToList();
        //}
        public List<Usuarios> ObtenerUsuarios()
        {
            return context.Usuarios.ToList(); 
        }

        // Obtener usuario por ID
        public Usuarios ObtenerUsuarioPorId(int idUsuario)
        {
            return context.Usuarios
                          .FirstOrDefault(u => u.IdCliente == idUsuario);
        }
        // Obtener usuario por Cédula
        public Usuarios ObtenerUsuarioPorCedula(string cedula)
        {
            return context.Usuarios
                          .FirstOrDefault(u => u.Cedula == cedula && u.Estado == true);
        }
        public bool ExisteCedula(string cedula)
        {
            return context.Usuarios.Any(u => u.Cedula == cedula);
        }

        // Crear usuario
        public Usuarios CrearUsuario(Usuarios usuario)
        {
            context.Usuarios.Add(usuario);
            context.SaveChanges();
            return usuario;
        }

        // Actualizar usuario
        //public bool ActualizarUsuario(Usuarios usuario)
        //{
        //    var existente = context.Usuarios.Find(usuario.IdCliente);
        //    if (existente == null) return false;

        //    context.Entry(existente).CurrentValues.SetValues(usuario);
        //    return context.SaveChanges() > 0;
        //}
        // Actualizar usuario
        //public bool ActualizarUsuario(Usuarios usuario)
        //{
        //    var existente = context.Usuarios.Find(usuario.IdCliente);
        //    if (existente == null) return false;

        //    // Actualizar campo por campo en lugar de usar SetValues
        //    existente.Nombres = usuario.Nombres;
        //    existente.Apellidos = usuario.Apellidos;
        //    existente.Cedula = usuario.Cedula;
        //    existente.Email = usuario.Email;
        //    existente.Telefono = usuario.Telefono;
        //    existente.Direccion = usuario.Direccion;
        //    existente.Rol = usuario.Rol;
        //    existente.Estado = usuario.Estado;

        //    return context.SaveChanges() > 0;
        //}
        public bool ActualizarUsuario(Usuarios usuario)
        {
            var existente = context.Usuarios.Find(usuario.IdCliente);
            if (existente == null) return false;

            // Actualizar campo por campo
            existente.Nombres = usuario.Nombres;
            existente.Apellidos = usuario.Apellidos;
            existente.Cedula = usuario.Cedula;
            existente.Email = usuario.Email;
            existente.Telefono = usuario.Telefono;
            existente.Direccion = usuario.Direccion;
            existente.Rol = usuario.Rol;
            existente.Estado = usuario.Estado;

            try
            {
                return context.SaveChanges() > 0;
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                // Obtener los mensajes de error específicos
                var errorMessages = ex.EntityValidationErrors
                    .SelectMany(x => x.ValidationErrors)
                    .Select(x => x.PropertyName + ": " + x.ErrorMessage);

                // Lanzar una excepción con los detalles (esto te mostrará el error real)
                throw new Exception("Error de validación: " + string.Join("; ", errorMessages));
            }
        }

        // Eliminar usuario (cambio de estado)
        public bool EliminarUsuario(int id)
        {
            var usuario = context.Usuarios.Find(id);
            if (usuario == null) return false;

            usuario.Estado = false;
            return context.SaveChanges() > 0;
        }
    }
}
