using System;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace Arriends_Autos
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            // Registrar áreas de MVC
            AreaRegistration.RegisterAllAreas();

            // Registrar filtros globales
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);

            // Registrar Web API
            GlobalConfiguration.Configure(WebApiConfig.Register);

            // Registrar rutas MVC
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            // Registrar bundles (CSS, JS)
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }
    }
}
