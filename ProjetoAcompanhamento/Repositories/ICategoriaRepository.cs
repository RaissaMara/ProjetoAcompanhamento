using ProjetoAcompanhamento.Models;

namespace ProjetoAcompanhamento.Repositories
{
    public interface ICategoriaRepository
    {
        Task<IEnumerable<Categoria>> ListarTodos();
        Task Adicionar(Categoria categoria);

    }
}
