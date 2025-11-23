using TemploFilhosDaLuzDevelopment.Application.DTO;

namespace TemploFilhosDaLuzDevelopment.Application.Interfaces
{
    public interface IRealizarMovimentacaoUseCase
    {
        public Task<MovimentacaoResponseDTO> Executar(MovimentacaoRequestDTO movimentacaoRequestDTO);
    }
}
