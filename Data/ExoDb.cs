using ExoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ExoApi.Data
{
    public class ExoDb : DbContext
    {
        public ExoDb(DbContextOptions<ExoDb> options) : base(options) { }

        public DbSet<Projeto> Projetos => Set<Projeto>();
        public DbSet<Usuario> Usuarios => Set<Usuario>();
    }
}
