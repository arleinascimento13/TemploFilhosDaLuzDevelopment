using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TemploFilhosDaLuzDevelopment.Infrastructure.Models
{
    [Table("Classificacao")]
    public class ClassificacaoModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nome { get; set; }

        [Required]
        public TipoClassificacaoModel Tipo { get; set; }
    }
}
