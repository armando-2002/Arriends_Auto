using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Arriend_Autos.Controllers;
using Arriend_Autos.Repositorio;
using Arriends_Autos.Datos;
using Arriend_Autos.Models;


namespace Arriend_Autos.Controllers.ApiControllers
{
    [RoutePrefix("api/usuarios")]
    public class UsuarioApiController : ApiController
    {
        // Instancia del repositorio
        private readonly UsuarioRepositorio usuarioRepo = new UsuarioRepositorio();

        // ==========================================
        // GET: api/usuarios
        // ==========================================
        [HttpGet]
        [Route("")]
        public IHttpActionResult ObtenerUsuarios()
        {
            var usuarios = usuarioRepo.ObtenerUsuarios();
            if (usuarios == null || usuarios.Count == 0)
                return NotFound();

            return Ok(usuarios);
        }

        // ==========================================
        // GET: api/usuarios/{id}
        // ==========================================
        [HttpGet]
        [Route("{id:int}")]
        public IHttpActionResult ObtenerUsuarioPorId(int id)
        {
            var usuario = usuarioRepo.ObtenerUsuarioPorId(id);
            if (usuario == null)
                return NotFound();

            return Ok(usuario);
        }

        // ==========================================
        // POST: api/usuarios
        // ==========================================
        [HttpPost]
        [Route("")]
        public IHttpActionResult CrearUsuario([FromBody] Usuarios usuario)
        {
            if (usuario == null)
                return BadRequest("El objeto usuario no puede ser nulo.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Validar cédula única
            if (!ValidarCedulaUnica(usuario.Cedula))
                return Content(HttpStatusCode.Conflict, new { mensaje = "La cédula ya está registrada" });

            // Validar email único
            if (!ValidarEmailUnico(usuario.Email))
                return Content(HttpStatusCode.Conflict, new { mensaje = "El email ya está registrado" });

            // Asignar valores por defecto
            usuario.Clave = usuario.Clave ?? "1234";
            usuario.Rol = usuario.Rol ?? "Cliente";
            usuario.FechaRegistro = DateTime.Now;

            var nuevoUsuario = usuarioRepo.CrearUsuario(usuario);
            return Ok(new
            {
                mensaje = "Usuario creado correctamente",
                usuario = nuevoUsuario
            });
        }

        // ==========================================
        // PUT: api/usuarios/{id}
        // ==========================================
        [HttpPut]
        [Route("{id:int}")]
        public IHttpActionResult ActualizarUsuario(int id, [FromBody] Usuarios usuario)
        {
            if (usuario == null)
                return BadRequest("El objeto usuario no puede ser nulo.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Verificar que el usuario existe
            var usuarioExistente = usuarioRepo.ObtenerUsuarioPorId(id);
            if (usuarioExistente == null)
                return NotFound();

            // Validar cédula única (excluyendo el usuario actual)
            if (!ValidarCedulaUnica(usuario.Cedula, id))
                return Content(HttpStatusCode.Conflict, new { mensaje = "La cédula ya está registrada por otro usuario" });

            // Validar email único (excluyendo el usuario actual)
            if (!ValidarEmailUnico(usuario.Email, id))
                return Content(HttpStatusCode.Conflict, new { mensaje = "El email ya está registrado por otro usuario" });

            usuario.IdCliente = id;
            usuario.FechaRegistro = usuarioExistente.FechaRegistro; // Mantener fecha original

            var actualizado = usuarioRepo.ActualizarUsuario(usuario);
            if (!actualizado)
                return NotFound();

            return Ok("Usuario actualizado correctamente");
        }

        // ==========================================
        // DELETE: api/usuarios/{id}
        // ==========================================
        [HttpDelete]
        [Route("{id:int}")]
        public IHttpActionResult EliminarUsuario(int id)
        {
            var eliminado = usuarioRepo.EliminarUsuario(id);
            if (!eliminado)
                return NotFound();

            return Ok("Usuario eliminado correctamente");
        }

        // ==========================================
        // NUEVOS ENDPOINTS DE VALIDACIÓN
        // ==========================================

        // GET: api/usuarios/validar-cedula/{cedula}
        [HttpGet]
        [Route("validar-cedula/{cedula}")]
        public IHttpActionResult ValidarCedula(string cedula)
        {
            if (string.IsNullOrEmpty(cedula))
                return BadRequest("La cédula no puede estar vacía");

            bool disponible = ValidarCedulaUnica(cedula);

            return Ok(new
            {
                cedula = cedula,
                disponible = disponible,
                mensaje = disponible ? "Cédula disponible" : "Cédula ya registrada"
            });
        }

        // GET: api/usuarios/validar-cedula/{cedula}/{idExcluir}
        [HttpGet]
        [Route("validar-cedula/{cedula}/{idExcluir:int}")]
        public IHttpActionResult ValidarCedulaConExclusion(string cedula, int idExcluir)
        {
            if (string.IsNullOrEmpty(cedula))
                return BadRequest("La cédula no puede estar vacía");

            bool disponible = ValidarCedulaUnica(cedula, idExcluir);

            return Ok(new
            {
                cedula = cedula,
                disponible = disponible,
                mensaje = disponible ? "Cédula disponible" : "Cédula ya registrada por otro usuario"
            });
        }

        // GET: api/usuarios/validar-email/{email}
        [HttpGet]
        [Route("validar-email/{email}")]
        public IHttpActionResult ValidarEmail(string email)
        {
            if (string.IsNullOrEmpty(email))
                return BadRequest("El email no puede estar vacío");

            bool disponible = ValidarEmailUnico(email);

            return Ok(new
            {
                email = email,
                disponible = disponible,
                mensaje = disponible ? "Email disponible" : "Email ya registrado"
            });
        }

        // GET: api/usuarios/validar-email/{email}/{idExcluir}
        [HttpGet]
        [Route("validar-email/{email}/{idExcluir:int}")]
        public IHttpActionResult ValidarEmailConExclusion(string email, int idExcluir)
        {
            if (string.IsNullOrEmpty(email))
                return BadRequest("El email no puede estar vacío");

            bool disponible = ValidarEmailUnico(email, idExcluir);

            return Ok(new
            {
                email = email,
                disponible = disponible,
                mensaje = disponible ? "Email disponible" : "Email ya registrado por otro usuario"
            });
        }

        // GET: api/usuarios/por-cedula/{cedula}
        [HttpGet]
        [Route("por-cedula/{cedula}")]
        public IHttpActionResult ObtenerUsuarioPorCedula(string cedula)
        {
            if (string.IsNullOrEmpty(cedula))
                return BadRequest("La cédula no puede estar vacía");

            var usuario = usuarioRepo.ObtenerUsuarioPorCedula(cedula);
            if (usuario == null)
                return NotFound();

            return Ok(usuario);
        }

        // GET: api/usuarios/por-email/{email}

        // ==========================================
        // MÉTODOS PRIVADOS DE VALIDACIÓN
        // ==========================================

        private bool ValidarCedulaUnica(string cedula, int? idExcluir = null)
        {
            if (string.IsNullOrEmpty(cedula))
                return true; // Cédula opcional, no requiere validación

            var usuarios = usuarioRepo.ObtenerUsuarios();

            if (idExcluir.HasValue)
            {
                return !usuarios.Any(u =>
                    u.Cedula != null &&
                    u.Cedula.Equals(cedula.Trim(), StringComparison.OrdinalIgnoreCase) &&
                    u.IdCliente != idExcluir.Value);
            }
            else
            {
                return !usuarios.Any(u =>
                    u.Cedula != null &&
                    u.Cedula.Equals(cedula.Trim(), StringComparison.OrdinalIgnoreCase));
            }
        }

        private bool ValidarEmailUnico(string email, int? idExcluir = null)
        {
            if (string.IsNullOrEmpty(email))
                return false; // Email es requerido

            var usuarios = usuarioRepo.ObtenerUsuarios();

            if (idExcluir.HasValue)
            {
                return !usuarios.Any(u =>
                    u.Email.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase) &&
                    u.IdCliente != idExcluir.Value);
            }
            else
            {
                return !usuarios.Any(u =>
                    u.Email.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase));
            }
        }
        [HttpPost]
        [Route("login")]
        public IHttpActionResult Login([FromBody] LoginRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.Cedula) || string.IsNullOrEmpty(request.Clave))
                return BadRequest("Debe ingresar la cédula y la clave.");

            var usuario = usuarioRepo.ObtenerUsuarioPorCedula(request.Cedula);

            if (usuario == null)
                return Content(HttpStatusCode.NotFound, new { mensaje = "Usuario no encontrado" });

            if (usuario.Clave != request.Clave)
                return Content(HttpStatusCode.Unauthorized, new { mensaje = "Clave incorrecta" });

            if (usuario.Estado == false)
                return Content(HttpStatusCode.Forbidden, new { mensaje = "Usuario inactivo" });

            return Ok(new
            {
                mensaje = "Inicio de sesión exitoso",
                usuario = new
                {
                    usuario.IdCliente,
                    usuario.Nombres,
                    usuario.Apellidos,
                    usuario.Cedula,
                    usuario.Email,
                    usuario.Rol
                }
            });
        }

    }
}