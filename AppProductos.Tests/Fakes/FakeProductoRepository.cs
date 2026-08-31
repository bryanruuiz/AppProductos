using AppProductos.Application.Interfaces;
using AppProductos.Domain.Entities;

namespace AppProductos.Tests.Fakes;

public class FakeProductoRepository
    : IProductoRepository
{
    private readonly List<Producto> _productos =
    [
        new Producto
        {
            Id = 1,
            Nombre = "Agua",
            Precio = 2500,
            Stock = 20
        },

        new Producto
        {
            Id = 2,
            Nombre = "Galletas",
            Precio = 3500,
            Stock = 15
        }
    ];


    public Task<List<Producto>> ObtenerTodosAsync()
    {
        return Task.FromResult(_productos);
    }


    public Task<Producto?> ObtenerPorIdAsync(int id)
    {
        var producto =
            _productos.FirstOrDefault(
                producto => producto.Id == id
            );

        return Task.FromResult(producto);
    }


    public Task<Producto> CrearAsync(Producto producto)
    {
        producto.Id = _productos.Max(p => p.Id) + 1;

        _productos.Add(producto);

        return Task.FromResult(producto);
    }


    public Task<bool> ActualizarAsync(Producto producto)
    {
        var existente =
            _productos.FirstOrDefault(
                p => p.Id == producto.Id
            );

        if (existente is null)
        {
            return Task.FromResult(false);
        }

        existente.Nombre = producto.Nombre;
        existente.Precio = producto.Precio;
        existente.Stock = producto.Stock;

        return Task.FromResult(true);
    }


    public Task<bool> EliminarAsync(int id)
    {
        var producto =
            _productos.FirstOrDefault(
                p => p.Id == id
            );

        if (producto is null)
        {
            return Task.FromResult(false);
        }

        _productos.Remove(producto);

        return Task.FromResult(true);
    }
}