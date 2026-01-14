namespace PicoDoHorizonte.Api.Services;

/// <summary>
/// Serviço responsável por manipular o salvamento de arquivos no disco local.
/// </summary>
public class UploadService
{
    private readonly string _imagensPath;

    public UploadService()
    {
        _imagensPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "imagens");
    }

    /// <summary>
    /// Realiza o upload do arquivo para a pasta wwwroot/imagens.
    /// </summary>
    /// <param name="arquivo">Arquivo recebido do formulário.</param>
    /// <param name="nomeArquivo">Nome único gerado para o arquivo.</param>
    /// <returns>True se o upload for bem sucedido, False caso contrário.</returns>
    public async Task<bool> UploadArquivo(IFormFile arquivo, string nomeArquivo)
    {
        if (arquivo == null || arquivo.Length <= 0) return false;

        if (!Directory.Exists(_imagensPath))
        {
            Directory.CreateDirectory(_imagensPath);
        }

        var path = Path.Combine(_imagensPath, nomeArquivo);

        if (File.Exists(path))
        {
            return false;
        }

        using (var stream = new FileStream(path, FileMode.Create))
        {
            await arquivo.CopyToAsync(stream);
        }

        return true;
    }
}