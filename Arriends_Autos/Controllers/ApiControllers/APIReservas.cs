using Arriend_Autos.Repositorio;
using Arriends_Autos.Datos;
using System.Collections.Generic;
using System.Web.Http;

namespace Arriends_Autos.Controllers.ApiControllers
{
    [RoutePrefix("api/reservas")]
    public class APIReservaController : ApiController
    {
        private readonly ReservaRepository _repositorio;

        public APIReservaController()
        {
            _repositorio = new ReservaRepository();
        }

        // GET api/reservas
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetReservas()
        {
            var reservas = _repositorio.ObtenerReservas();
            return Ok(reservas);
        }

        // GET api/reservas/5
        [HttpGet]
        [Route("{id:int}")]
        public IHttpActionResult GetReservaPorId(int id)
        {
            var reserva = _repositorio.ObtenerReservaPorId(id);
            if (reserva == null)
                return NotFound();

            return Ok(reserva);
        }

        // POST api/reservas
        [HttpPost]
        [Route("")]
        public IHttpActionResult CrearReserva([FromBody] Reservas reserva)
        {
            if (reserva == null)
                return BadRequest("Datos de la reserva inválidos.");

            var creado = _repositorio.CrearReserva(reserva);
            return CreatedAtRoute("", new { id = creado.IdReserva }, creado);
        }

        // PUT api/reservas/5
        [HttpPut]
        [Route("{id:int}")]
        public IHttpActionResult ActualizarReserva(int id, [FromBody] Reservas reserva)
        {
            if (reserva == null || reserva.IdReserva != id)
                return BadRequest("Datos de la reserva inválidos.");

            var actualizado = _repositorio.ActualizarReserva(reserva);
            if (!actualizado)
                return NotFound();

            return Ok(reserva);
        }

        // DELETE api/reservas/5
        [HttpDelete]
        [Route("{id:int}")]
        public IHttpActionResult EliminarReserva(int id)
        {
            var eliminado = _repositorio.EliminarReserva(id);
            if (!eliminado)
                return NotFound();

            return Ok($"Reserva con Id {id} marcada como Cancelada.");
        }
    }
}
