

namespace AuraCast.Application.DTOs
{
    public class PrevisaoDTO
    {
        public string Cidade { get; set; } = string.Empty;
        public double TemperaturaCelsius { get; set; }
        public string Condicao { get; set; } = string.Empty;
        public string MensagemAmigavel { get; set; } = string.Empty;
    }
}