namespace TemploFilhosDaLuzDevelopment.Application.DTO
{
    public class MovimentacaoRequestDTO
    {
        public decimal Valor { get; set; }
        public DateTime Data { get; set; }
        public bool Pendente { get; set; }
        public string Observacao { get; set; }
        public string Descricao { get; set; }
    }
}