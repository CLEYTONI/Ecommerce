using Ecommerce.Data;
using Ecommerce.Models;
namespace Ecommerce.Repositories {
    public class UsuarioRepository {

        private readonly AppDbContext _context;


        public UsuarioRepository(AppDbContext usuario) {
            _context = usuario;
        }



        public Usuario Criar(Usuario usuario) {

            _context.Usuarios.Add(usuario);
            _context.SaveChanges();
            return usuario;

        }


        public Usuario? BuscarPorEmail(string email) {
            
            return _context.Usuarios.FirstOrDefault(u => u.Email == email);


        }

    }
}
