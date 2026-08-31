using AppProductos.Application.Services;
using AppProductos.Application.Exceptions;
using AppProductos.Tests.Fakes;
using AppProductos.Domain.Entities;

namespace AppProductos.Tests.Services;

public class ProductoServiceTests
{
    [Fact]
    public async Task ObtenerTodos_DebeRetornarProductos()
    {
        // Arrange
        var repository =
            new FakeProductoRepository();

        var service =
            new ProductoService(repository);


        // Act
        var productos =
            await service.ObtenerTodosAsync();


        // Assert
        Assert.NotNull(productos);

        Assert.Equal(
            2,
            productos.Count
        );
    }




    [Fact]
public async Task ObtenerPorId_CuandoExiste_DebeRetornarProducto()
{
    // Arrange
    var repository =
        new FakeProductoRepository();

    var service =
        new ProductoService(repository);


    // Act
    var producto =
        await service.ObtenerPorIdAsync(1);


    // Assert
    Assert.NotNull(producto);

    Assert.Equal(
        "Agua",
        producto.Nombre
    );
}



[Fact]
public async Task ObtenerPorId_CuandoNoExiste_DebeRetornarNull()
{
    // Arrange
    var repository =
        new FakeProductoRepository();

    var service =
        new ProductoService(repository);


    // Act
    var producto =
        await service.ObtenerPorIdAsync(999);


    // Assert
    Assert.Null(producto);
}


[Fact]
public async Task Crear_DebeAsignarIdAlProducto()
{
    // Arrange
    var repository =
        new FakeProductoRepository();

    var service =
        new ProductoService(repository);

    var producto = new Producto
    {
        Nombre = "Café",
        Precio = 8000,
        Stock = 10
    };


    // Act
    var productoCreado =
        await service.CrearAsync(producto);


    // Assert
    Assert.True(
        productoCreado.Id > 0
    );

    Assert.Equal(
        "Café",
        productoCreado.Nombre
    );
}

[Fact]
public async Task Actualizar_CuandoExiste_DebeRetornarTrue()
{
    // Arrange
    var repository =
        new FakeProductoRepository();

    var service =
        new ProductoService(repository);

    var producto = new Producto
    {
        Id = 1,
        Nombre = "Agua con gas",
        Precio = 3000,
        Stock = 30
    };


    // Act
    var resultado =
        await service.ActualizarAsync(producto);


    // Assert
    Assert.True(resultado);
}


[Fact]
public async Task Actualizar_CuandoNoExiste_DebeRetornarFalse()
{
    var repository =
        new FakeProductoRepository();

    var service =
        new ProductoService(repository);

    var producto = new Producto
    {
        Id = 999,
        Nombre = "Producto inexistente",
        Precio = 1000,
        Stock = 1
    };


    var resultado =
        await service.ActualizarAsync(producto);


    Assert.False(resultado);
}

[Fact]
public async Task Eliminar_CuandoExiste_DebeRetornarTrue()
{
    var repository =
        new FakeProductoRepository();

    var service =
        new ProductoService(repository);


    var resultado =
        await service.EliminarAsync(1);


    Assert.True(resultado);
}

[Fact]
public async Task Crear_ConStockMayorA10000_DebeLanzarExcepcion()
{
    // Arrange
    var repository =
        new FakeProductoRepository();

    var service =
        new ProductoService(repository);

    var producto = new Producto
    {
        Nombre = "Producto masivo",
        Precio = 5000,
        Stock = 15000
    };


    // Act
    var excepcion =
        await Assert.ThrowsAsync<BusinessRuleException>(
            () => service.CrearAsync(producto)
        );


    // Assert
    Assert.Equal(
        "El stock no puede superar las 10.000 unidades.",
        excepcion.Message
    );
}

[Fact]
public async Task Crear_ConStock10000_DebeCrearProducto()
{
    var repository =
        new FakeProductoRepository();

    var service =
        new ProductoService(repository);

    var producto = new Producto
    {
        Nombre = "Producto limite",
        Precio = 5000,
        Stock = 10000
    };


    var resultado =
        await service.CrearAsync(producto);


    Assert.NotNull(resultado);

    Assert.True(resultado.Id > 0);
}
}
