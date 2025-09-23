using System.ComponentModel.DataAnnotations;

namespace P1_AP1_RonnelDeLaCruz.Models;

public class Registro
{
    [Key]
    public int RegistroId { get; set; }

    [Required(ErrorMessage = "El campo Registro es obligatorio.")]
    public string Registro { get; set; } = null;
}
