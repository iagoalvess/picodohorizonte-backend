using PicoDoHorizonte.Business.Categoria.Models;
using PicoDoHorizonte.Business.Models;

namespace PicoDoHorizonte.Business.Produto.Models;

/// <summary>
/// Representa um produto (bebida) no catálogo.
/// </summary>
public class ProdutoModel : Entity
{
    public Guid CategoriaId { get; set; }
    public string Nome { get; set; }
    public string Descricao { get; set; }
    public decimal Valor { get; set; }
    public bool Ativo { get; set; }

    /// <summary>
    /// Volume da bebida (ex: "750ml", "1L", "350ml").
    /// </summary>
    public string Volume { get; set; } = string.Empty;

    /// <summary>
    /// Teor alcoólico da bebida em percentual (ex: 13.5 para 13,5%).
    /// </summary>
    public decimal TeorAlcoolico { get; set; }

    /// <summary>
    /// URL amigável para SEO gerada a partir do nome do produto.
    /// Deve ser único no banco de dados.
    /// </summary>
    public string Slug { get; set; } = string.Empty;

    /// <summary>
    /// Coleção de eventos de analytics do produto.
    /// </summary>
    public ICollection<ProdutoAnalyticsModel> Analytics { get; set; } = new List<ProdutoAnalyticsModel>();

    public CategoriaModel Categoria { get; set; }

    /// <summary>
    /// Coleção de imagens do produto (máximo 4 imagens).
    /// </summary>
    public ICollection<ImagemProdutoModel> Imagens { get; set; } = new List<ImagemProdutoModel>();
}