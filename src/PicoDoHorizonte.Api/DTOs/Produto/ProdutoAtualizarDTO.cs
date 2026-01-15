using System.ComponentModel.DataAnnotations;

namespace PicoDoHorizonte.Api.DTOs.Produto;

public class ProdutoAtualizarDTO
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
    /// Novas imagens a serem adicionadas ao produto (opcional).
    /// O total de imagens (existentes + novas) não pode ultrapassar 4.
    /// </summary>
    [MaxLength(4, ErrorMessage = "O produto pode ter no máximo 4 imagens")]
    public List<IFormFile>? ImagensUpload { get; set; }

    /// <summary>
    /// IDs das imagens existentes que devem ser removidas.
    /// </summary>
    public List<Guid>? ImagensRemover { get; set; }

    /// <summary>
    /// Lista contendo o ID da imagem e a nova posição desejada.
    /// </summary>
    public List<ImagemOrdemDTO>? ImagensReordenar { get; set; }
}

public class ImagemOrdemDTO
{
    public Guid Id { get; set; }
    public int Ordem { get; set; }
}