using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjetoAcompanhamento.DTOs;
using ProjetoAcompanhamento.Services;

namespace ProjetoAcompanhamento.Controllers
{
    [Route("api/[controller]")] // api/livros
    [ApiController]
    public class LivrosController : ControllerBase
    {
        //Variavel para acessar ao banco de dados
        private readonly ILivroService _service;

        //Construtor para injetar a dependencia do repositorio
        public LivrosController(ILivroService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _service.ListarTodos());

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Post(LivroDTO livroDto)
            {
              try
              {
                await _service.Criar(livroDto);
                return Ok("Livro cadastrado com sucesso");
    }
              catch (Exception ex)
              {
                return BadRequest(ex.Message); //Erro 400
}
              }

        [HttpGet("Saudacao")]

        public IActionResult GetSaudacao() 
        {
            return Ok("Boas vindas ao sistema");
        }

        [HttpGet("falsos")]
        public IActionResult GetLivros() 
        {
            var LivrosFalsos = new List<string> 
            {
              "O Senhor dos Aneis",
              "Varity",
              "Memorias de subsolo",
              "O manisfesto comunista"
            };

            return Ok(LivrosFalsos);
        }


    }
}
