using Microsoft.EntityFrameworkCore;
using RegistroHuacales.DAL;
using RegistroHuacales.Models;

namespace RegistroHuacales.Services
{
    public class EntradasHuacalesService
    {
        private readonly Contexto _context;

        public EntradasHuacalesService(Contexto context)
        {
            _context = context;
        }

        public async Task<List<EntradasHuacales>> GetEntradas()
        {
            return await _context.EntradasHuacales.ToListAsync();
        }

        public async Task<EntradasHuacales> GetEntrada(int id)
        {
            return await _context.EntradasHuacales.FindAsync(id);
        }

        public async Task AddEntrada(EntradasHuacales entrada)
        {
            _context.EntradasHuacales.Add(entrada);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateEntrada(EntradasHuacales entrada)
        {
            _context.EntradasHuacales.Update(entrada);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteEntrada(int id)
        {
            var entrada = await _context.EntradasHuacales.FindAsync(id);
            if (entrada != null)
            {
                _context.EntradasHuacales.Remove(entrada);
                await _context.SaveChangesAsync();
            }
        }
    }
}
