namespace TemploFilhosDaLuzDevelopment.Core.Models
{
    public class Movimentacao
    {
        public int Id { get; set; }
        public DateTime Data { get; set; }
        public decimal Valor { get; set; }
        public string Observacao { get; set; }
        public StatusMovimentacao Status { get; set; }
        public Lazy<Classificacao> Classificacao { get; set; }

        private Movimentacao() { } // EF Constructor

        private Movimentacao(decimal valor, DateTime data, bool pendente, string observacao, string descricao)
        {
            Valor = valor;
            Data = data;
            Observacao = observacao;
            Status = pendente ? StatusMovimentacao.Pendente : StatusMovimentacao.Sucesso;

            Classificacao = new Lazy<Classificacao>(() =>
                new Classificacao
                {
                    Nome = descricao,
                    Tipo = valor < 0 ? TipoClassificacao.Despesa : TipoClassificacao.Receita
                }
            );
        }

        public static Movimentacao Criar(decimal valor, DateTime data, bool pendente, string observacao, string descricao)
        {
            return new Movimentacao(valor, data, pendente, observacao, descricao);
        }
    }
}