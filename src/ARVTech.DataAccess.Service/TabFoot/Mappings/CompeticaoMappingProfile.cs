namespace ARVTech.DataAccess.Service.TabFoot.Mappings
{
    using System.Diagnostics.CodeAnalysis;
    using ARVTech.DataAccess.Contracts.TabFoot.Requests;
    using ARVTech.DataAccess.Contracts.TabFoot.Responses;
    using ARVTech.DataAccess.Domain.Entities.TabFoot;
    using AutoMapper;

    [ExcludeFromCodeCoverage]
    public class CompeticaoMappingProfile : Profile
    {
        public CompeticaoMappingProfile()
        {
            CreateMap<CompeticaoEntity, CompeticaoResponse>();

            CreateMap<CompeticaoRequest, CompeticaoEntity>().ForMember(
                dest => dest.Id,
                opt => opt.Ignore()).ForMember(
                    dest => dest.Descricao,
                    opt => opt.MapFrom(
                        src => src.Descricao.Trim())).ForMember(
                            dest => dest.DataHoraInclusao,
                            opt => opt.Ignore()).ForMember(
                                dest => dest.DataHoraUltimaAlteracao,
                                    opt => opt.Ignore());
        }
    }
}