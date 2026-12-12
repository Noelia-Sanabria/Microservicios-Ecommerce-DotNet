using Customer.Api.Middlewares;
using Customer.Application.DTOs;
using Customer.Application.Mappings;
using Customer.Application.UseCases;
using Customer.Application.Validators;
using Customer.Domain.Interfaces;
using Customer.Infrastructure.Data;
using Customer.Infrastructure.Repositories;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);


// -------------------------
// CONFIGURACIÓN DE SERILOG
// -------------------------
builder.Host.UseSerilog((context, configuration) =>
{
    configuration.ReadFrom.Configuration(context.Configuration);
});


// -------------------------
// SERVICIOS DE LA API
// -------------------------
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// -------------------------
// AUTOMAPPER
// -------------------------
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<CustomerMapping>();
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
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();


// -------------------------
// CASOS DE USO
// -------------------------
builder.Services.AddScoped<GetCustomers>();
builder.Services.AddScoped<GetCustomerById>();
builder.Services.AddScoped<CreateCustomer>();
builder.Services.AddScoped<UpdateCustomer>();
builder.Services.AddScoped<DeleteCustomer>();


// -------------------------
// VALIDACIONES
// -------------------------
builder.Services.AddScoped<
    IValidator<CustomerRequestDto>,
    CustomerRequestDtoValidator>();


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