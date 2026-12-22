using GestaoEstoque.Api.Models;

namespace GestaoEstoque.Api.Repositories;

public interface IProdutoRepository
{
    Task<List<Produto>> ListarAsync(bool? apenasAtivos = null);
    Task<Produto?> ObterPorIdAsync(int id);
    Task<Produto?> ObterPorSkuAsync(string sku);
    Task<Produto> AdicionarAsync(Produto produto);
    Task AtualizarAsync(Produto produto);
    Task RemoverAsync(Produto produto);
}