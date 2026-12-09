using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ExoApi.Data;
using ExoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ExoApi.Services
{
    public class ProjetoService
    {
        private readonly ExoDb banco;

        public ProjetoService(ExoDb banco) => this.banco = banco;

        public Task<List<Projeto>> Listar(CancellationToken ct) =>
            banco.Projetos.AsNoTracking().OrderBy(p => p.Id).ToListAsync(ct);

        public Task<Projeto?> Consultar(int id, CancellationToken ct) =>
            banco.Projetos.AsNoTracking().SingleOrDefaultAsync(p => p.Id == id, ct);

        public async Task<Projeto> Criar(ProjetoInput dados, CancellationToken ct)
        {
            var projeto = new Projeto { Nome = dados.Nome.Trim(), Descricao = dados.Descricao };
            banco.Projetos.Add(projeto);
            await banco.SaveChangesAsync(ct);
            return projeto;
        }

        public async Task<bool> Atualizar(int id, ProjetoInput dados, CancellationToken ct)
        {
            var projeto = await banco.Projetos.SingleOrDefaultAsync(p => p.Id == id, ct);
            if (projeto == null)
                return false;

            projeto.Nome = dados.Nome.Trim();
            projeto.Descricao = dados.Descricao;
            await banco.SaveChangesAsync(ct);
            return true;
        }

        public async Task<bool> Excluir(int id, CancellationToken ct)
        {
            var projeto = await banco.Projetos.SingleOrDefaultAsync(p => p.Id == id, ct);
            if (projeto == null)
                return false;

            banco.Projetos.Remove(projeto);
            await banco.SaveChangesAsync(ct);
            return true;
        }
    }
}
