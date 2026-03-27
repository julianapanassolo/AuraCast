using AuraCast.Domain.Entidades;

namespace AuraCast.Application.Interfaces
{
    public interface IPrevisaoRepository
    {
        Task<Previsao> AdicionarAsync(Previsao novaPrevisao);
        Task<List<Previsao>> ObterTodasAsync();
        Task<Previsao?> ObterUltimaPorCidadeAsync(string cidade);
    }
}