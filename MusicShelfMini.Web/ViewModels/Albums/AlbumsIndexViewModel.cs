using MusicShelfMini.Services.DTOs.Albums;

namespace MusicShelfMini.Web.ViewModels.Albums;

public class AlbumsIndexViewModel
{
    public List<AlbumListDto> Albums { get; set; } = new();
}