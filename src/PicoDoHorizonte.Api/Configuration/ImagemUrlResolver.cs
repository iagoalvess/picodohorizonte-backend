using AutoMapper;
using PicoDoHorizonte.Api.Services;
using PicoDoHorizonte.Business.Produto.Models;
using PicoDoHorizonte.Api.DTOs.Produto;

public class ImagemUrlResolver : IMemberValueResolver<ImagemProdutoModel, ImagemProdutoDTO, string, string>
{
    private readonly IUploadService _uploadService;

    public ImagemUrlResolver(IUploadService uploadService)
    {
        _uploadService = uploadService;
    }

    public string Resolve(ImagemProdutoModel source, ImagemProdutoDTO destination, string sourceMember, string destMember, ResolutionContext context)
    {
        return _uploadService.ObterUrlCompleta(source.NomeArquivo);
    }
}