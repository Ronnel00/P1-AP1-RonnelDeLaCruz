using Microsoft.EntityFrameworkCore;
using RegistroHuacales.DAL;
using RegistroHuacales.Models;
using P1_AP1_RonnelDeLaCruz.Models;

namespace P1_AP1_RonnelDeLaCruz.Services;

public class EntradasService
{
    private readonly Contexto _context;

    public EntradasService(Contexto context)
    {
        _context = context;
    }

    public async Task<List<EntradasHuacales>> GetEntradasAsync()
    {
        return await _context.EntradasHuacales
            .Include(e => e.EntradasHuacalesDetalles!)
            .ThenInclude(d => d.TipoHuacal)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<EntradasHuacales?> GetEntradaAsync(int id)
    {
        return await _context.EntradasHuacales
            .Include(e => e.EntradasHuacalesDetalles!)
            .ThenInclude(d => d.TipoHuacal)
            .FirstOrDefaultAsync(e => e.IdEntrada == id);
    }

    public async Task AddEntradaAsync(EntradasHuacales entrada)
    {
        if (entrada.EntradasHuacalesDetalles == null || !entrada.EntradasHuacalesDetalles.Any())
        {
            return;
        }

        using var trx = await _context.Database.BeginTransactionAsync();
        try
        {
            _context.EntradasHuacales.Add(entrada);
            await _context.SaveChangesAsync();

            foreach (var det in entrada.EntradasHuacalesDetalles)
            {
                var tipo = await _context.Set<TiposHuacales>().FindAsync(det.TipoId);
                if (tipo != null)
                {
                    tipo.Existencia += det.Cantidad;
                }
            }

            await _context.SaveChangesAsync();
            await trx.CommitAsync();
        }
        catch (Exception)
        {
            await trx.RollbackAsync();
            throw;
        }
    }

    public async Task UpdateEntradaAsync(EntradasHuacales entrada, List<EntradasHuacalesDetalles> nuevosDetalles)
    {
        using var trx = await _context.Database.BeginTransactionAsync();
        try
        {
            var original = await _context.EntradasHuacales
                .Include(e => e.EntradasHuacalesDetalles!)
                .FirstOrDefaultAsync(e => e.IdEntrada == entrada.IdEntrada);

            if (original == null)
                return;

            _context.Entry(original).CurrentValues.SetValues(entrada);

            if (original.EntradasHuacalesDetalles is ICollection<EntradasHuacalesDetalles> detallesOriginales)
            {
                var detallesParaEliminar = detallesOriginales
                    .Where(orig => !nuevosDetalles.Any(nuevo => nuevo.DetalleId == orig.DetalleId))
                    .ToList();

                var detallesParaAgregar = nuevosDetalles
                    .Where(nuevo => nuevo.DetalleId == 0)
                    .ToList();

                foreach (var det in detallesParaEliminar)
                {
                    var tipo = await _context.Set<TiposHuacales>().FindAsync(det.TipoId);
                    if (tipo != null)
                        tipo.Existencia -= det.Cantidad;
                }

                _context.RemoveRange(detallesParaEliminar);

                foreach (var nuevo in detallesParaAgregar)
                {
                    var tipo = await _context.Set<TiposHuacales>().FindAsync(nuevo.TipoId);
                    if (tipo != null)
                        tipo.Existencia += nuevo.Cantidad;
                }

                foreach (var nuevo in nuevosDetalles)
                {
                    nuevo.TipoHuacal = null!;
                    if (nuevo.DetalleId == 0)
                    {
                        nuevo.IdEntrada = original.IdEntrada;
                        _context.Entry(nuevo).State = EntityState.Added;
                    }
                }

                original.EntradasHuacalesDetalles = nuevosDetalles;
            }

            _context.Entry(original).State = EntityState.Modified;

            await _context.SaveChangesAsync();
            await trx.CommitAsync();
        }
        catch (Exception)
        {
            await trx.RollbackAsync();
            throw;
        }
    }

    public async Task DeleteEntradaAsync(int id)
    {
        using var trx = await _context.Database.BeginTransactionAsync();
        try
        {
            var entrada = await _context.EntradasHuacales
                .Include(e => e.EntradasHuacalesDetalles!)
                .FirstOrDefaultAsync(e => e.IdEntrada == id);

            if (entrada == null)
                return;

            if (entrada.EntradasHuacalesDetalles is ICollection<EntradasHuacalesDetalles> detallesOriginales)
            {
                foreach (var det in detallesOriginales)
                {
                    var tipo = await _context.Set<TiposHuacales>().FindAsync(det.TipoId);
                    if (tipo != null)
                        tipo.Existencia -= det.Cantidad;
                }
                _context.RemoveRange(detallesOriginales);
            }

            _context.EntradasHuacales.Remove(entrada);

            await _context.SaveChangesAsync();
            await trx.CommitAsync();
        }
        catch (Exception)
        {
            await trx.RollbackAsync();
            throw;
        }
    }
}