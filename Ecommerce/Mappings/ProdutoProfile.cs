using AutoMapper;
using Ecommerce.DTOs.Requests;
using Ecommerce.DTOs.Responses;
using Ecommerce.Models;



namespace Ecommerce.Mappings {
    // Profile é classe basica do Automapper assim como DbContext, ControllerBase etc..
    public class ProdutoProfile : Profile {

        public ProdutoProfile() {

            // Aprenda a converter um CriarProdutoDto em um Produto
            CreateMap<CriarProdutoDto, Produto>();

            // Aprenda a converter um Produto em um ProdutoResponseDto
            CreateMap<Produto, ProdutoResponseDto>()
                .ForMember( //Para esta propriedade específica, deixe que eu explique como fazer.
                    dest => dest.Categoria,
                    opt => opt.MapFrom(src => src.Categoria.Nome)

                );
        }


    }
}
