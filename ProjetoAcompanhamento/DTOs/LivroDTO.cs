using System.ComponentModel.DataAnnotations;

namespace ProjetoAcompanhamento.DTOs
{
    public class LivroDTO
    {
        [Required(ErrorMessage = "O título é obrigatorio")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "o titulo deve ter entre 3 e 100 caracteres")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "O nome do autor é obrigatório")]
        public string Autor { get; set; } = string.Empty;

        [Range(1500, 2026, ErrorMessage = "O ano de publicação é inválido")]
        public int AnoPublicacao { get; set; }

        [Required(ErrorMessage = "Informe a categoria desse livro")]
        public int CategoriaId { get; set; }
    }
}
