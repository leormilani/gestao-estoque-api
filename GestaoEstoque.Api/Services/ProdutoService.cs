using GestaoEstoque.Api.DTOs;
using GestaoEstoque.Api.Exceptions;
using GestaoEstoque.Api.Models;
using GestaoEstoque.Api.Repositories;

namespace GestaoEstoque.Api.Services;

public class ProdutoService(IProdutoRepository repository) : IProdutoService
{
    public async Task<List<ProdutoResponse>> ListarAsync(bool? apenasAtivos = null)
    {
        var produtos = await repository.ListarAsync(apenasAtivos);
        return produtos.Select(MapToResponse).ToList();
    }

    public async Task<ProdutoResponse> ObterPorIdAsync(int id)
    {
        var produto = await BuscarOuFalharAsync(id);
        return MapToResponse(produto);
    }

    public async Task<ProdutoResponse> CriarAsync(ProdutoRequest request)
    {
        var skuNormalizado = request.Sku.Trim().ToUpperInvariant();
        var existente = await repository.ObterPorSkuAsync(skuNormalizado);

        if (existente is not null)
            throw new ConflictException($"Já existe um produto cadastrado com o SKU '{skuNormalizado}'.");

        var produto = new Produto
        {
            Nome = request.Nome.Trim(),
            Sku = skuNormalizado,
            Preco = request.Preco,
            QuantidadeEstoque = request.QuantidadeEstoque,
            Ativo = true,
            CriadoEm = DateTime.UtcNow
        };

        var criado = await repository.AdicionarAsync(produto);
        return MapToResponse(criado);
    }

    public async Task<ProdutoResponse> AtualizarAsync(int id, ProdutoRequest request)
    {
        var produto = await BuscarOuFalharAsync(id);
        var skuNormalizado = request.Sku.Trim().ToUpperInvariant();

        var existente = await repository.ObterPorSkuAsync(skuNormalizado);
        if (existente is not null && existente.Id != id)
            throw new ConflictException($"Já existe outro produto cadastrado com o SKU '{skuNormalizado}'.");

        produto.Nome = request.Nome.Trim();
        produto.Sku = skuNormalizado;
        produto.Preco = request.Preco;
        produto.QuantidadeEstoque = request.QuantidadeEstoque;

        await repository.AtualizarAsync(produto);
        return MapToResponse(produto);
    }

    public async Task<ProdutoResponse> AtualizarEstoqueAsync(int id, AtualizarEstoqueRequest request)
    {
        var produto = await BuscarOuFalharAsync(id);
        produto.QuantidadeEstoque = request.QuantidadeEstoque;

        await repository.AtualizarAsync(produto);
        return MapToResponse(produto);
    }

    public async Task RemoverAsync(int id)
    {
        var produto = await BuscarOuFalharAsync(id);
        await repository.RemoverAsync(produto);
    }

    private async Task<Produto> BuscarOuFalharAsync(int id)
    {
        var produto = await repository.ObterPorIdAsync(id);
        return produto ?? throw new NotFoundException($"Produto com ID {id} não foi encontrado.");
    }

    private static ProdutoResponse MapToResponse(Produto produto) =>
        new(
            produto.Id,
            produto.Nome,
            produto.Sku,
            produto.Preco,
            produto.QuantidadeEstoque,
            produto.Ativo,
            produto.CriadoEm
        );
}