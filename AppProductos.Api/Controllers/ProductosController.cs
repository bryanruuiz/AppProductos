using System.Data;
using AppProductos.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using AppProductos.Api.DTOs;

namespace AppProductos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductosController : ControllerBase
{
    private readonly string _connectionString; //Tengo un texto privado llamado _connectionString que se establece al construir el controlador y después no debería cambiar.

    public ProductosController(IConfiguration configuration)     //constructor del controlador que recibe un objeto de configuración para obtener la cadena de conexión a la base de datos.
    {
        _connectionString = configuration.GetConnectionString("SqlServer")//nombre de la credencial guardada en secrets
            ?? throw new InvalidOperationException(
                "No se encontró la cadena de conexión a SQL Server.");
    }

    [HttpGet]
    public async Task<ActionResult<List<Producto>>> ObtenerTodos()
    {
        var productos = new List<Producto>();

        await using var connection =
            new SqlConnection(_connectionString);  //crea el objeto que representa nuestra conexión

        await using var command =
            new SqlCommand(
                "dbo.USP_Producto_ObtenerTodos",
                connection); //vamos a ejecutar ese SP con esa cadena de conexión

        command.CommandType = CommandType.StoredProcedure; //para que no interprete el nombre del SP como un query, sino como un procedimiento almacenado

        await connection.OpenAsync(); //abre la conexión a la base de datos

        await using var reader =
            await command.ExecuteReaderAsync(); //ejecuta el SP y devuelve un objeto que nos permite leer los resultados

        while (await reader.ReadAsync()) //mientras haya registros para leer, vamos a leerlos y agregarlos a la lista de productos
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

        return Ok(productos);
    }


[HttpGet("{id}")]
public async Task<ActionResult<Producto>> ObtenerPorId(int id)
{
    await using var connection =
        new SqlConnection(_connectionString);

    await using var command =
        new SqlCommand(
            "dbo.USP_Producto_ObtenerPorId",
            connection);

    command.CommandType = CommandType.StoredProcedure;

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
        return NotFound();
    }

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

    return Ok(producto);
}


[HttpPost]
public async Task<ActionResult<Producto>> Crear(
    [FromBody] CrearProductoDto productoDto) // Recibe el JSON enviado en el body y lo convierte en un CrearProductoDto.
{
    await using var connection =
        new SqlConnection(_connectionString); // Crea la conexión a SQL Server.

    await using var command =
        new SqlCommand(
            "dbo.USP_Producto_Crear",
            connection); // Prepara la ejecución del procedimiento almacenado para crear el producto.

    command.CommandType = CommandType.StoredProcedure; // Indica que el comando es un procedimiento almacenado, no una consulta SQL.

    command.Parameters.Add(
        new SqlParameter("@Nombre", SqlDbType.VarChar, 100)
        {
            Value = productoDto.Nombre // Envía el nombre recibido como parámetro @Nombre al procedimiento.
        }); 

    command.Parameters.Add(
        new SqlParameter("@Precio", SqlDbType.Decimal)
        {
            Precision = 10,
            Scale = 2,
            Value = productoDto.Precio // Envía el precio con hasta 10 dígitos y 2 decimales.
        });

    command.Parameters.Add(
        new SqlParameter("@Stock", SqlDbType.Int)
        {
            Value = productoDto.Stock // Envía el stock recibido como parámetro @Stock.
        });

    await connection.OpenAsync(); // Abre la conexión con la base de datos.

    var resultado = await command.ExecuteScalarAsync(); // Ejecuta el procedimiento y obtiene el único valor que devuelve: el Id creado.

    var id = Convert.ToInt32(resultado); // Convierte el Id devuelto por SQL a entero.

    var producto = new Producto
    {
        Id = id,
        Nombre = productoDto.Nombre,
        Precio = productoDto.Precio,
        Stock = productoDto.Stock
    }; // Construye el objeto producto que se devolverá al cliente.

    return CreatedAtAction(
    nameof(ObtenerPorId),
    new { id = producto.Id },
    producto
// Devuelve la respuesta HTTP 201 con la ubicación del nuevo recurso y el objeto producto creado.
); // Responde HTTP 201 con el producto creado.
}


[HttpPut("{id}")]
public async Task<ActionResult<Producto>> Actualizar(
    int id,
    [FromBody] ActualizarProductoDto productoDto)
{
    await using var connection =
        new SqlConnection(_connectionString);

    await using var command =
        new SqlCommand(
            "dbo.USP_Producto_Actualizar",
            connection);

    command.CommandType = CommandType.StoredProcedure;

    command.Parameters.Add(
        new SqlParameter("@Id", SqlDbType.Int)
        {
            Value = id
        });

    command.Parameters.Add(
        new SqlParameter("@Nombre", SqlDbType.VarChar, 100)
        {
            Value = productoDto.Nombre
        });

    command.Parameters.Add(
        new SqlParameter("@Precio", SqlDbType.Decimal)
        {
            Precision = 10,
            Scale = 2,
            Value = productoDto.Precio
        });

    command.Parameters.Add(
        new SqlParameter("@Stock", SqlDbType.Int)
        {
            Value = productoDto.Stock
        });

    await connection.OpenAsync();

    var resultado = await command.ExecuteScalarAsync();

    var filasAfectadas = Convert.ToInt32(resultado);

    if (filasAfectadas == 0)
    {
        return NotFound();
    }

    var producto = new Producto
    {
        Id = id,
        Nombre = productoDto.Nombre,
        Precio = productoDto.Precio,
        Stock = productoDto.Stock
    };

    return Ok(producto);
}


[HttpDelete("{id}")]
public async Task<IActionResult> Eliminar(int id)
{
    await using var connection =
        new SqlConnection(_connectionString);

    await using var command =
        new SqlCommand(
            "dbo.USP_Producto_Eliminar",
            connection);

    command.CommandType = CommandType.StoredProcedure;

    command.Parameters.Add(
        new SqlParameter("@Id", SqlDbType.Int)
        {
            Value = id
        });

    await connection.OpenAsync();

    var filasAfectadas =
        await command.ExecuteNonQueryAsync();

    if (filasAfectadas == 0)
    {
        return NotFound();
    }

    return NoContent();
}


}
