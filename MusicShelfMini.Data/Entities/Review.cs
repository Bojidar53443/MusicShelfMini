using System.ComponentModel.DataAnnotations;

namespace MusicShelfMini.Data.Entities;

public class Review
{
    public int ReviewId { get; set; }

    public int AlbumId { get; set; }
    public Album Album { get; set; } = null!;

    [Required]
    [MaxLength(60)]
    public string AuthorName { get; set; } = string.Empty;
    public int Rating { get; set; }

    [MaxLength(500)]
    public string? Comment { get; set; }

    public DateTime CreatedOn { get; set; }
}