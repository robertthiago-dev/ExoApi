using System.ComponentModel.DataAnnotations;

namespace ExoApi.Models
{
    public class Projeto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = "";
        public string? Descricao { get; set; }
    }

    public class ProjetoInput
    {
        [Required, StringLength(150)]
        public string Nome { get; set; } = "";

        [StringLength(500)]
        public string? Descricao { get; set; }
    }

    public class LoginInput
    {
        [Required, EmailAddress, StringLength(255)]
        public string Email { get; set; } = "";

        [Required, StringLength(128)]
        public string Senha { get; set; } = "";
    }

    public class Usuario
    {
        public int Id { get; set; }
        public string Email { get; set; } = "";
        public string SenhaHash { get; set; } = "";
        public string Perfil { get; set; } = "";
    }

    public class TokenResponse
    {
        public string AccessToken { get; set; } = "";
        public string TokenType { get; set; } = "Bearer";
        public int ExpiresIn { get; set; } = 1800;
    }
}
