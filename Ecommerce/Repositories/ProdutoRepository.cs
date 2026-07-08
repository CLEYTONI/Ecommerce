using Ecommerce.Data;
using Ecommerce.Models; // Quem passa a usufruir de Models agora é repositori
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Repositories {
    public class ProdutoRepository {

        // Aqui separamos nas poasta repositories e colocamos as informações sobre o produto e suas ações
        // Criamos a Lista chamada Produtos
        private readonly AppDbContext _context;


        public ProdutoRepository(AppDbContext context) {

            _context = context;

        }

        // Criamos o método Listar que retorna todos os produtos atuais
        public List<Produto> Listar() {

            return _context.Produtos.Include(p => p.Categoria).ToList();

        }

        public Produto BuscarPorId(int id) {

            // O EF sabe da existencia de uma tabela, quando damos esse comando ele entende que estamos pedindo um produto
            // registrado na nossa tabela produto, cujo o ID corresponde ao solicitado.
            // FirstOrDefault me traga o primeiro produto a qual atenda essa condição
            return _context.Produtos
                .Include(p => p.Categoria)
                .FirstOrDefault(p => p.Id == id);

        }

        // E o método criar que adiciona um novo produto a lista
        public Produto Criar(Produto produto) {

            _context.Produtos.Add(produto);
            _context.SaveChanges();

            return produto;
        }


        // Atualização de produto
        public Produto? Atualizar(int id, Produto produtoAtualizado) {

            var produto = BuscarPorId(id);

            if (produto == null) {
                return null;
            }

            produto.Nome = produtoAtualizado.Nome;
            produto.Preco = produtoAtualizado.Preco;
            produto.QuantidadeEstoque = produtoAtualizado.QuantidadeEstoque;

            _context.SaveChanges();

            return produto;
        }

        public bool Remover(int id) {

            var produto = BuscarPorId(id);

            if (produto == null) {
                return false;
            }

            _context.Produtos.Remove(produto);
            _context.SaveChanges();

            return true;
        }


    }
}