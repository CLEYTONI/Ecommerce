using Ecommerce.DTOs.Requests;
using Ecommerce.Service;
using Microsoft.AspNetCore.Mvc;
using Ecommerce.DTOs.Responses;
using Microsoft.AspNetCore.Authorization;

namespace Ecommerce.Controllers {


    [ApiController]
    [Route("auth")]
    public class AuthController : ControllerBase {


        private readonly UsuarioService _usuarioService;

        public AuthController(UsuarioService usuarioService) {

            _usuarioService = usuarioService;


        }

        [AllowAnonymous]
        [HttpPost("register")]
        public IActionResult? Register(CriarUsuarioDto dto) {

            var usuario = _usuarioService.Criar(dto);

            if (usuario == null) {

                return BadRequest("E-mail já cadastrado");

            }

            return Created("", usuario);
        }


        [HttpPost("login")]
        public IActionResult? Login(LoginDto dto) {

            var resposta = _usuarioService.Login(dto);

            if (resposta == null) {
                return Unauthorized("E-mail ou senha inválidos");
            }

            return Ok(resposta);

        }


    }

}
