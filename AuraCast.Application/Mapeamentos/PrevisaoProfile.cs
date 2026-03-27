using AutoMapper;
using AuraCast.Domain.Entidades;
using AuraCast.Application.DTOs;

namespace AuraCast.Application.Mapeamentos
{
    public class PrevisaoProfile : Profile
    {
        public PrevisaoProfile()
        {
            CreateMap<Previsao, PrevisaoDTO>()
            .ForMember(destino => destino.MensagemAmigavel,
                opcoes => opcoes.MapFrom(origem => $"A temperatura em {origem.Cidade} é de {origem.TemperaturaCelsius}°C."));
        }
    }
}