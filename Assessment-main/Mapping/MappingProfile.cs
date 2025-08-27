using AutoMapper;
using WatchListApp.DTOs;
using WatchListApp.Models;

namespace WatchListApp.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<WatchListItem, WatchListItemDTO>()
                .ForMember(dest => dest.ShowDetail, opt => opt.MapFrom(src => src.ShowDetail))
                .ForMember(dest => dest.IsCompleted, opt => opt.MapFrom(src =>
                    src.MediaType == "Show"
                        ? src.ShowDetail != null && src.ShowDetail.CompletedEpisodes >= src.ShowDetail.TotalEpisodes
                        : src.Status == "Completed"));

            CreateMap<ShowDetail, ShowDetailDTO>();
            CreateMap<CreateWatchListItemDTO, WatchListItem>();
            CreateMap<ShowDetailDTO, ShowDetail>();
        }
    }
}
