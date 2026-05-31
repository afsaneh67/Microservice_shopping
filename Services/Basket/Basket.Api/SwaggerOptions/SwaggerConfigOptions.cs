using Asp.Versioning.ApiExplorer;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Basket.Api.SwaggerOptions;
public class SwaggerConfigOptions(IApiVersionDescriptionProvider descriptionProvider) : IConfigureOptions<SwaggerGenOptions>
{
    public void Configure(SwaggerGenOptions options)
    {
        foreach(var desc in descriptionProvider.ApiVersionDescriptions)
        {
            options.SwaggerDoc(desc.GroupName, new OpenApiInfo()
            {
                Title = "Basket Api",
                Version = desc.ApiVersion.ToString(),
                Contact = new OpenApiContact()
                {
                    Email = "a@yahoo.com",
                    Name = "a a"
                },
                Description="this is swagger for Basket Api",
                License=new OpenApiLicense() { Name="MIT"}
            });
        }
    }
}

