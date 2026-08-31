using System.Data;
using AppProductos.Application.Interfaces;
using AppProductos.Domain.Entities;
using Microsoft.Data.SqlClient;

namespace AppProductos.Infrastructure.Repositories;

public class ProductoRepository : IProductoRepository
{
    private readonly string _connectionString;

    public ProductoRepository(string connectionString)
    {
        _connectionString = connectionString;
    }


    public async Task<List<Producto>> ObtenerTodosAsync()
    {
        var productos = new List<Producto>();

        await using var connection =
            new SqlConnection(_connectionString);

        await using var command =
            new SqlCommand(
                "dbo.USP_Producto_ObtenerTodos",
                connection);

        command.CommandType =
            CommandType.StoredProcedure;

        await connection.OpenAsync();

        await using var reader =
            await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            var producto = new Producto
            {
                Id = reader.GetInt32(
                    reader.GetOrdinal("Id")),

                Nombre = reader.GetString(
                    reader.GetOrdinal("Nombre")),

                Precio = reader.GetDecimal(
                    reader.GetOrdinal("Precio")),

                Stock = reader.GetInt32(
                    reader.GetOrdinal("Stock"))
            };

            productos.Add(producto);
        }

        return productos;
    }


    public async Task<Producto?> ObtenerPorIdAsync(int id)
    {
        await using var connection =
            new SqlConnection(_connectionString);

        await using var command =
            new SqlCommand(
                "dbo.USP_Producto_ObtenerPorId",
                connection);

        command.CommandType =
            CommandType.StoredProcedure;

        command.Parameters.Add(
            new SqlParameter("@Id", SqlDbType.Int)
            {
                Value = id
            });

        await connection.OpenAsync();

        await using var reader =
            await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
        {
            return null;
        }

        return new Producto
        {
            Id = reader.GetInt32(
                reader.GetOrdinal("Id")),

            Nombre = reader.GetString(
                reader.GetOrdinal("Nombre")),

            Precio = reader.GetDecimal(
                reader.GetOrdinal("Precio")),

            Stock = reader.GetInt32(
                reader.GetOrdinal("Stock"))
        };
    }


public async Task<Producto> CrearAsync(Producto producto)
{
    await using var connection =
        new SqlConnection(_connectionString);

    await using var command =
        new SqlCommand(
            "dbo.USP_Producto_Crear",
            connection);

    command.CommandType =
        CommandType.StoredProcedure;

    command.Parameters.Add(
        new SqlParameter(
            "@Nombre",
            SqlDbType.VarChar,
            100)
        {
            Value = producto.Nombre
        });

    command.Parameters.Add(
        new SqlParameter(
            "@Precio",
            SqlDbType.Decimal)
        {
            Precision = 10,
            Scale = 2,
            Value = producto.Precio
        });

    command.Parameters.Add(
        new SqlParameter(
            "@Stock",
            SqlDbType.Int)
        {
            Value = producto.Stock
        });

    await connection.OpenAsync();

    var resultado =
        await command.ExecuteScalarAsync();

    producto.Id =
        Convert.ToInt32(resultado);

    return producto;
}


public async Task<bool> ActualizarAsync(
    Producto producto)
{
    await using var connection =
        new SqlConnection(_connectionString);

    await using var command =
        new SqlCommand(
            "dbo.USP_Producto_Actualizar",
            connection);

    command.CommandType =
        CommandType.StoredProcedure;

    command.Parameters.Add(
        new SqlParameter("@Id", SqlDbType.Int)
        {
            Value = producto.Id
        });

    command.Parameters.Add(
        new SqlParameter(
            "@Nombre",
            SqlDbType.VarChar,
            100)
        {
            Value = producto.Nombre
        });

    command.Parameters.Add(
        new SqlParameter(
            "@Precio",
            SqlDbType.Decimal)
        {
            Precision = 10,
            Scale = 2,
            Value = producto.Precio
        });

    command.Parameters.Add(
        new SqlParameter(
            "@Stock",
            SqlDbType.Int)
        {
            Value = producto.Stock
        });

    await connection.OpenAsync();

    var resultado =
        await command.ExecuteScalarAsync();

    var filasAfectadas =
        Convert.ToInt32(resultado);

    return filasAfectadas > 0;
}


   public async Task<bool> EliminarAsync(int id)
{
    await using var connection =
        new SqlConnection(_connectionString);

    await using var command =
        new SqlCommand(
            "dbo.USP_Producto_Eliminar",
            connection);

    command.CommandType =
        CommandType.StoredProcedure;

    command.Parameters.Add(
        new SqlParameter("@Id", SqlDbType.Int)
        {
            Value = id
        });

    await connection.OpenAsync();

    var filasAfectadas =
        await command.ExecuteNonQueryAsync();

    return filasAfectadas > 0;
}
}