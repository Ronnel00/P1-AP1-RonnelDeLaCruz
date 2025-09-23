using System.Collections.Generic;

namespace P1_AP1_RonnelDeLaCruz.Components.DAL;

public class Contexto
{
    public Contexto(DbContextOptions<Contexto> options) : base(options) { }

    public DbSet<Registros> Registro { get; set; }
}
