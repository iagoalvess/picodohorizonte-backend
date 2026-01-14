using Microsoft.AspNetCore.Http;

namespace PicoDoHorizonte.Api.Services;

public interface IUploadService
{
    /// <summary>
    /// Realiza o upload e retorna o nome do arquivo salvo ou a URL relativa/absoluta.
    /// </summary>
    Task<string> UploadArquivo(IFormFile arquivo, string nomeArquivo);

    /// <summary>
    /// Remove o arquivo do armazenamento.
    /// </summary>
    Task DeletarArquivo(string nomeArquivo);

    /// <summary>
    /// Monta a URL completa pública para consumo.
    /// </summary>
    string ObterUrlCompleta(string nomeArquivo);
}