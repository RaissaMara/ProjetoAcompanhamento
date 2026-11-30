using System.ComponentModel.DataAnnotations;

namespace ProjetoAcompanhamento.DTOs
{
    public class LivroDTO
    {
        [Required(ErrorMessage = "O título é obrigatorio")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "o titulo deve ter entre 5 e 100 caracteres")]
        public string Titulo { get; set; } = string.Empty;
    }
}
