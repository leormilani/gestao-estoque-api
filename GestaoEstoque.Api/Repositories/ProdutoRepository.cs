using GestaoEstoque.Api.Data;
using GestaoEstoque.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GestaoEstoque.Api.Repositories;

public class ProdutoRepository(AppDbContext context) : IProdutoRepository
{
    public async Task<List<Produto>> ListarAsync(bool? apenasAtivos = null)
    {
        var query = context.Produtos.AsNoTracking().AsQueryable();

        if (apenasAtivos.HasValue)
            query = query.Where(p => p.Ativo == apenasAtivos.Value);

        return await query.OrderBy(p => p.Id).ToListAsync();
    }

    public async Task<Produto?> ObterPorIdAsync(int id) =>
        await context.Produtos.FirstOrDefaultAsync(p => p.Id == id);

    public async Task<Produto?> ObterPorSkuAsync(string sku) =>
        await context.Produtos.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Sku.ToLower() == sku.ToLower());

    public async Task<Produto> AdicionarAsync(Produto produto)
    {
        context.Produtos.Add(produto);
        await context.SaveChangesAsync();
        return produto;
    }

    public async Task AtualizarAsync(Produto produto)
    {
        context.Produtos.Update(produto);
        await context.SaveChangesAsync();
    }

    public async Task RemoverAsync(Produto produto)
    {
        context.Produtos.Remove(produto);
        await context.SaveChangesAsync();
    }
}