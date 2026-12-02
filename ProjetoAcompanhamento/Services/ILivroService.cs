using ProjetoAcompanhamento.DTOs;

namespace ProjetoAcompanhamento.Services
{
    public interface ILivroService
    {
        Task <IEnumerable<LivroDTO>> ListarTodos();
        Task Criar(LivroDTO livroDto);
    }
}
