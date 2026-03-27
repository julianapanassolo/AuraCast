using AuraCast.Application.Interfaces;
using AuraCast.Domain.Entidades;

namespace AuraCast.Application.Servicos
{
    public class PrevisaoManager : IPrevisaoManager
    {
        private readonly IPrevisaoRepository _repository;
        private readonly IMeteorologiaExternaService _externaService;

        public PrevisaoManager(IPrevisaoRepository repository, IMeteorologiaExternaService externaService)
        {
            _repository = repository;
            _externaService = externaService;
        }

        public async Task<Previsao> BuscarPrevisaoComCacheAsync(string cidade)
        {
            var cache = await _repository.ObterUltimaPorCidadeAsync(cidade);
            
            if (cache != null)
            {
                var tempoDesdeUltimaAtualizacao = DateTime.UtcNow - cache.DataCache;

                if (tempoDesdeUltimaAtualizacao.TotalMinutes < 20)
                {
                    return cache;
                }
            }

            var novaPrevisao = await _externaService.ObterPrevisaoPorCidadeAsync(cidade);
            await _repository.AdicionarAsync(novaPrevisao);

            return novaPrevisao;
        }
    }
}