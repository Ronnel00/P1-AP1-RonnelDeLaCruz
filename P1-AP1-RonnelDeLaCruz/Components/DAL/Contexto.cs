using Microsoft.EntityFrameworkCore;
using RegistroHuacales.Models;

namespace RegistroHuacales.DAL
{
    public class Contexto : DbContext
    {
        public Contexto(DbContextOptions<Contexto> options) : base(options) { }

        public DbSet<EntradasHuacales> EntradasHuacales { get; set; }
    }
}
