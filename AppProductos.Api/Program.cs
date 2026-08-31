using AppProductos.Application.Interfaces;
using AppProductos.Application.Services;
using AppProductos.Infrastructure.Repositories;
using AppProductos.Api.Exceptions;


var builder = WebApplication.CreateBuilder(args);
var connectionString =
    builder.Configuration
        .GetConnectionString("SqlServer")
    ?? throw new InvalidOperationException(
        "No se encontró la cadena de conexión.");


builder.Services.AddControllers();
builder.Services.AddExceptionHandler<BusinessRuleExceptionHandler>();

builder.Services.AddScoped<IProductoRepository>( 
    _ => new ProductoRepository(connectionString)
);

builder.Services.AddScoped<ProductoService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Angular", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddExceptionHandler<BusinessRuleExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();
app.UseExceptionHandler();
app.UseHttpsRedirection();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("Angular");

app.MapControllers();

app.Run();
