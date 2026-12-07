using System.ComponentModel.DataAnnotations;

namespace MusicShelfMini.Data.Entities;

public class Genre
{
    public int GenreId { get; set; }

    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    public ICollection<Album> Albums { get; set; } = new List<Album>();
}