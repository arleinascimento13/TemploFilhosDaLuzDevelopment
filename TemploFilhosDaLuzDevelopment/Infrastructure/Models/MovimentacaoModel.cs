using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TemploFilhosDaLuzDevelopment.Infrastructure.Models
{
    [Table("Movimentacao")]
    public class MovimentacaoModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime Data { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Valor { get; set; }

        [Required]
        public StatusMovimentacaoModel Status { get; set; }

        [Required]
        [MaxLength(255)]
        public string Observacao { get; set; }

        [Required]
        public int ClassificacaoId { get; set; }

        public ClassificacaoModel Classificacao { get; set; }
    }
}
