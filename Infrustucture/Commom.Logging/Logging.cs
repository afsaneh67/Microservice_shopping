using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Events;
using Serilog.Exceptions;
using Serilog.Sinks.Elasticsearch;

namespace Commom.Logging;
public class Logging
{
    //configuration for all of the errors and logs
    public static Action<HostBuilderContext, LoggerConfiguration> ConfigureLogger => (context, loggerConfiguration) =>
        {
            var env = context.HostingEnvironment;
            loggerConfiguration.MinimumLevel.Information()
            .Enrich.FromLogContext()
            .Enrich.WithProperty("ApplicationName", env.ApplicationName)
            .Enrich.WithProperty("EnvironmetName", env.EnvironmentName)
            .Enrich.WithExceptionDetails()
            .MinimumLevel.Override("Default", LogEventLevel.Warning)
            .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
            .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Warning)
            .WriteTo.Console();


            if(context.HostingEnvironment.IsDevelopment())
            {
                loggerConfiguration
                .MinimumLevel.Override("Basket", LogEventLevel.Debug)
                .MinimumLevel.Override("Catalog", LogEventLevel.Debug)
                .MinimumLevel.Override("Discount", LogEventLevel.Debug)
                .MinimumLevel.Override("Ordering", LogEventLevel.Debug)
                //.MinimumLevel.Override("Ocelot.ApiGateways", LogEventLevel.Debug)
                //.MinimumLevel.Override("Ocelot", LogEventLevel.Debug)
                .MinimumLevel.Override("Common", LogEventLevel.Debug);
            }

            var elasticUri = context.Configuration.GetValue<string>("ElasticConfiguration:Uri");
            if(!string.IsNullOrEmpty(elasticUri))
            {
                loggerConfiguration.WriteTo.Elasticsearch(
                    new ElasticsearchSinkOptions(new Uri(elasticUri)) { 
                        AutoRegisterTemplate=true,
                        AutoRegisterTemplateVersion=AutoRegisterTemplateVersion.ESv8,
                        IndexFormat="ecommerce-logss-{0:yyyy.mm.dd}",
                        MinimumLogEventLevel=LogEventLevel.Debug
                    
                    });
            }

        };
    
}
