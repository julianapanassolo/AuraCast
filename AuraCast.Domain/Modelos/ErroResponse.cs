
namespace AuraCast.Domain.Modelos
{
    public class ErroResponse
    {
        public int StatusCode { get; set; }
        public string? Mensagem { get; set; }
        public string? Detalhes { get; set; }
    }
}