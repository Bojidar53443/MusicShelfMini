namespace MusicShelfMini.Services.DTOs.Albums;

public class AlbumsCreateDto
{
    public string Title { get; set; } = string.Empty;
    public int ArtistId { get; set; }
    public int GenreId { get; set; }
    public int Year { get; set; }
    public int TrackCount { get; set; }
}