using GestaoEstoque.Api.DTOs;

namespace GestaoEstoque.Api.Services;

public interface IProdutoService
{
    Task<List<ProdutoResponse>> ListarAsync(bool? apenasAtivos = null);
    Task<ProdutoResponse> ObterPorIdAsync(int id);
    Task<ProdutoResponse> CriarAsync(ProdutoRequest request);
    Task<ProdutoResponse> AtualizarAsync(int id, ProdutoRequest request);
    Task<ProdutoResponse> AtualizarEstoqueAsync(int id, AtualizarEstoqueRequest request);
    Task RemoverAsync(int id);
}