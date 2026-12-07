using System.ComponentModel.DataAnnotations;

namespace MusicShelfMini.Data.Entities;

public class Format
{
    public int FormatId { get; set; }

    [Required]
    [MaxLength(30)]
    public string Name { get; set; } = string.Empty;

    public ICollection<Album> Albums { get; set; } = new List<Album>();
}