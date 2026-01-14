using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using PicoDoHorizonte.Api.Services;

namespace PicoDoHorizonte.Api.Services;

public class AzureBlobStorageService : IUploadService
{
    private readonly BlobContainerClient _containerClient;
    private readonly string _containerBaseUrl;

    public AzureBlobStorageService(IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("AzureStorage");
        var containerName = "produtos";

        var blobServiceClient = new BlobServiceClient(connectionString);
        _containerClient = blobServiceClient.GetBlobContainerClient(containerName);

        _containerClient.CreateIfNotExists(PublicAccessType.Blob);

        _containerBaseUrl = _containerClient.Uri.AbsoluteUri;
    }

    public async Task<string> UploadArquivo(IFormFile arquivo, string nomeArquivo)
    {
        try
        {
            var blobClient = _containerClient.GetBlobClient(nomeArquivo);

            var blobHttpHeader = new BlobHttpHeaders { ContentType = arquivo.ContentType };

            await using var stream = arquivo.OpenReadStream();

            await blobClient.UploadAsync(stream, new BlobUploadOptions
            {
                HttpHeaders = blobHttpHeader
            });

            return nomeArquivo;
        }
        catch (Exception ex)
        {
            throw new Exception("Erro ao comunicar com Azure Blob Storage", ex);
        }
    }

    public async Task DeletarArquivo(string nomeArquivo)
    {
        var blobClient = _containerClient.GetBlobClient(nomeArquivo);
        await blobClient.DeleteIfExistsAsync();
    }

    public string ObterUrlCompleta(string nomeArquivo)
    {
        if (string.IsNullOrEmpty(nomeArquivo)) return null;

        var baseUrl = _containerBaseUrl.EndsWith("/") ? _containerBaseUrl : $"{_containerBaseUrl}/";
        return $"{baseUrl}{nomeArquivo}";
    }
}