using System.Web.Mvc;
using System.Web.Routing;

namespace ProductCatalog
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            // Custom route: /product/2  ->  ProductsController.Details(2)
            routes.MapRoute(
                name: "ProductDetails",
                url: "product/{id}",
                defaults: new { controller = "Products", action = "Details" },
                constraints: new { id = @"\d+" }
            );

            // Default route: opens the catalog on the home page
            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Products", action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}