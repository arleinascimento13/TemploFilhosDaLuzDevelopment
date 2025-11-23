using AutoMapper;
using System.Collections.Generic;
using TemploFilhosDaLuzDevelopment.Application.DTO;
using TemploFilhosDaLuzDevelopment.Application.Interfaces;
using TemploFilhosDaLuzDevelopment.Core.Interfaces;
using TemploFilhosDaLuzDevelopment.Core.Models;
using TemploFilhosDaLuzDevelopment.Infrastructure.Interfaces;

namespace TemploFilhosDaLuzDevelopment.Application.UseCases
{
    public class BuscarTodasMovimentacoes : IBuscarTodasMovimentacoes
    {
        public readonly IMovimentacaoRepository _movimentacaoRepository;
        public readonly IMapper _mapper;

        public BuscarTodasMovimentacoes(IMovimentacaoRepository movimentacaoRepository, IMapper mapper)
        {
            _movimentacaoRepository = movimentacaoRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<MovimentacaoResponseDTO>> Executar()
        {
            var movimentacoes = await _movimentacaoRepository.GetAllAsync();

            var movimentacoesDTO = _mapper.Map<IEnumerable<MovimentacaoResponseDTO>>(
                _mapper.Map<IEnumerable<Movimentacao>>(movimentacoes)
                );
            return movimentacoesDTO;
        }
    }
}
