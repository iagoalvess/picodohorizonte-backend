using System.ComponentModel.DataAnnotations;

namespace PicoDoHorizonte.Api.DTOs.Produto;

/// <summary>
/// Objeto de transferência de dados para a entidade Produto.
/// </summary>
public class ProdutoDTO
{
    [Key]
    public Guid Id { get; set; }

    [Required(ErrorMessage = "O campo {0} é obrigatório")]
    public Guid CategoriaId { get; set; }

    [Required(ErrorMessage = "O campo {0} é obrigatório")]
    [StringLength(200, ErrorMessage = "O campo {0} precisa ter entre {2} e {1} caracteres", MinimumLength = 2)]
    public string Nome { get; set; }

    [Required(ErrorMessage = "O campo {0} é obrigatório")]
    [StringLength(1000, ErrorMessage = "O campo {0} precisa ter entre {2} e {1} caracteres", MinimumLength = 2)]
    public string Descricao { get; set; }

    [Required(ErrorMessage = "O campo {0} é obrigatório")]
    public decimal Valor { get; set; }

    public bool Ativo { get; set; }

    /// <summary>
    /// Volume da bebida (ex: "750ml", "1L").
    /// </summary>
    [Required(ErrorMessage = "O campo {0} é obrigatório")]
    [StringLength(20, ErrorMessage = "O campo {0} precisa ter no máximo {1} caracteres")]
    public string Volume { get; set; }

    /// <summary>
    /// Teor alcoólico da bebida em percentual (ex: 13.5 para 13,5%).
    /// </summary>
    [Required(ErrorMessage = "O campo {0} é obrigatório")]
    [Range(0, 100, ErrorMessage = "O campo {0} deve estar entre {1} e {2}")]
    public decimal TeorAlcoolico { get; set; }

    /// <summary>
    /// URL amigável para SEO (gerada automaticamente a partir do nome).
    /// </summary>
    public string Slug { get; set; }

    public string NomeCategoria { get; set; }

    /// <summary>
    /// Lista de imagens do produto (até 4 imagens).
    /// </summary>
    public IEnumerable<ImagemProdutoDTO> Imagens { get; set; }
}