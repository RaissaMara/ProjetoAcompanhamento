using System.ComponentModel.DataAnnotations;

namespace ProjetoAcompanhamento.DTOs
{
    public class LivroDTO
    {
        [Required(ErrorMessage = "O título é obrigatorio")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "o titulo deve ter entre 3 e 100 caracteres")]
        public string Titulo { get; set; } = string.Empty;

        [Required]
        public string Autor { get; set; } = string.Empty;

        public int AnoPublicacao { get; set; }

        public int CategoriaId { get; set; }
    }
}
