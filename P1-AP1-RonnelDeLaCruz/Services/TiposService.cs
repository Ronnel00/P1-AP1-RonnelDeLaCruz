using Microsoft.EntityFrameworkCore;
using RegistroHuacales.DAL;
using P1_AP1_RonnelDeLaCruz.Models;

namespace P1_AP1_RonnelDeLaCruz.Services;

public class TiposService
{
    private readonly Contexto _context;

    public TiposService(Contexto context)
    {
        _context = context;
    }

    public async Task<List<TiposHuacales>> GetTiposAsync()
    {
        return await _context.Set<TiposHuacales>().AsNoTracking().ToListAsync();
    }

    public async Task<TiposHuacales?> GetTipoAsync(int id)
    {
        return await _context.Set<TiposHuacales>().FindAsync(id);
    }

    public async Task AddTipoAsync(TiposHuacales tipo)
    {
        _context.Add(tipo);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateTipoAsync(TiposHuacales tipo)
    {
        _context.Update(tipo);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteTipoAsync(int id)
    {
        var tipo = await _context.Set<TiposHuacales>().FindAsync(id);
        if (tipo != null)
        {
            _context.Remove(tipo);
            await _context.SaveChangesAsync();
        }
    }

    public async Task UpdateExistenciaAsync(int tipoId, int cantidad)
    {
        var tipo = await _context.Set<TiposHuacales>().FindAsync(tipoId);
        if (tipo != null)
        {
            tipo.Existencia = Math.Max(0, tipo.Existencia + cantidad);
            await _context.SaveChangesAsync();
        }
    }
}
