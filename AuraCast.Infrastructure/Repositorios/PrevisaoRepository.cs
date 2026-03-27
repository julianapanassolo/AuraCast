using AuraCast.Application.Interfaces;
using AuraCast.Domain.Entidades;
using AuraCast.Infrastructure.Persistencia;
using Microsoft.EntityFrameworkCore;

namespace AuraCast.Infrastructure.Repositorios
{
    public class PrevisaoRepository : IPrevisaoRepository
    {
        private readonly AuraCastDbContext _context;

        public PrevisaoRepository(AuraCastDbContext context)
        {
            _context = context;
        }

        public async Task<Previsao> AdicionarAsync(Previsao novaPrevisao)
        {
            _context.Previsoes.Add(novaPrevisao);
            await _context.SaveChangesAsync();
            return novaPrevisao;
        }
        public async Task<List<Previsao>> ObterTodasAsync()
        {
            return await _context.Previsoes.ToListAsync();
        }
    
        public async Task<Previsao?> ObterUltimaPorCidadeAsync(string cidade)
        {
            return await _context.Previsoes
            .Where(p => p.Cidade == cidade)
            .OrderByDescending(p => p.DataCache)
            .FirstOrDefaultAsync();
        }
    }
}