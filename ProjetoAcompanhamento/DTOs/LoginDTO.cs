using System.ComponentModel.DataAnnotations;

namespace ProjetoAcompanhamento.DTOs
{
    public class LoginDTO
    {
        [Required]
        public string NomeUsuario { get; set; } = string.Empty;

        [Required]
        public string Senha { get; set; } = string.Empty;
    }
}
