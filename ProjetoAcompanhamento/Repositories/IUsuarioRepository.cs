using ProjetoAcompanhamento.Models;

namespace ProjetoAcompanhamento.Repositories
{
    public interface IUsuarioRepository
    {
        Task<Usuario?> BuscarPorNome(String nomeUsuario);
        Task Adicionar(Usuario usuario);

    }
}
