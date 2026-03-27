using AuraCast.Domain.Entidades;

namespace AuraCast.Application.Interfaces
{
    public interface IPrevisaoManager
    {
        Task<Previsao> BuscarPrevisaoComCacheAsync(string cidade);
    }
}