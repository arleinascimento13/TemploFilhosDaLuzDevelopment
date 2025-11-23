using TemploFilhosDaLuzDevelopment.Core.Models;

namespace TemploFilhosDaLuzDevelopment.Application.DTO
{
    public class MovimentacaoResponseDTO
    {
        public int Id { get; set; }
        public DateTime Data { get; set; }
        public decimal Valor { get; set; }
        public StatusMovimentacao StatusMovimentacao { get; set; }
        public TipoClassificacao TipoClassificacao { get; set; }
    }
}