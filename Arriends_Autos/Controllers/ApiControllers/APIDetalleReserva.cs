using Arriend_Autos.Repositorio;
using Arriends_Autos.Datos;
using System.Collections.Generic;
using System.Web.Http;

namespace Arriends_Autos.Controllers.ApiControllers
{
    [RoutePrefix("api/detallereserva")]
    public class APIDetalleReservaController : ApiController
    {
        private readonly DetalleReservaRepository _repositorio;

        public APIDetalleReservaController()
        {
            _repositorio = new DetalleReservaRepository();
        }

        // GET api/detallereserva
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetDetalles()
        {
            var detalles = _repositorio.ObtenerDetalles();
            return Ok(detalles);
        }

        // GET api/detallereserva/5
        [HttpGet]
        [Route("{id:int}")]
        public IHttpActionResult GetDetallePorId(int id)
        {
            var detalle = _repositorio.ObtenerDetallePorId(id);
            if (detalle == null)
                return NotFound();

            return Ok(detalle);
        }

        // POST api/detallereserva
        [HttpPost]
        [Route("")]
        public IHttpActionResult CrearDetalle([FromBody] DetalleReserva detalle)
        {
            if (detalle == null)
                return BadRequest("Datos del detalle inválidos.");

            var creado = _repositorio.CrearDetalle(detalle);
            return CreatedAtRoute("", new { id = creado.IdDetalleReserva }, creado);
        }

        // PUT api/detallereserva/5
        [HttpPut]
        [Route("{id:int}")]
        public IHttpActionResult ActualizarDetalle(int id, [FromBody] DetalleReserva detalle)
        {
            if (detalle == null || detalle.IdDetalleReserva != id)
                return BadRequest("Datos del detalle inválidos.");

            var actualizado = _repositorio.ActualizarDetalle(detalle);
            if (!actualizado)
                return NotFound();

            return Ok(detalle);
        }

        // DELETE api/detallereserva/5
        [HttpDelete]
        [Route("{id:int}")]
        public IHttpActionResult EliminarDetalle(int id)
        {
            var eliminado = _repositorio.EliminarDetalle(id);
            if (!eliminado)
                return NotFound();

            return Ok($"DetalleReserva con Id {id} eliminado correctamente.");
        }
    }
}
