using System.ComponentModel.DataAnnotations;

namespace MusicShelfMini.Data.Entities;

public class Country
{
    public int CountryId { get; set; }

    [Required]
    [MaxLength(80)]
    public string Name { get; set; } = string.Empty;

    public ICollection<Artist> Artists { get; set; } = new List<Artist>();
}