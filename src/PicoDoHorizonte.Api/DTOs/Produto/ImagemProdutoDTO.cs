namespace PicoDoHorizonte.Api.DTOs.Produto;

/// <summary>
/// DTO para representar uma imagem de produto.
/// </summary>
public class ImagemProdutoDTO
{
    public Guid Id { get; set; }
    public string NomeArquivo { get; set; }
    public int Ordem { get; set; }
}
