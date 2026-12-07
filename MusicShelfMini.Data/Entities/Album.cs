using System.ComponentModel.DataAnnotations;

namespace MusicShelfMini.Data.Entities;

public class Album
{
    public int AlbumId { get; set; }

    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    public int ArtistId { get; set; }
    public Artist Artist { get; set; } = null!;

    public int GenreId { get; set; }
    public Genre Genre { get; set; } = null!;

    public int? RecordLabelId { get; set; }
    public RecordLabel? RecordLabel { get; set; }

    public int? FormatId { get; set; }
    public Format? Format { get; set; }

    public int Year { get; set; }
    public int TrackCount { get; set; }

    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}