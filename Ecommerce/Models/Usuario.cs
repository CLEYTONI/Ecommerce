namespace Ecommerce.Models {
    public class Usuario {


        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        // Aqui vem o hash da Senha
        public string Senha { get; set; } = string.Empty;
        public string Perfil { get; set; } = "Cliente";
    }
}
