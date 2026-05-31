using System.Reflection;
using Commom.Logging;
using Discount.Api.Services;
using Discount.Application.Mapper;
using Discount.Application.Queries;
using Discount.Core.Interfaces;
using Discount.Infrustucture.Extensions;
using Discount.Infrustucture.Services;
using Serilog;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog(Logging.ConfigureLogger);
// Add services to the container.

builder.Services.AddControllers();

//add mapper
builder.Services.AddAutoMapper(typeof(DiscountProfile));


//add mediator
var assemblies = new Assembly[]
{
    Assembly.GetExecutingAssembly(),
   typeof(GetDiscountByIdQueryHandler).Assembly
};
builder.Services.AddMediatR(x=>x.RegisterServicesFromAssemblies(assemblies));


//DI
builder.Services.AddScoped<IDiscountRepository, DiscountRepository>();

//Grpc
builder.Services.AddGrpc();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();
app.MigrateDatabase<Program>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.MapOpenApi();
}

app.MapGrpcService<DiscountService>();
app.Map("/", async context => { await context.Response.WriteAsync("commucation with grpc"); });

app.UseAuthorization();

app.MapControllers();

app.Run();
