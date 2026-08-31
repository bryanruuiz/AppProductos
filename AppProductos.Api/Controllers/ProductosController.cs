
using Microsoft.AspNetCore.Mvc;
using AppProductos.Domain.Entities;
using AppProductos.Api.DTOs;
namespace AppProductos.Api.Controllers;
using AppProductos.Application.Services;

[ApiController]
[Route("api/[controller]")]
public class ProductosController : ControllerBase
{
private readonly ProductoService _productoService;

public ProductosController(
    ProductoService productoService)
{
    _productoService = productoService;
}

    [HttpGet]
public async Task<IActionResult> ObtenerTodos()
{
    var productos =
        await _productoService.ObtenerTodosAsync();

    return Ok(productos);
}


[HttpGet("{id}")]
public async Task<IActionResult> ObtenerPorId(int id)
{
    var producto =
        await _productoService.ObtenerPorIdAsync(id);

    if (producto is null)
    {
        return NotFound();
    }

    return Ok(producto);
}



[HttpPost]
public async Task<ActionResult<Producto>> Crear(
    [FromBody] CrearProductoDto productoDto)
{
    var producto = new Producto
    {
        Nombre = productoDto.Nombre,
        Precio = productoDto.Precio,
        Stock = productoDto.Stock
    };

    var productoCreado =
        await _productoService.CrearAsync(producto);

    return CreatedAtAction(
        nameof(ObtenerPorId),
        new { id = productoCreado.Id },
        productoCreado
    );
}


[HttpPut("{id}")]
public async Task<ActionResult<Producto>> Actualizar(
    int id,
    [FromBody] ActualizarProductoDto productoDto)
{
    var producto = new Producto
    {
        Id = id,
        Nombre = productoDto.Nombre,
        Precio = productoDto.Precio,
        Stock = productoDto.Stock
    };

    var actualizado =
        await _productoService
            .ActualizarAsync(producto);

    if (!actualizado)
    {
        return NotFound();
    }

    return Ok(producto);
}

[HttpDelete("{id}")]
public async Task<IActionResult> Eliminar(int id)
{
    var eliminado =
        await _productoService.EliminarAsync(id);

    if (!eliminado)
    {
        return NotFound();
    }

    return NoContent();
}
}

