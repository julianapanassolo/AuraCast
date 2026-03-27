using Microsoft.EntityFrameworkCore;
using AuraCast.Domain.Entidades;

namespace AuraCast.Infrastructure.Persistencia
{
    public class AuraCastDbContext : DbContext
    {
        public AuraCastDbContext(DbContextOptions<AuraCastDbContext> options) : base(options)
        {
        }

        public DbSet<Previsao> Previsoes { get; set; }
    }
}