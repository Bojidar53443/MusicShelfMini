using MusicShelfMini.Services.DTOs.Albums;

namespace MusicShelfMini.Services.Interfaces;

public interface IAlbumService
{
    Task<List<AlbumListDto>> GetAllAsync();
    Task<int> CreateAsync(AlbumsCreateDto dto);
    Task<bool> ExistsAsync(string title, int artistId);
    Task<List<LookupDto>> GetArtistsAsync();
    Task<List<LookupDto>> GetGenresAsync();
}