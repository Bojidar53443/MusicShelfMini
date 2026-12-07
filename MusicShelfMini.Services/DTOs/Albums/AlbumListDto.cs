namespace MusicShelfMini.Services.DTOs.Albums;

public class AlbumListDto
{
    public int AlbumId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ArtistName { get; set; } = string.Empty;
    public string GenreName { get; set; } = string.Empty;
    public int Year { get; set; }
    public int TrackCount { get; set; }
}