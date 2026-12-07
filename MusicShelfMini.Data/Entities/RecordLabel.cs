using System.ComponentModel.DataAnnotations;

namespace MusicShelfMini.Data.Entities;

public class RecordLabel
{
    public int RecordLabelId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public ICollection<Album> Albums { get; set; } = new List<Album>();
}