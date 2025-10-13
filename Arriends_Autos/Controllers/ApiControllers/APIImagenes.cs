using Arriend_Autos.Repositorio;
using Arriends_Autos.Datos;
using System.Collections.Generic;
using System.Web.Http;

namespace Arriends_Autos.Controllers.ApiControllers
{
    [RoutePrefix("api/imagenes")]
    public class APIImagenesController : ApiController
    {
        private readonly ImagenesRepository _repositorio;

        public APIImagenesController()
        {
            _repositorio = new ImagenesRepository();
        }

        // GET api/imagenes
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetImagenes()
        {
            var imagenes = _repositorio.ObtenerImagenes();
            return Ok(imagenes);
        }

        // GET api/imagenes/5
        [HttpGet]
        [Route("{id:int}")]
        public IHttpActionResult GetImagenPorId(int id)
        {
            var imagen = _repositorio.ObtenerImagenPorId(id);
            if (imagen == null)
                return NotFound();

            return Ok(imagen);
        }

        // POST api/imagenes
        [HttpPost]
        [Route("")]
        public IHttpActionResult CrearImagen([FromBody] Imagenes imagen)
        {
            if (imagen == null)
                return BadRequest("Datos de la imagen inválidos.");

            var creado = _repositorio.CrearImagen(imagen);
            return CreatedAtRoute("", new { id = creado.IdImagen }, creado);
        }

        // PUT api/imagenes/5
        [HttpPut]
        [Route("{id:int}")]
        public IHttpActionResult ActualizarImagen(int id, [FromBody] Imagenes imagen)
        {
            if (imagen == null || imagen.IdImagen != id)
                return BadRequest("Datos de la imagen inválidos.");

            var actualizado = _repositorio.ActualizarImagen(imagen);
            if (!actualizado)
                return NotFound();

            return Ok(imagen);
        }

        // DELETE api/imagenes/5
        [HttpDelete]
        [Route("{id:int}")]
        public IHttpActionResult EliminarImagen(int id)
        {
            var eliminado = _repositorio.EliminarImagen(id);
            if (!eliminado)
                return NotFound();

            return Ok($"Imagen con Id {id} eliminada correctamente.");
        }
    }
}
