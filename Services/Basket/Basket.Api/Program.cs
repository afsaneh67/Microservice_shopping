using System.Reflection;
using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using Basket.Api.SwaggerOptions;
using Basket.Application.GrpcService;
using Basket.Application.Mapper;
using Basket.Application.Queries;
using Basket.Core.Repositories;
using Basket.Infrastucture.Repositories;
using Commom.Logging;
using MassTransit;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using Swashbuckle.AspNetCore.SwaggerGen;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog(Logging.ConfigureLogger);
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

//api Version
//builder.Services.AddApiVersioning(o =>
//{
//    o.DefaultApiVersion = new ApiVersion(1, 0);
//    o.AssumeDefaultVersionWhenUnspecified = true;
//    o.ReportApiVersions = true;

//});

//Api Versioning
builder.Services.AddApiVersioning(o =>
{
    o.DefaultApiVersion = new ApiVersion(1, 0);
    o.AssumeDefaultVersionWhenUnspecified = true;
    o.ReportApiVersions = true;//add api version to response header
})
.AddApiExplorer(options =>
{
    options.SubstituteApiVersionInUrl = true;
});
builder.Services.AddTransient<IConfigureOptions<SwaggerGenOptions>, SwaggerConfigOptions>();
//add swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(a =>
{
    a.SwaggerDoc("v1", new() { Title="Basket Api",Version="v1",Description="Basket Api"});
});

//Add autoMapper
builder.Services.AddAutoMapper(typeof(ProfileMapper));


//Add Mediator
var asseblies = new Assembly[]
{
Assembly.GetExecutingAssembly(),
typeof(GetBasketByUserNameQueryHandler).Assembly
};
builder.Services.AddMediatR(c=>c.RegisterServicesFromAssemblies(asseblies));

//Di
builder.Services.AddScoped<IBasketRepository, BasketRepository>();


//Redis Configurations
builder.Services.AddStackExchangeRedisCache(o =>
{
    o.Configuration = builder.Configuration.GetConnectionString("Redis");
});


//grpc setting
builder.Services.AddScoped<DiscountGrpcService>();
builder.Services.AddGrpcClient<DiscountProtoService.DiscountProtoServiceClient>(o =>
{
    o.Address = new Uri(builder.Configuration["GrpcSettings:DiscountUrl"]!);
});


//rabbitmq
builder.Services.AddMassTransit(conf =>
{
    conf.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(builder.Configuration["EventBusSettings:HostAddress"]);
    });

});

builder.Services.AddMassTransitHostedService();



#region identity
var authorizationPolicy = new AuthorizationPolicyBuilder()
    .RequireAuthenticatedUser().Build();

builder.Services.AddControllers(cof =>
{
    //[Authorize]
    cof.Filters.Add(new AuthorizeFilter(authorizationPolicy));
});

//Identity URL Docker
const string identityUrl = "https://host.docker.internal:9009";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = identityUrl;
        options.Audience = "Basket";//åãäÇã apiResourceÏÑ config.cs
        options.RequireHttpsMetadata = false;//httpdevelopment
        options.BackchannelHttpHandler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = HttpClientHandler.
            DangerousAcceptAnyServerCertificateValidator
        };
        //token Validation
        options.TokenValidationParameters = new TokenValidationParameters()
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidAudiences = ["Basket"],//åãäÇã apiResourceÏÑ config.cs
            ValidIssuers = [identityUrl]
        };

        //Logging
        options.IncludeErrorDetails = true;
        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = context =>
            {
                Console.WriteLine($"Auth failed:{context.Exception.Message}");
                return Task.CompletedTask;
            },
            OnTokenValidated = context =>
            {
                Console.WriteLine("Token validated successfully.");
                return Task.CompletedTask;
            }
        };
    });


#endregion


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        var versionDocProvide = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();
        foreach(var desc in versionDocProvide.ApiVersionDescriptions)
        {
            c.SwaggerEndpoint($"/swagger/{desc.GroupName}/swagger.json",
                $"Basket.Api - {desc.GroupName}");
        }
    });
}

app.UseHttpsRedirection();
//app.AddCorrelationIdMiddleware();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
