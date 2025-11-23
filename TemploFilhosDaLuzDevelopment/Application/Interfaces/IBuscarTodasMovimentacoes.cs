using TemploFilhosDaLuzDevelopment.Application.DTO;

namespace TemploFilhosDaLuzDevelopment.Application.Interfaces
{
    public interface IBuscarTodasMovimentacoes
    {
        Task<IEnumerable<MovimentacaoResponseDTO>> Executar();
    }
}
