using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ExoApi.Models;
using ExoApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExoApi.Controllers
{
    [ApiController]
    [Route("api/projetos")]
    [ProducesResponseType(typeof(ProblemDetails), 500)]
    public class ProjetosController : ControllerBase
    {
        private readonly ProjetoService servico;

        public ProjetosController(ProjetoService servico) => this.servico = servico;

        [HttpGet]
        [ProducesResponseType(typeof(List<Projeto>), 200)]
        public async Task<ActionResult<List<Projeto>>> Listar(CancellationToken ct) =>
            Ok(await servico.Listar(ct));

        [HttpGet("{id:int}", Name = nameof(ConsultarProjeto))]
        [ProducesResponseType(typeof(Projeto), 200)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<ActionResult<Projeto>> ConsultarProjeto(int id, CancellationToken ct)
        {
            var projeto = await servico.Consultar(id, ct);
            if (projeto == null)
                return ProjetoNaoEncontrado();

            return Ok(projeto);
        }

        [Authorize]
        [HttpPost]
        [ProducesResponseType(typeof(Projeto), 201)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(401)]
        public async Task<ActionResult<Projeto>> Criar(ProjetoInput dados, CancellationToken ct)
        {
            var projeto = await servico.Criar(dados, ct);
            return CreatedAtRoute(nameof(ConsultarProjeto), new { id = projeto.Id }, projeto);
        }

        [Authorize]
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ProblemDetails), 409)]
        [ProducesResponseType(204)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> Atualizar(int id, ProjetoInput dados, CancellationToken ct)
        {
            if (!await servico.Atualizar(id, dados, ct))
                return ProjetoNaoEncontrado();

            return NoContent();
        }

        [Authorize(Roles = "Administrador")]
        [HttpDelete("{id:int}")]
        [ProducesResponseType(typeof(ProblemDetails), 409)]
        [ProducesResponseType(204)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> Excluir(int id, CancellationToken ct)
        {
            if (!await servico.Excluir(id, ct))
                return ProjetoNaoEncontrado();

            return NoContent();
        }

        private ObjectResult ProjetoNaoEncontrado() =>
            Problem(statusCode: 404, title: "Projeto não encontrado.");
    }
}
