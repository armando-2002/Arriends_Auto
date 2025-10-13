using Arriend_Autos.Repositorio;
using Arriends_Autos.Datos;
using System.Collections.Generic;
using System.Web.Http;

namespace Arriends_Autos.Controllers.ApiControllers
{
    [RoutePrefix("api/carrito")]
    public class APICarritoController : ApiController
    {
        private readonly CarritoRepository _repositorio;

        public APICarritoController()
        {
            _repositorio = new CarritoRepository();
        }

        // GET api/carrito
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetCarritos()
        {
            var carritos = _repositorio.ObtenerCarritos();
            return Ok(carritos);
        }

        // GET api/carrito/5
        [HttpGet]
        [Route("{id:int}")]
        public IHttpActionResult GetCarritoPorId(int id)
        {
            var carrito = _repositorio.ObtenerCarritoPorId(id);
            if (carrito == null)
                return NotFound();

            return Ok(carrito);
        }

        // POST api/carrito
        [HttpPost]
        [Route("")]
        public IHttpActionResult CrearCarrito([FromBody] Carrito carrito)
        {
            if (carrito == null)
                return BadRequest("Datos del carrito inválidos.");

            var creado = _repositorio.CrearCarrito(carrito);
            return CreatedAtRoute("", new { id = creado.IdCarrito }, creado);
        }

        // PUT api/carrito/5
        [HttpPut]
        [Route("{id:int}")]
        public IHttpActionResult ActualizarCarrito(int id, [FromBody] Carrito carrito)
        {
            if (carrito == null || carrito.IdCarrito != id)
                return BadRequest("Datos del carrito inválidos.");

            var actualizado = _repositorio.ActualizarCarrito(carrito);
            if (!actualizado)
                return NotFound();

            return Ok(carrito);
        }

        // DELETE api/carrito/5
        [HttpDelete]
        [Route("{id:int}")]
        public IHttpActionResult EliminarCarrito(int id)
        {
            var eliminado = _repositorio.EliminarCarrito(id);
            if (!eliminado)
                return NotFound();

            return Ok($"Carrito con Id {id} eliminado correctamente.");
        }
    }
}
