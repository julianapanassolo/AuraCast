namespace AuraCast.Domain.Entidades
{
    public class Previsao
    {
        public int Id { get; set; }

        public string Cidade { get; set; } = string.Empty;

        public double TemperaturaCelsius { get; set; }
        public string Condicao { get; set; } = string.Empty;
        public double VelocidadeVentoKmH { get; set; }

        public DateTime DataCache { get; set; }
    }
}