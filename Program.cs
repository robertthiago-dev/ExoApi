using System;
using System.Threading.Tasks;
using ExoApi.Data;
using ExoApi.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace ExoApi
{
    public static class Program
    {
        public static async Task Main(string[] args)
        {
            var criarUsuario = args.Length == 3 && args[0] == "criar-usuario";
            using var host = Host.CreateDefaultBuilder(criarUsuario ? Array.Empty<string>() : args)
                .ConfigureWebHostDefaults(web => web.UseStartup<Startup>())
                .Build();

            if (!criarUsuario)
            {
                await host.RunAsync();
                return;
            }

            var email = args[1].Trim().ToLowerInvariant();
            var perfil = args[2];
            var dados = new LoginInput { Email = email, Senha = Environment.GetEnvironmentVariable("EXOAPI_NOVA_SENHA") ?? "" };
            if (!System.ComponentModel.DataAnnotations.Validator.TryValidateObject(dados,
                new System.ComponentModel.DataAnnotations.ValidationContext(dados), null, true)
                || dados.Senha.Length < 12 || (perfil != "Usuario" && perfil != "Administrador"))
            {
                Console.Error.WriteLine("Informe um e-mail válido, o perfil Usuario ou Administrador e uma senha de 12 a 128 caracteres em EXOAPI_NOVA_SENHA.");
                Environment.ExitCode = 1;
                return;
            }

            using var scope = host.Services.CreateScope();
            var banco = scope.ServiceProvider.GetRequiredService<ExoDb>();
            if (await banco.Usuarios.AnyAsync(u => u.Email == email))
            {
                Console.Error.WriteLine("Já existe uma conta com esse e-mail.");
                Environment.ExitCode = 1;
                return;
            }

            var usuario = new Usuario { Email = email, Perfil = perfil };
            usuario.SenhaHash = scope.ServiceProvider.GetRequiredService<IPasswordHasher<Usuario>>()
                .HashPassword(usuario, dados.Senha);
            banco.Usuarios.Add(usuario);
            await banco.SaveChangesAsync();
            Console.WriteLine("Usuário criado.");
        }
    }
}
