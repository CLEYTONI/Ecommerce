namespace Ecommerce.DTOs.Responses {
    public class ProdutoResponseDto {


        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public double Preco { get; set; }
        public int QuantidadeEstoque { get; set; }
        public string Categoria { get; set; } = string.Empty;
    }
}
