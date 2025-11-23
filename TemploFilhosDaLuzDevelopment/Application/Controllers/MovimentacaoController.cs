using Microsoft.AspNetCore.Mvc;
using TemploFilhosDaLuzDevelopment.Application.DTO;
using TemploFilhosDaLuzDevelopment.Application.Interfaces;
using TemploFilhosDaLuzDevelopment.Application.UseCases;
using TemploFilhosDaLuzDevelopment.Infrastructure.Interfaces;

namespace TemploFilhosDaLuzDevelopment.Application.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MovimentacaoController : ControllerBase
    {
        private readonly IRealizarMovimentacaoUseCase _realizarMovimentacaoUseCase;
        private readonly IBuscarTodasMovimentacoes _buscarTodasMovimentacoes;

        public MovimentacaoController(
            IRealizarMovimentacaoUseCase realizarMovimentacaoUseCase,
            IBuscarTodasMovimentacoes buscarTodasMovimentacoes)
        {
            _realizarMovimentacaoUseCase = realizarMovimentacaoUseCase;
            _buscarTodasMovimentacoes = buscarTodasMovimentacoes;
        }

        [HttpPost]
        public async Task<IActionResult> Criar([FromBody] MovimentacaoRequestDTO dto)
        {
            var result = await _realizarMovimentacaoUseCase.Executar(dto);
            return Ok(result);
        }
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var itens = await _buscarTodasMovimentacoes.Executar();
            return Ok(itens);
        }
    }
}
