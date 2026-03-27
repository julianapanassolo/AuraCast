using AuraCast.Domain.Entidades;

namespace AuraCast.Application.Servicos
{
    public interface IPrevisaoService
    {
        Task<Previsao> AdicionarPrevisaoAsync(Previsao novaPrevisao);
        Task<List<Previsao>> ObterTodasPrevisoesAsync();
        // ObterPorCidadeAsync
    }
}