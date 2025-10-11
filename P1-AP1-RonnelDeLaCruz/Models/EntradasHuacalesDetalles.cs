using RegistroHuacales.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace P1_AP1_RonnelDeLaCruz.Models;

public class EntradasHuacalesDetalles
{
    [Key]
    public int DetalleId { get; set; }

    public int IdEntrada { get; set; }

    public int TipoId { get; set; }

    [ForeignKey("TipoId")]
    [InverseProperty("EntradasHuacalesDetalles")]
    public TiposHuacales TipoHuacal { get; set; } = null!;

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0.")]
    public int Cantidad { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "El costo debe ser mayor a 0.")]
    public decimal Costo { get; set; }

    [ForeignKey("IdEntrada")]
    [InverseProperty("EntradasHuacalesDetalles")]
    public virtual EntradasHuacales EntradaHuacales { get; set; } = null!;
}
