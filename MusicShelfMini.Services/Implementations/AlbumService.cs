using Microsoft.EntityFrameworkCore;
using MusicShelfMini.Data;
using MusicShelfMini.Data.Entities;
using MusicShelfMini.Services.DTOs.Albums;
using MusicShelfMini.Services.Interfaces;

namespace MusicShelfMini.Services.Implementations;

public class AlbumService : IAlbumService
{
    private readonly MusicShelfDbContext _context;

    public AlbumService(MusicShelfDbContext context)
    {
        _context = context;
    }

    public async Task<List<AlbumListDto>> GetAllAsync()
    {
        return await _context.Albums
            .Select(a => new AlbumListDto
            {
                AlbumId = a.AlbumId,
                Title = a.Title,
                ArtistName = a.Artist.Name,
                GenreName = a.Genre.Name,
                Year = a.Year,
                TrackCount = a.TrackCount
            })
            .ToListAsync();
    }

    public async Task<int> CreateAsync(AlbumsCreateDto dto)
    {
        var album = new Album
        {
            Title = dto.Title.Trim(),
            ArtistId = dto.ArtistId,
            GenreId = dto.GenreId,
            Year = dto.Year,
            TrackCount = dto.TrackCount
        };

        _context.Albums.Add(album);
        await _context.SaveChangesAsync();

        return album.AlbumId;
    }

    public async Task<bool> ExistsAsync(string title, int artistId)
    {
        var normalized = title.Trim();

        return await _context.Albums
            .AnyAsync(a => a.Title == normalized && a.ArtistId == artistId);
    }

    public async Task<List<LookupDto>> GetArtistsAsync()
    {
        return await _context.Artists
            .OrderBy(a => a.Name)
            .Select(a => new LookupDto { Id = a.ArtistId, Name = a.Name })
            .ToListAsync();
    }

    public async Task<List<LookupDto>> GetGenresAsync()
    {
        return await _context.Genres
            .OrderBy(g => g.Name)
            .Select(g => new LookupDto { Id = g.GenreId, Name = g.Name })
            .ToListAsync();
    }
}