using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using ExoApi.Data;
using ExoApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace ExoApi.Services
{
    public class AuthService
    {
        private readonly ExoDb banco;
        private readonly IPasswordHasher<Usuario> hasher;
        private readonly SigningCredentials assinatura;

        public AuthService(ExoDb banco, IPasswordHasher<Usuario> hasher, SigningCredentials assinatura)
        {
            this.banco = banco;
            this.hasher = hasher;
            this.assinatura = assinatura;
        }

        public async Task<TokenResponse?> Autenticar(LoginInput dados, CancellationToken ct)
        {
            var email = dados.Email.Trim().ToLowerInvariant();
            var usuario = await banco.Usuarios.AsNoTracking().SingleOrDefaultAsync(u => u.Email == email, ct);
            if (usuario == null
                || hasher.VerifyHashedPassword(usuario, usuario.SenhaHash, dados.Senha) == PasswordVerificationResult.Failed)
                return null;

            var resposta = new TokenResponse();
            var agora = DateTime.UtcNow;
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
                new Claim("perfil", usuario.Perfil)
            };
            var token = new JwtSecurityToken("ExoApi", "ExoApi", claims, agora,
                agora.AddSeconds(resposta.ExpiresIn), assinatura);
            resposta.AccessToken = new JwtSecurityTokenHandler().WriteToken(token);
            return resposta;
        }
    }
}
