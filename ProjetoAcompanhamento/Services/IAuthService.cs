using ProjetoAcompanhamento.DTOs;

namespace ProjetoAcompanhamento.Services
{
    public interface IAuthService
    {
        Task Registrar(LoginDTO loginDTO);
        Task<string> Login(LoginDTO loginDTO);

    }
}
