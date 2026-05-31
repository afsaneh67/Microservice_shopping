using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using Mapster;
using MapsterMapper;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Ordering.Application.Behavior;
using Ordering.Application.Features.Queries;
using Ordering.Application.Mapping;

namespace Ordering.Application;
    public static class ApplicationServices
    {
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Mapster
        var typeAdapterConfig = TypeAdapterConfig.GlobalSettings;
        typeAdapterConfig.Scan(typeof(OrderMapper).Assembly);
        services.AddSingleton(typeAdapterConfig);
        services.AddScoped<IMapper, ServiceMapper>();
        //End Mapster


        //Add Mediator
        var asseblies = new Assembly[]
        {
Assembly.GetExecutingAssembly(),
typeof(GetOrdersByUserNameQueryHandler).Assembly
        };
        services.AddMediatR(c => c.RegisterServicesFromAssemblies(asseblies));
        //validator 
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        //PipeLine
        services.AddTransient(typeof(IPipelineBehavior<,>),typeof(ValidationsBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(UnhandledExceptionledBehavior<,>));
        return services;
    }
    }
