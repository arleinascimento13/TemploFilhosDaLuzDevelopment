using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TemploFilhosDaLuzDevelopment.Core.Interfaces;
using TemploFilhosDaLuzDevelopment.Core.Models;

namespace TemploFilhosDaLuzDevelopment.Core.UseCases
{
    public class MovimentacaoUseCase : IMovimentacaoUseCase
    {
        public Movimentacao RealizarMovimentacao(decimal valor, DateTime data, bool pendente, string observacao, string descricao)
        {
            return Movimentacao.Criar(valor, data, pendente, observacao, descricao);
        }
    }
}
