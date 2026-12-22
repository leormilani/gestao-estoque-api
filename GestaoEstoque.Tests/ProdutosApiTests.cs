using System.Net;
using System.Net.Http.Json;
using GestaoEstoque.Api.DTOs;
using Xunit;

namespace GestaoEstoque.Tests;

public class ProdutosApiTests(CustomWebApplicationFactory factory)
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Criar_E_Obter_Produto_DeveRetornar201_E_200()
    {
        var request = new ProdutoRequest("Teclado Mecânico", "TEC-001", 299.90m, 15);

        var postResponse = await _client.PostAsJsonAsync("/api/produtos", request);
        Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);

        var criado = await postResponse.Content.ReadFromJsonAsync<ProdutoResponse>();
        Assert.NotNull(criado);
        Assert.Equal("TEC-001", criado.Sku);
        Assert.True(criado.Ativo);

        var getResponse = await _client.GetAsync($"/api/produtos/{criado.Id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
    }

    [Fact]
    public async Task Criar_Produto_ComSkuDuplicado_DeveRetornar409()
    {
        var request = new ProdutoRequest("Rato Óptico", "MOU-777", 120.00m, 10);

        await _client.PostAsJsonAsync("/api/produtos", request);
        var duplicado = await _client.PostAsJsonAsync("/api/produtos", request);

        Assert.Equal(HttpStatusCode.Conflict, duplicado.StatusCode);
    }

    [Fact]
    public async Task AtualizarEstoque_DeveRetornar200_ComNovaQuantidade()
    {
        var request = new ProdutoRequest("Monitor 24", "MON-240", 890.00m, 5);
        var postResponse = await _client.PostAsJsonAsync("/api/produtos", request);
        var criado = await postResponse.Content.ReadFromJsonAsync<ProdutoResponse>();
        Assert.NotNull(criado);

        var patchResponse = await _client.PatchAsJsonAsync(
            $"/api/produtos/{criado.Id}/estoque",
            new AtualizarEstoqueRequest(40));

        Assert.Equal(HttpStatusCode.OK, patchResponse.StatusCode);
        var atualizado = await patchResponse.Content.ReadFromJsonAsync<ProdutoResponse>();
        Assert.NotNull(atualizado);
        Assert.Equal(40, atualizado.QuantidadeEstoque);
    }

    [Fact]
    public async Task Obter_ProdutoInexistente_DeveRetornar404()
    {
        var response = await _client.GetAsync("/api/produtos/999999");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}