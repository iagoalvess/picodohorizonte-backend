using System.ComponentModel.DataAnnotations;

namespace PicoDoHorizonte.Api.DTOs.Categorias;

/// <summary>
/// Modelo de visualização para transferência de dados da entidade Categoria.
/// </summary>
public class CategoriaDTO
{
    /// <summary>
    /// Identificador único da categoria.
    /// </summary>
    [Key]
    public Guid Id { get; set; }

    /// <summary>
    /// Nome da categoria. Obrigatório, entre 2 e 100 caracteres.
    /// </summary>
    [Required(ErrorMessage = "O campo {0} é obrigatório")]
    [StringLength(100, ErrorMessage = "O campo {0} precisa ter entre {2} e {1} caracteres", MinimumLength = 2)]
    public string Nome { get; set; }

    /// <summary>
    /// Descrição detalhada da categoria. Obrigatório, entre 2 e 500 caracteres.
    /// </summary>
    [Required(ErrorMessage = "O campo {0} é obrigatório")]
    [StringLength(500, ErrorMessage = "O campo {0} precisa ter entre {2} e {1} caracteres", MinimumLength = 2)]
    public string Descricao { get; set; }
}