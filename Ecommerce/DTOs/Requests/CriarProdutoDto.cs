using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace Ecommerce.DTOs.Requests {
    public class CriarProdutoDto {

        public string Nome { get; set; } = string.Empty;
        public double Preco { get; set; }
        public int QuantidadeEstoque { get; set; }
        public int CategoriaId { get; set; }



    }
}
