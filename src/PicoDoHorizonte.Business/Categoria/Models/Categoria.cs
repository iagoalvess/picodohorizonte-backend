using PicoDoHorizonte.Business.Models;

namespace PicoDoHorizonte.Business.Categoria.Models;

/// <summary>
/// Representa uma categoria de produtos (ex: Cervejas Artesanais, Destilados).
/// </summary>
public class CategoriaModel : Entity
{
    /// <summary>
    /// Nome da categoria.
    /// </summary>
    public string Nome { get; set; }

    /// <summary>
    /// Descrição detalhada da categoria para fins de exibição e SEO.
    /// </summary>
    public string Descricao { get; set; }

    // Relação com Produtos será adicionada posteriormente
    // public IEnumerable<Produto> Produtos { get; set; }
}