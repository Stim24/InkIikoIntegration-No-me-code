using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http.Formatting;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using InkIikoIntegration.Service.Api.Filters;
using InkIikoIntegration.Service.Services;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Owin;
using Swashbuckle.Application;
using Unity;
using Unity.WebApi;


namespace InkIikoIntegration.Service.Api
{
    public class ApiStartup
    {
        // This code configures Web API. The Startup class is specified as a type
        // parameter in the WebApp.Start method.
        public void Configuration(IAppBuilder appBuilder)
        {

            // Configure Web API for self-host. 
            HttpConfiguration config = new HttpConfiguration();

            var jsonformatter = new JsonMediaTypeFormatter
            {
                SerializerSettings =
                {
                    NullValueHandling = NullValueHandling.Include,
                    ContractResolver = new CamelCasePropertyNamesContractResolver(),
                    Formatting = Formatting.Indented
                },
            };

            config.Formatters.RemoveAt(0);
            config.Formatters.Insert(0, jsonformatter);

            config.MapHttpAttributeRoutes();

           


            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{action}/{id}",
                defaults: new { id = RouteParameter.Optional }
            )
                ;

            config.EnableSwagger(c =>
                    {
                        c.SingleApiVersion("v1", "InkIikoIntegration WebAPI");
                        c.IncludeXmlComments("InkIikoIntegration.Service.xml");
                        c.OperationFilter<Consumes>();
                        c.OperationFilter<Produces>();
                        c.DocumentFilter<HideInDocsFilter>();
                    }
                )
                .EnableSwaggerUi(c =>
                {
                    //c.SwaggerEndpoint("v1/swagger.json", "MyAPI V1");
                    //c. RoutePrefix = string.Empty;
                    //c.SwaggerEndpoint("v1/swagger.json", "MyAPI V1");
                });

            config.DependencyResolver = new UnityDependencyResolver(Core.CoreObject.Instance.Container);
            

            appBuilder.UseWebApi(config);
        }

    }
}
