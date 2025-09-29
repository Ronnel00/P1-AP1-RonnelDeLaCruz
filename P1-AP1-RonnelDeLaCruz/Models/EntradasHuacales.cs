using System.ComponentModel.DataAnnotations;

namespace P1_AP1_RonnelDeLaCruz.Models;

public class EntradasHuacales
{
    [Key]
    public int RegistroId { get; set; }

    [Required(ErrorMessage = "El campo Registro es obligatorio.")]
    public string Registros { get; set; } = null;
}
