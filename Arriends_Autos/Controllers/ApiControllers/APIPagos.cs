using Arriend_Autos.Repositorio;
using Arriends_Autos.Datos;
using System.Collections.Generic;
using System.Web.Http;

namespace Arriends_Autos.Controllers.ApiControllers
{
    [RoutePrefix("api/pagos")]
    public class APIPagosController : ApiController
    {
        private readonly PagosRepository _repositorio;

        public APIPagosController()
        {
            _repositorio = new PagosRepository();
        }

        // GET api/pagos
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetPagos()
        {
            var pagos = _repositorio.ObtenerPagos();
            return Ok(pagos);
        }

        // GET api/pagos/5
        [HttpGet]
        [Route("{id:int}")]
        public IHttpActionResult GetPagoPorId(int id)
        {
            var pago = _repositorio.ObtenerPagoPorId(id);
            if (pago == null)
                return NotFound();

            return Ok(pago);
        }

        // POST api/pagos
        [HttpPost]
        [Route("")]
        public IHttpActionResult CrearPago([FromBody] Pagos pago)
        {
            if (pago == null)
                return BadRequest("Datos del pago inválidos.");

            var creado = _repositorio.CrearPago(pago);
            return CreatedAtRoute("", new { id = creado.IdPago }, creado);
        }

        // PUT api/pagos/5
        [HttpPut]
        [Route("{id:int}")]
        public IHttpActionResult ActualizarPago(int id, [FromBody] Pagos pago)
        {
            if (pago == null || pago.IdPago != id)
                return BadRequest("Datos del pago inválidos.");

            var actualizado = _repositorio.ActualizarPago(pago);
            if (!actualizado)
                return NotFound();

            return Ok(pago);
        }

        // DELETE api/pagos/5
        [HttpDelete]
        [Route("{id:int}")]
        public IHttpActionResult EliminarPago(int id)
        {
            var eliminado = _repositorio.EliminarPago(id);
            if (!eliminado)
                return NotFound();

            return Ok($"Pago con Id {id} marcado como Rechazado.");
        }
    }
}
