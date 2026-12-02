using ProjetoAcompanhamento.DTOs;
using ProjetoAcompanhamento.Models;
using ProjetoAcompanhamento.Repositories;

namespace ProjetoAcompanhamento.Services
{
    public class LivroService : ILivroService
    {
        private readonly ILivroRepository _repository;
        public LivroService(ILivroRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<LivroDTO>> ListarTodos()
        {
            var livros = await _repository.ListarTodos();

            return livros.Select(livro => new LivroDTO
            {
                Titulo = livro.Titulo,
                Autor = livro.Autor,
                AnoPublicacao = livro.AnoPublicacao,
                CategoriaId = livro.CategoriaId
            });
        }

        public async Task Criar(LivroDTO livroDto)
        {
            if (livroDto.AnoPublicacao > DateTime.Now.Year)
            {
                throw new Exception("Não é possivel cadastrar livros do futuro");
            }

            var livro = new Livro
            {
                Titulo = livroDto.Titulo,
                Autor = livroDto.Autor,
                AnoPublicacao = livroDto.AnoPublicacao,
                CategoriaId = livroDto.CategoriaId
            };

            await _repository.Adicionar(livro);
        }
    }
}
