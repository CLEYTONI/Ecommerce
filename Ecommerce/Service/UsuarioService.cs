using Ecommerce.DTOs.Requests;
using Ecommerce.DTOs.Responses;
using Ecommerce.Models;
using Ecommerce.Repositories;
using Microsoft.AspNetCore.Identity;


namespace Ecommerce.Service {
    public class UsuarioService {

        private readonly UsuarioRepository _usuarioRepository;
        private readonly PasswordHasher<Usuario> _passwordHasher;
        private readonly JwtService _jwtService;

        public UsuarioService(UsuarioRepository usuarioRepository, JwtService jwtService) {

            _usuarioRepository = usuarioRepository;
            _passwordHasher = new PasswordHasher<Usuario>();
            _jwtService = jwtService;

        }


        public Usuario? Criar(CriarUsuarioDto dto) {


            var usuarioExistente = _usuarioRepository.BuscarPorEmail(dto.Email);

            if (usuarioExistente != null) {
                return null;
            }

            var usuario = new Usuario {

                Nome = dto.Nome,
                Email = dto.Email,
                Perfil = "Cliente"
            };

            usuario.Senha = _passwordHasher.HashPassword(usuario, dto.Senha);


            return _usuarioRepository.Criar(usuario);

        }


        public LoginResponseDto? Login(LoginDto dto) {

            var usuario = _usuarioRepository.BuscarPorEmail(dto.Email);

            if (usuario == null) {
                return null;
            }


            // Retorno possiveis: Success, Failed, SuccessRehashNeeded
            // o retorno necessario é o PasswordVerificationResult.Success
            var resultado = _passwordHasher.VerifyHashedPassword(
                
                usuario,
                usuario.Senha,
                dto.Senha

                );

            if (resultado != PasswordVerificationResult.Success) {
                    return null;
                }

            // O UsuarioService não sabe gerar um JWT
            var token = _jwtService.GerarToken(usuario);

            return new LoginResponseDto { Token = token };
        }



    }
}
