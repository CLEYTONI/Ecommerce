using Ecommerce.DTOs.Requests;
using Ecommerce.DTOs.Responses;
using Ecommerce.Models;
using Ecommerce.Repositories;
using AutoMapper;

namespace Ecommerce.Service {
    public class ProdutoService {


        private readonly ProdutoRepository _produtoRepository;
        private readonly IMapper _mapper;

        public ProdutoService(ProdutoRepository produtoRepository, IMapper mapper) {

            _produtoRepository = produtoRepository;
            _mapper = mapper;

        }

        public List<ProdutoResponseDto> Listar() {

            var produtos = _produtoRepository.Listar();


            return _mapper.Map<List<ProdutoResponseDto>>(produtos);

            //produtos.Select(p => new ProdutoResponseDto {
            //    Id = p.Id,
            //    Nome = p.Nome,
            //    Preco = p.Preco,
            //    QuantidadeEstoque = p.QuantidadeEstoque,
            //    Categoria = p.Categoria?.Nome ?? "" 
            //}).ToList();

        }

        public Produto? BuscarPorId(int id) {

            return _produtoRepository.BuscarPorId(id);
        }

        public Produto? Criar(CriarProdutoDto dto) {

            var produto = _mapper.Map<Produto>(dto);

            //var produto = new Produto {

            //    Nome = dto.Nome,
            //    Preco = dto.Preco,
            //    QuantidadeEstoque = dto.QuantidadeEstoque,
            //    CategoriaId = dto.CategoriaId,
            //};

            if (string.IsNullOrWhiteSpace(produto.Nome)) { 
                return null;
           
            }

            if (produto.QuantidadeEstoque < 0) {
                return null;
            }

            return _produtoRepository.Criar(produto);

        }

        public Produto? Atualizar(int id, Produto produtoAtualizado) {


            if (string.IsNullOrWhiteSpace(produtoAtualizado.Nome)) {
                return null;
            }

            if (produtoAtualizado.Preco < 0) {
                return null;

            }

            if (produtoAtualizado.QuantidadeEstoque < 0) {

                return null;

            }

            return _produtoRepository.Atualizar(id, produtoAtualizado);
        }

        public bool Remover(int id) {
            return _produtoRepository.Remover(id);
        }



    }
}
