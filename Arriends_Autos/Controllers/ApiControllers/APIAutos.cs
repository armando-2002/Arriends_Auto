using Arriends_Autos.Datos;
using Arriends_Autos.Repositorio;
using System.Web.Http;

namespace Arriends_Autos.Controllers.ApiControllers
{
    [RoutePrefix("api/autos")]
    public class APIAutosController : ApiController
    {
        private readonly AutosRepositorio _repositorio;

        public APIAutosController()
        {
            _repositorio = new AutosRepositorio();
        }

        // Endpoint de prueba
        [HttpGet]
        [Route("test")]
        public IHttpActionResult Test()
        {
            return Ok("API funcionando!");
        }

        // GET api/autos
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAutosDisponibles()
        {
            var autos = _repositorio.ObtenerAutosDisponibles();
            return Ok(autos);
        }

        // GET api/autos/5
        [HttpGet]
        [Route("{id:int}")]
        public IHttpActionResult GetAutoPorId(int id)
        {
            var auto = _repositorio.ObtenerAutoPorId(id);
            if (auto == null)
                return NotFound();

            return Ok(auto);
        }

        // POST api/autos
        [HttpPost]
        [Route("")]
        public IHttpActionResult CrearAuto([FromBody] Autos auto)
        {
            if (auto == null)
                return BadRequest("Datos del auto inválidos.");

            var creado = _repositorio.CrearAuto(auto);
            return CreatedAtRoute("", new { id = creado.IdAuto }, creado);
        }

        // PUT api/autos/5
        [HttpPut]
        [Route("{id:int}")]
        public IHttpActionResult ActualizarAuto(int id, [FromBody] Autos auto)
        {
            if (auto == null || auto.IdAuto != id)
                return BadRequest("Datos del auto inválidos.");

            var actualizado = _repositorio.ActualizarAuto(auto);
            if (!actualizado)
                return NotFound();

            return Ok(auto);
        }

        // DELETE api/autos/5
        [HttpDelete]
        [Route("{id:int}")]
        public IHttpActionResult EliminarAuto(int id)
        {
            var eliminado = _repositorio.EliminarAuto(id);
            if (!eliminado)
                return NotFound();

            return Ok($"Auto con Id {id} marcado como no disponible.");
        }
    }
}
