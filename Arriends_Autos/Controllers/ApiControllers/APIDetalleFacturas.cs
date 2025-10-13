using Arriend_Autos.Repositorio;
using Arriends_Autos.Datos;
using System.Collections.Generic;
using System.Web.Http;

namespace Arriends_Autos.ApiControllers
{
    public class DetalleFacturaApiController : ApiController
    {
        private readonly DetalleFacturaRepository repo = new DetalleFacturaRepository();

        // GET api/detallefactura
        [HttpGet]
        public IEnumerable<DetalleFactura> Get()
        {
            return repo.ObtenerDetalles();
        }

        // GET api/detallefactura/5
        [HttpGet]
        public IHttpActionResult Get(int id)
        {
            var detalle = repo.ObtenerDetallePorId(id);
            if (detalle == null) return NotFound();
            return Ok(detalle);
        }

        // GET api/detallefactura/porfactura/5
        [HttpGet]
        [Route("api/detallefactura/porfactura/{idFactura}")]
        public IEnumerable<DetalleFactura> GetPorFactura(int idFactura)
        {
            return repo.ObtenerDetallesPorFactura(idFactura);
        }

        // POST api/detallefactura
        [HttpPost]
        public IHttpActionResult Post([FromBody] DetalleFactura detalle)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var nuevo = repo.CrearDetalle(detalle);
            return Ok(nuevo);
        }

        // PUT api/detallefactura/5
        [HttpPut]
        public IHttpActionResult Put(int id, [FromBody] DetalleFactura detalle)
        {
            if (id != detalle.IdDetalleFactura) return BadRequest("El ID no coincide.");
            var actualizado = repo.ActualizarDetalle(detalle);
            return actualizado ? (IHttpActionResult)Ok() : NotFound();
        }

        // DELETE api/detallefactura/5
        [HttpDelete]
        public IHttpActionResult Delete(int id)
        {
            var eliminado = repo.EliminarDetalle(id);
            return eliminado ? (IHttpActionResult)Ok() : NotFound();
        }
    }
}
