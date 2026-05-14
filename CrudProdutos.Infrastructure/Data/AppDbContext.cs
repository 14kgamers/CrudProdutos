using CrudProdutos.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CrudProdutos.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Produto> Produtos { get; set; }
}