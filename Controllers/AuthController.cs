using System.Threading;
using System.Threading.Tasks;
using ExoApi.Models;
using ExoApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExoApi.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService servico;

        public AuthController(AuthService servico) => this.servico = servico;

        [HttpPost("login")]
        [ProducesResponseType(typeof(TokenResponse), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(ProblemDetails), 401)]
        [ProducesResponseType(typeof(ProblemDetails), 500)]
        public async Task<ActionResult<TokenResponse>> Login(LoginInput dados, CancellationToken ct)
        {
            var token = await servico.Autenticar(dados, ct);
            if (token == null)
                return Problem(statusCode: 401, title: "Credenciais inválidas.");

            return Ok(token);
        }
    }
}
