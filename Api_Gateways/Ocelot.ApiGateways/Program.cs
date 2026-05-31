using Commom.Logging;
using Commom.Logging.Correlations;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Ocelot.ApiGateways.Handlers;
using Ocelot.Cache.CacheManager;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;
using Serilog;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
//Add CorrelationId
builder.Services.AddTransient<ICorrelationIdGenerator, CorrelationIdGenerator>();
builder.Services.AddTransient<CorrelationDelegateHandler>();
builder.Services.AddHttpContextAccessor();


builder.Services.AddOcelot()
    .AddDelegatingHandler<CorrelationDelegateHandler>()
    .AddCacheManager(o => o.WithDictionaryHandle());

#region Identity
const string identityUrl = "https://host.docker.imternal:9009";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)//AuthenticationBuilder
    .AddJwtBearer("CatalogAuthSchema", o =>
    {
        //o.Authority = "https://localhost:9009";
        o.Audience = identityUrl;
        o.RequireHttpsMetadata = false;
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = identityUrl
        };

        o.BackchannelHttpHandler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        };

        o.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = ctx =>
            {
                Log.Error(ctx.Exception, "JWT Authentication failed for CatalogAuthScheme");
                return Task.CompletedTask;
            },
            OnChallenge = ctx =>
            {
                Log.Warning("JWT Challenge triggered for CatalogAuthScheme. Error: {Error}, Description: {ErrorDescription}", ctx.Error, ctx.ErrorDescription);
                return Task.CompletedTask;
            },
            OnForbidden = ctx =>
            {
                Log.Warning("JWT Forbidden for CatalogAuthScheme. User: {User}", ctx.HttpContext.User?.Identity?.Name);
                return Task.CompletedTask;
            }
        };

    }).AddJwtBearer("BasketAuthSchema", o =>
    {
        //o.Authority = "https://localhost:9009";
        o.Audience = identityUrl;
        o.RequireHttpsMetadata = false;
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = identityUrl
        };

        o.BackchannelHttpHandler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        };

        o.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = ctx =>
            {
                Log.Error(ctx.Exception, "JWT Authentication failed for BasketAuthSchema");
                return Task.CompletedTask;
            },
            OnChallenge = ctx =>
            {
                Log.Warning("JWT Challenge triggered for BasketAuthSchema. Error: {Error}, Description: {ErrorDescription}", ctx.Error, ctx.ErrorDescription);
                return Task.CompletedTask;
            },
            OnForbidden = ctx =>
            {
                Log.Warning("JWT Forbidden for BasketAuthSchema. User: {User}", ctx.HttpContext.User?.Identity?.Name);
                return Task.CompletedTask;
            }
        };

    });


#endregion


// بارگذاری پیکربندی ocelot
builder.Host.ConfigureAppConfiguration((env, config) =>
{
    var environmetName = env.HostingEnvironment?.EnvironmentName ?? "Development";
    config.AddJsonFile($"ocelot.{environmetName}.json", optional: true, reloadOnChange: true);
});

builder.Host.UseSerilog(Logging.ConfigureLogger);



var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.AddCorrelationIdMiddleware();
app.MapControllers();
app.MapGet("/", () => "Hello World!");

app.Use(async (context, next) =>
{
    var correlation = context.RequestServices.GetRequiredService<ICorrelationIdGenerator>();
    var correlationId = correlation.Get();
    Log.Information($"middleware CorelationId In ocelot:{correlationId}", correlationId);
    try { await next(); }
    catch (Exception ex)
    {
        Log.Error(ex, "Unhandled Exception in ocelot");
        throw;
    }
});


await app.UseOcelot();//ocelot
await app.RunAsync();//app.runAsync
