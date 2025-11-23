using AutoMapper;
using TemploFilhosDaLuzDevelopment.Application.DTO;
using TemploFilhosDaLuzDevelopment.Core.Models;
using TemploFilhosDaLuzDevelopment.Infrastructure.Models;

namespace TemploFilhosDaLuzDevelopment.Application.Profiles
{
    public class MovimentacaoProfile : Profile
    {
        public MovimentacaoProfile()
        {
            // MovimentacaoRequestDTO → Movimentacao
            CreateMap<MovimentacaoRequestDTO, Movimentacao>()
                .ForMember(dest => dest.Valor, opt => opt.MapFrom(src => src.Valor))
                .ForMember(dest => dest.Data, opt => opt.MapFrom(src => src.Data))
                .ForMember(dest => dest.Observacao, opt => opt.MapFrom(src => src.Observacao))

                // Status = pendente ? Pendente : Sucesso
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Pendente))

                // Classificação Lazy carregada com base na descrição e valor
                .ForMember(dest => dest.Classificacao, opt => opt.MapFrom(src =>
                    new Lazy<Classificacao>(() => new Classificacao
                    {
                        Nome = src.Descricao,
                        Tipo = src.Valor < 0
                            ? TipoClassificacao.Despesa
                            : TipoClassificacao.Receita
                    })
                ))

                // Ignorar o Id, já que é gerado pelo banco
                .ForMember(dest => dest.Id, opt => opt.Ignore());



            // Movimentacao → MovimentacaoResponseDTO
            CreateMap<Movimentacao, MovimentacaoResponseDTO>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Data, opt => opt.MapFrom(src => src.Data))
                .ForMember(dest => dest.Valor, opt => opt.MapFrom(src => src.Valor))
                .ForMember(dest => dest.StatusMovimentacao, opt => opt.MapFrom(src => src.Status))

                // Lazy<Classificacao> → TipoClassificacao
                .ForMember(dest => dest.TipoClassificacao,
                    opt => opt.MapFrom(src =>
                        src.Classificacao != null && src.Classificacao.IsValueCreated
                            ? src.Classificacao.Value.Tipo
                            : (src.Valor < 0 ? TipoClassificacao.Despesa : TipoClassificacao.Receita)
                    )
                );
            // ENUM: TipoClassificacaoModel <-> TipoClassificacao
            CreateMap<TipoClassificacaoModel, TipoClassificacao>().ReverseMap();


            // CLASSIFICACAO
            CreateMap<ClassificacaoModel, Classificacao>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Nome, opt => opt.MapFrom(src => src.Nome))
                .ForMember(dest => dest.Tipo, opt => opt.MapFrom(src => src.Tipo));

            CreateMap<Classificacao, ClassificacaoModel>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Nome, opt => opt.MapFrom(src => src.Nome))
                .ForMember(dest => dest.Tipo, opt => opt.MapFrom(src => src.Tipo));


            // MOVIMENTAÇÃO → CORE
            CreateMap<MovimentacaoModel, Movimentacao>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Data, opt => opt.MapFrom(src => src.Data))
                .ForMember(dest => dest.Valor, opt => opt.MapFrom(src => src.Valor))
                .ForMember(dest => dest.Observacao, opt => opt.MapFrom(src => src.Observacao))

                .ForMember(dest => (StatusMovimentacao)dest.Status, opt => opt.MapFrom(src => (StatusMovimentacao)src.Status))

                // Lazy<Classificacao>
                .ForMember(dest => dest.Classificacao, opt => opt.MapFrom(src =>
                    new Lazy<Classificacao>(() => new Classificacao
                    {
                        Id = src.Classificacao.Id,
                        Nome = src.Classificacao.Nome,
                        Tipo = (TipoClassificacao)src.Classificacao.Tipo
                    })
                ));


            // MOVIMENTAÇÃO → INFRASTRUCTURE
            CreateMap<Movimentacao, MovimentacaoModel>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Data, opt => opt.MapFrom(src => src.Data))
                .ForMember(dest => dest.Valor, opt => opt.MapFrom(src => src.Valor))
                .ForMember(dest => dest.Observacao, opt => opt.MapFrom(src => src.Observacao))
                .ForMember(dest => dest.ClassificacaoId, opt => opt.MapFrom(src =>
                    src.Classificacao.IsValueCreated ? src.Classificacao.Value.Id : 0))
                .ForMember(dest => dest.Classificacao, opt => opt.Ignore()); // EF carrega via Include
        }
    }
}