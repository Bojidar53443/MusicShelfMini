using System.ComponentModel.DataAnnotations;

namespace MusicShelfMini.Data.Entities;

public class Artist
{
    public int ArtistId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public int CountryId { get; set; }
    public Country Country { get; set; } = null!;

    public ICollection<Album> Albums { get; set; } = new List<Album>();
}