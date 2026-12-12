using Order.Application.Services;
using Order.Infrastructure.ExternalServices;
using Microsoft.EntityFrameworkCore;
using Order.Application.Mappings;
using Order.Domain.Interfaces;
using Order.Infrastructure.Data;
using Order.Infrastructure.Repositories;
using Serilog;
using Order.Application.UseCases;
using FluentValidation;
using Order.Application.DTOs;
using Order.Application.Validators;
using Order.Api.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// -------------------------
// CONFIGURACIÓN DE SERILOG
// -------------------------
builder.Host.UseSerilog((context, configuration) =>
{
    configuration.ReadFrom.Configuration(context.Configuration);
});

// -------------------------
// AUTOMAPPER
// -------------------------
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<OrderMapping>();
});

// -------------------------
// BASE DE DATOS - EF CORE
// -------------------------
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"));
});

// -------------------------
// REPOSITORIO
// -------------------------
builder.Services.AddScoped<IOrderRepository, OrderRepository>();


// -------------------------
// SERVICIOS DE LA API
// -------------------------
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// -------------------------
// COMUNICACIÓN CON MICROSERVICIOS
// -------------------------

// Cliente HTTP para Customer.Api
builder.Services.AddHttpClient<ICustomerService, CustomerService>(client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["Microservices:CustomerApi"]!);
});

// Cliente HTTP para Product.Api
builder.Services.AddHttpClient<IProductService, ProductService>(client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["Microservices:ProductApi"]!);
});

// -------------------------
// CASOS DE USO
// -------------------------
builder.Services.AddScoped<GetOrders>();
builder.Services.AddScoped<GetOrderById>();
builder.Services.AddScoped<CreateOrder>();

// -------------------------
// VALIDACIONES
// -------------------------
builder.Services.AddScoped<
    IValidator<CreateOrderRequestDto>,
    CreateOrderRequestDtoValidator>();

// -------------------------
// CONSTRUCCIÓN DE LA APLICACIÓN
// -------------------------
var app = builder.Build();


// -------------------------
// SWAGGER
// -------------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// -------------------------
// MIDDLEWARE DE EXCEPCIONES
// -------------------------
app.UseMiddleware<ExceptionMiddleware>();

// -------------------------
// PIPELINE HTTP
// -------------------------
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();