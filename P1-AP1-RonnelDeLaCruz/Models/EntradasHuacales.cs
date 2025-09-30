using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
namespace RegistroHuacales.Models;

    public class EntradasHuacales
    {
        [Key]
        public int IdEntrada { get; set; }
        public DateTime Fecha { get; set; }
        public string? NombreCliente { get; set; }
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }
    }
