using RegistroHuacales.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace P1_AP1_RonnelDeLaCruz.Models;

public class TiposHuacales
{
    [Key]
    public int TipoId { get; set; }

    [Required(ErrorMessage = "Debe de tener una Descripcion Obligatoria")]
    public string Descripcion { get; set; } = string.Empty;
    [Range(0, int.MaxValue, ErrorMessage = "La Existencia debe ser Mayor o igual a 0")]

    public int Existencia { get; set; }

    [InverseProperty("TipoHuacal")]
    public virtual ICollection<EntradasHuacalesDetalles> EntradasHuacalesDetalles { get; set; } = new List<EntradasHuacalesDetalles>();
}
