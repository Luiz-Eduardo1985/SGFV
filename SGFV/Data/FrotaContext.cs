using System.Reflection.Emit;
using SGFV.Models;
using Microsoft.EntityFrameworkCore;

namespace SGFV.Data
{
    public class FrotaContext : DbContext
    {
        public FrotaContext(DbContextOptions<FrotaContext> options) : base(options) { }

        public DbSet<Veiculo> Veiculos { get; set; }
        public DbSet<Manutencao> Manutencoes { get; set; }
        public DbSet<Abastecimento> Abastecimentos { get; set; }
        public DbSet<Alocacao> Alocacoes { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Peca> Pecas { get; set; }


    }
}
