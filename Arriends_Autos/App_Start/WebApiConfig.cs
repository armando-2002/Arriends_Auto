using System.Web.Http;

namespace Arriends_Autos
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Habilita rutas por atributos [Route]
            config.MapHttpAttributeRoutes();

            // Ruta por defecto para Web API
            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );
        }
    }
}
