using System.ComponentModel.DataAnnotations;

namespace GestaoEstoque.Api.DTOs;

public record ProdutoRequest(
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 120 caracteres.")]
    string Nome,

    [Required(ErrorMessage = "O SKU é obrigatório.")]
    [StringLength(40, ErrorMessage = "O SKU deve ter no máximo 40 caracteres.")]
    string Sku,

    [Range(0.01, double.MaxValue, ErrorMessage = "O preço deve ser maior que zero.")]
    decimal Preco,

    [Range(0, int.MaxValue, ErrorMessage = "A quantidade não pode ser negativa.")]
    int QuantidadeEstoque
);

public record AtualizarEstoqueRequest(
    [Range(0, int.MaxValue, ErrorMessage = "A quantidade não pode ser negativa.")]
    int QuantidadeEstoque
);

public record ProdutoResponse(
    int Id,
    string Nome,
    string Sku,
    decimal Preco,
    int QuantidadeEstoque,
    bool Ativo,
    DateTime CriadoEm
);