using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TemploFilhosDaLuzDevelopment.Core.Models;

namespace TemploFilhosDaLuzDevelopment.Core.Interfaces
{
    public interface IMovimentacaoUseCase
    {
        //int contaId
        public Movimentacao RealizarMovimentacao(decimal valor, DateTime data, bool pendente, string observacao, string descricao);
    }
}
