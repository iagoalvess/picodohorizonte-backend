using AutoMapper;
using PicoDoHorizonte.Api.DTOs.Categorias;
using PicoDoHorizonte.Api.DTOs.Dashboard;
using PicoDoHorizonte.Api.DTOs.Produto;
using PicoDoHorizonte.Business.Categoria.Models;
using PicoDoHorizonte.Business.Produto.Models;
using PicoDoHorizonte.Business.Produto.Models.Dashboard;

namespace PicoDoHorizonte.Api.Configuration;

/// <summary>
/// Perfil de mapeamento do AutoMapper para configurar a conversão entre Entidades e ViewModels.
/// </summary>
public class AutomapperConfig : Profile
{
    /// <summary>
    /// Construtor onde são definidos os mapeamentos.
    /// </summary>
    public AutomapperConfig()
    {
        CreateMap<CategoriaModel, CategoriaDTO>().ReverseMap();

        CreateMap<ImagemProdutoModel, ImagemProdutoDTO>()
            .ForMember(dest => dest.NomeArquivo, opt => opt.MapFrom<ImagemUrlResolver, string>(src => src.NomeArquivo));

        CreateMap<ProdutoDTO, ProdutoModel>();

        CreateMap<ProdutoModel, ProdutoDTO>()
            .ForMember(dest => dest.NomeCategoria, opt => opt.MapFrom(src => src.Categoria.Nome))
            .ForMember(dest => dest.Imagens, opt => opt.MapFrom(src => src.Imagens));

        CreateMap<ProdutoAdicionarDTO, ProdutoModel>()
            .ForMember(dest => dest.Imagens, opt => opt.Ignore());

        CreateMap<ProdutoAtualizarDTO, ProdutoModel>()
            .ForMember(dest => dest.Imagens, opt => opt.Ignore());

        CreateMap<MetricaModel, MetricaDTO>();
        CreateMap<MetricaTemporalModel, MetricaTemporalDTO>();
    }
}