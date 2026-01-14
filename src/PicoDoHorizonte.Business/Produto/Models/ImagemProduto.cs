using PicoDoHorizonte.Business.Models;

namespace PicoDoHorizonte.Business.Produto.Models;

/// <summary>
/// Representa uma imagem associada a um produto.
/// Cada produto pode ter até 4 imagens.
/// </summary>
public class ImagemProdutoModel : Entity
{
    public Guid ProdutoId { get; set; }

    /// <summary>
    /// Nome do arquivo da imagem armazenado localmente.
    /// </summary>
    public string NomeArquivo { get; set; }

    /// <summary>
    /// Ordem de exibição da imagem (1 a 4).
    /// A imagem de ordem 1 é considerada a imagem principal.
    /// </summary>
    public int Ordem { get; set; }

    public ProdutoModel Produto { get; set; }
}
