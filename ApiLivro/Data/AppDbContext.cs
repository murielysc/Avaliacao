using Microsoft.EntityFrameworkCore;
using ApiLivro.Models;

namespace ApiLivro.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) :
            base(options)
        {
        }
        public DbSet<Livro> Livros  { get; set; }
    }
}
