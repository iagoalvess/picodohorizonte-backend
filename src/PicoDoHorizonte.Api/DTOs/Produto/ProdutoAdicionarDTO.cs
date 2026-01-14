using System.ComponentModel.DataAnnotations;

namespace PicoDoHorizonte.Api.DTOs.Produto;

public class ProdutoAdicionarDTO
{
    [Required(ErrorMessage = "O campo {0} é obrigatório")]
    public Guid CategoriaId { get; set; }

    [Required(ErrorMessage = "O campo {0} é obrigatório")]
    public string Nome { get; set; }

    [Required(ErrorMessage = "O campo {0} é obrigatório")]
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
    /// Arquivos de imagem enviados pelo formulário (multipart/form-data).
    /// Permite até 4 imagens por produto.
    /// </summary>
    [Required(ErrorMessage = "Pelo menos uma imagem do produto é obrigatória")]
    [MaxLength(4, ErrorMessage = "O produto pode ter no máximo 4 imagens")]
    public List<IFormFile> ImagensUpload { get; set; }
}