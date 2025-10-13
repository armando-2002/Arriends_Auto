using Arriends_Autos.Datos;
using Arriends_Autos.Repositorio;
using System.Collections.Generic;
using System.Web.Http;

namespace Arriends_Autos.ApiControllers
{
    public class FacturaApiController : ApiController
    {
        private readonly FacturaRepository repo = new FacturaRepository();

        // GET api/factura
        [HttpGet]
        public IEnumerable<Facturas> Get()
        {
            return repo.ObtenerFacturas();
        }

        // GET api/factura/5
        [HttpGet]
        public IHttpActionResult Get(int id)
        {
            var factura = repo.ObtenerFacturaPorId(id);
            if (factura == null) return NotFound();
            return Ok(factura);
        }

        // POST api/factura
        [HttpPost]
        public IHttpActionResult Post([FromBody] Facturas factura)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var nueva = repo.CrearFactura(factura);
            return Ok(nueva);
        }

        // PUT api/factura/5
        [HttpPut]
        public IHttpActionResult Put(int id, [FromBody] Facturas factura)
        {
            if (id != factura.IdFactura) return BadRequest("El ID no coincide.");
            var actualizado = repo.ActualizarFactura(factura);
            return actualizado ? (IHttpActionResult)Ok() : NotFound();
        }

        // DELETE api/factura/5
        [HttpDelete]
        public IHttpActionResult Delete(int id)
        {
            var eliminado = repo.EliminarFactura(id);
            return eliminado ? (IHttpActionResult)Ok() : NotFound();
        }
    }
}
