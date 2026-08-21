using System.ComponentModel.DataAnnotations;

namespace AppProductos.Api.DTOs;

public class ActualizarProductoDto
{
    [Required]
    [MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Range(0.01, 99999999.99)]
    public decimal Precio { get; set; }

    [Range(0, int.MaxValue)]
    public int Stock { get; set; }
}