using AutoMapper;
using MusicShelfMini.Services.DTOs.Albums;
using MusicShelfMini.Web.ViewModels.Albums;

namespace MusicShelfMini.Web.Mappings;

public class AlbumProfile : Profile
{
    public AlbumProfile()
    {

        CreateMap<AlbumsCreateViewModel, AlbumsCreateDto>()
            .ReverseMap();
    }
}