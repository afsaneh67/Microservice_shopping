using Asp.Versioning;
using Commom.Logging;
using EventBus.Messages.Common;
using Mapster;
using MapsterMapper;
using MassTransit;
using Ordering.Api.EventBusConsumer;
using Ordering.Api.Extensions;
using Ordering.Application;
using Ordering.Application.Mapping;
using Ordering.Core.Repositories;
using Ordering.Infrustucture;
using Ordering.Infrustucture.Data;
using Ordering.Infrustucture.Services;
using Serilog;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog(Logging.ConfigureLogger);
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

//api Version
builder.Services.AddApiVersioning(o =>
{
    o.DefaultApiVersion = new ApiVersion(1, 0);
    o.AssumeDefaultVersionWhenUnspecified = true;
    o.ReportApiVersions = true;

});

//add swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(a =>
{
    a.SwaggerDoc("v1", new() { Title = "Order Api", Version = "v1", Description = "Order Api" });
});




builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureService(builder.Configuration);



//RabbitMQ :Consumer
builder.Services.AddScoped<BasketOrderingConsumer>();
builder.Services.AddScoped<BasketOrderingConsumerV2>();
builder.Services.AddMassTransit(conf =>
{
    conf.AddConsumer<BasketOrderingConsumer>();
    conf.AddConsumer<BasketOrderingConsumerV2>();
    conf.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(builder.Configuration["EventBusSettings:HostAddress"]);

        //provide Queue Name with Consumer Settings
        cfg.ReceiveEndpoint(EventBusConstant.BasketCheckoutEvent, e => {
            e.ConfigureConsumer<BasketOrderingConsumer>(context);
        });
        cfg.ReceiveEndpoint(EventBusConstant.BasketCheckoutEventV2, e => {
            e.ConfigureConsumer<BasketOrderingConsumerV2>(context);
        });

    });

});
builder.Services.AddMassTransitHostedService();

//Migration on DB
var app = builder.Build();
await app.MigrationDatabase <OrderContext>(async (context, services) => { 
    var logger=services.GetService<ILogger<OrderSeedData>>();
    await OrderSeedData.SeedAsync(context, logger);
});


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
