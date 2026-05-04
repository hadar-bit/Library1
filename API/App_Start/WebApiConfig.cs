using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.Http.Cors;



namespace API
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // במקום "*" תני הרשאה ספציפית לאנגולר שלך
            var cors = new EnableCorsAttribute("http://localhost:65446", "*", "*");
            config.EnableCors(cors);
             config.MapHttpAttributeRoutes();
            // כאן אנחנו פותחים את הגישה לכולם
              config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );


           
}
           
    }
}