using Microsoft.AspNetCore.Mvc;
using Ecommerce.Models;
using Ecommerce.Service;
using Ecommerce.DTOs.Requests;
using Microsoft.AspNetCore.Authorization;

namespace Ecommerce.Controllers {

        [ApiController]
        [Route("produtos")]
        public class ProdutosController : ControllerBase {


            private readonly ProdutoService _produtoService;


            public ProdutosController(ProdutoService produtoService) {

                _produtoService = produtoService;

            }


            
            [Authorize]
            [HttpGet]
            public IActionResult Listar() {
            // Esse método já reterna uma lista de repositories que estão com os dados
            var produtos = _produtoService.Listar();
            return Ok(produtos);

            }

            [HttpGet("{id}")]
            public IActionResult BuscarPorId(int id) {

                var produto = _produtoService.BuscarPorId(id);
                if (produto == null) {

                    return NotFound();
                }
                return Ok(produto);
            }

            [Authorize(Roles = "Admin")]
            [HttpPost]
                public IActionResult Criar(CriarProdutoDto dto) {

                var produtoCriado = _produtoService.Criar(dto);
             
                if (produtoCriado == null) {

                return BadRequest("Produto Inválido");

                }

                return CreatedAtAction(

                    nameof(BuscarPorId), new { id = produtoCriado.Id }, produtoCriado

                    );
                }


            [HttpPut("{id}")]
            public IActionResult Atualizar(int id, Produto produtoAtualizado) {


            var produto = _produtoService.Atualizar(id, produtoAtualizado);

                if (produto == null) {

                    return NotFound();
                }

                return Ok(produto);

            }

        [HttpDelete]
        [Authorize(Roles = "Admin")]
        public IActionResult Remover(int id) {


            var removido = _produtoService.Remover(id);

            if (!removido) {
                return NotFound();
            }

            return NoContent();

        }




        }
}
