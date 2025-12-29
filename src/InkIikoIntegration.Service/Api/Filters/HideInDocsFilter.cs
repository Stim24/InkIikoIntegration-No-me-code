using Swashbuckle.Swagger;
using System.Linq;
using System.Web.Http.Description;

namespace InkIikoIntegration.Service.Api.Filters
{
    public class HideInDocsFilter : IDocumentFilter
    {
        public void Apply(SwaggerDocument swaggerDoc, SchemaRegistry schemaRegistry, IApiExplorer apiExplorer)
        {
            foreach (var apiDescription in apiExplorer.ApiDescriptions)
            {
                if (apiDescription.ActionDescriptor.ControllerDescriptor.GetCustomAttributes<HideInDocsAttribute>().Any() == false
                    && apiDescription.ActionDescriptor.GetCustomAttributes<HideInDocsAttribute>().Any() == false)
                {
                    continue;
                }


                var route = "/" + apiDescription.Route.RouteTemplate.TrimEnd('/');
                swaggerDoc.paths.Remove(route);
            }
        }
    }
}
