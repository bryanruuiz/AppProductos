using AppProductos.Application.Interfaces;
using AppProductos.Domain.Entities;
using AppProductos.Application.Exceptions;

namespace AppProductos.Application.Services;

public class ProductoService
{
    private readonly IProductoRepository _repository;

    public ProductoService(
        IProductoRepository repository)
    {
        _repository = repository;
    }


    public async Task<List<Producto>> ObtenerTodosAsync()
    {
        return await _repository.ObtenerTodosAsync();
    }


    public async Task<Producto?> ObtenerPorIdAsync(int id)
    {
        return await _repository.ObtenerPorIdAsync(id);
    }

public async Task<Producto> CrearAsync(
    Producto producto)
{
    if (producto.Stock > 10000)
    {
throw new BusinessRuleException(
    "El stock no puede superar las 10.000 unidades."
);
    }

    return await _repository.CrearAsync(producto);
}


public async Task<bool> ActualizarAsync(
    Producto producto)
{
    if (producto.Stock > 10000)
    {
throw new BusinessRuleException(
    "El stock no puede superar las 10.000 unidades."
);
    }

    return await _repository.ActualizarAsync(producto);
}

    public async Task<bool>
        EliminarAsync(int id)
    {
        return await
            _repository.EliminarAsync(id);
    }
}