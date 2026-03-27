using AuraCast.Domain.Entidades;

namespace AuraCast.Application.Interfaces
{
    public interface IMeteorologiaExternaService
    {
        Task<Previsao> ObterPrevisaoPorCidadeAsync(string cidade);
    }
}