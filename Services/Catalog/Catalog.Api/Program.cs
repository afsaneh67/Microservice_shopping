using System.Reflection;
using Catalog.Application.Mapper;
using Catalog.Application.Queries.Types;
using Catalog.Core.Repositories;
using Catalog.Infrustucture.Data;
using Catalog.Infrustucture.Repositories;
using Commom.Logging;
using Commom.Logging.Correlations;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.IdentityModel.Tokens;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog(Logging.ConfigureLogger);
// Add services to the container.
builder.Services.AddControllers();


// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

//ApiVersioning
builder.Services.AddApiVersioning(o =>
{
    o.DefaultApiVersion = new Asp.Versioning.ApiVersion(1, 0);
    o.AssumeDefaultVersionWhenUnspecified = true;
    o.ReportApiVersions = true;

});

//swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o => {
    o.SwaggerDoc("v1",
    new() { Title = "myApi", Description = "test project", Version = "1.0" }
    );
});

//add AutoMapper
builder.Services.AddAutoMapper(typeof(ProfileMapper));

//add Mediator
var assemblies = new Assembly[]
{
    Assembly.GetExecutingAssembly(),
    typeof(GetAllProductTypesQueryHandler).Assembly
};
builder.Services.AddMediatR(x => x.RegisterServicesFromAssemblies(assemblies));



////DI repository
builder.Services.AddScoped<ICatalogContext, CatalogContext>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IBrandRepository, BrandRepository>();
builder.Services.AddScoped<ITypeRepository, TypeRepository>();
builder.Services.AddScoped<ICorrelationIdGenerator, CorrelationIdGenerator>();
builder.Services.AddHttpContextAccessor();

#region identity
var authorizationPolicy = new AuthorizationPolicyBuilder()
    .RequireAuthenticatedUser().Build();

builder.Services.AddControllers(cof =>
{
    //[Authorize]
    cof.Filters.Add(new AuthorizeFilter(authorizationPolicy));
});

//Identity URL Docker
const string IdentityUrl = "https://host.docker.internal:9009";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => {
        options.Authority= IdentityUrl;
        options.Audience = "Catalog";//åãäÇã apiResourceÏÑ config.cs
        options.RequireHttpsMetadata= false;//httpdevelopment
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
            ValidAudiences = ["Catalog"],//åãäÇã apiResourceÏÑ config.cs
            ValidIssuers = [IdentityUrl]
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

//Custom authorization Policies
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("CanRead", policy => policy.RequireClaim("scope", "catalog.read"));
    options.AddPolicy("CanWrite", policy => policy.RequireClaim("scope", "catalog.write"));
});

#endregion


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.AddCorrelationIdMiddleware();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
