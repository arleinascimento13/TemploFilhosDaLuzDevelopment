using AutoMapper;
using TemploFilhosDaLuzDevelopment.Application.DTO;
using TemploFilhosDaLuzDevelopment.Application.Interfaces;
using TemploFilhosDaLuzDevelopment.Core.Interfaces;
using TemploFilhosDaLuzDevelopment.Core.Models;
using TemploFilhosDaLuzDevelopment.Infrastructure.Interfaces;
using TemploFilhosDaLuzDevelopment.Infrastructure.Models;

namespace TemploFilhosDaLuzDevelopment.Application.UseCases
{
    public class RealizarMovimentacaoUseCase : IRealizarMovimentacaoUseCase
    {
        public readonly IMovimentacaoRepository _movimentacaoRepository;
        public readonly IMovimentacaoUseCase _movimentacaoUseCase;
        public readonly IMapper _mapper;

        public RealizarMovimentacaoUseCase(IMovimentacaoRepository movimentacaoRepository, IMovimentacaoUseCase movimentacaoUseCase, IMapper mapper)
        {
            _movimentacaoRepository = movimentacaoRepository;
            _movimentacaoUseCase = movimentacaoUseCase;
            _mapper = mapper;
        }

        public async Task<MovimentacaoResponseDTO> Executar(MovimentacaoRequestDTO movimentacaoRequestDTO)
        {
            var movimentacao = _movimentacaoUseCase.RealizarMovimentacao(
                movimentacaoRequestDTO.Valor,
                movimentacaoRequestDTO.Data,
                movimentacaoRequestDTO.Pendente,
                movimentacaoRequestDTO.Observacao,
                movimentacaoRequestDTO.Descricao);

            await _movimentacaoRepository.AddAsync(_mapper.Map<MovimentacaoModel>(movimentacao));

            var response = _mapper.Map<MovimentacaoResponseDTO>(movimentacao);

            return response; // async automaticamente converte para Task<MovimentacaoResponseDTO>
        }
    }
}
