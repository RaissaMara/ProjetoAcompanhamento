using ProjetoAcompanhamento.DTOs;
using ProjetoAcompanhamento.Models;

namespace ProjetoAcompanhamento.Services
{
    public interface ILivroService
    {
        Task <IEnumerable<Livro>> ListarTodos();
        Task Criar(LivroDTO livroDto);
    }
}
