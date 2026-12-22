using GestaoEstoque.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GestaoEstoque.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Produto> Produtos => Set<Produto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Produto>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Nome).IsRequired().HasMaxLength(120);
            entity.Property(p => p.Sku).IsRequired().HasMaxLength(40);
            entity.Property(p => p.Preco).HasPrecision(18, 2);
        });
    }
}