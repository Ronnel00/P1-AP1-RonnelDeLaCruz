using Microsoft.EntityFrameworkCore;
using P1_AP1_RonnelDeLaCruz.Models;
using RegistroHuacales.Models;

namespace RegistroHuacales.DAL
{
    public class Contexto : DbContext
    {
        public Contexto(DbContextOptions<Contexto> options) : base(options) { }

        public DbSet<EntradasHuacales> EntradasHuacales { get; set; }
        public DbSet<TiposHuacales> TiposHuacales { get; set; }
        public object EntradasHuacalesDetalles { get; internal set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<TiposHuacales>().HasData(
                 new List<TiposHuacales>()
                 {
            new()
            {
                TipoId = 1,
                Descripcion = "Huacales verdes",
            },
            new()
            {
                TipoId = 2,
                Descripcion = "Huacales azules",
            },
            new()
            {
                TipoId = 3,
                Descripcion = "Huacales Negros",
            },
                 }
             );
            base.OnModelCreating(modelBuilder);
        }
    }
}
