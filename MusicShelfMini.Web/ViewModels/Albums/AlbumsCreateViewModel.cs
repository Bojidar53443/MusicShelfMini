using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using MusicShelfMini.Web.Validation;

namespace MusicShelfMini.Web.ViewModels.Albums;

public class AlbumsCreateViewModel
{
    [Required(ErrorMessage = "Заглавието е задължително.")]
    [StringLength(150, ErrorMessage = "Заглавието може да е най-много {1} символа.")]
    [Display(Name = "Заглавие")]
    public string Title { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Изберете изпълнител.")]
    [Display(Name = "Изпълнител")]
    public int ArtistId { get; set; }


    [Range(1, int.MaxValue, ErrorMessage = "Изберете жанр.")]
    [Display(Name = "Жанр")]
    public int GenreId { get; set; }

    [ReleaseYear(1900)]
    [Display(Name = "Година")]
    public int Year { get; set; }

    [Range(1, 200, ErrorMessage = "Броят песни трябва да е между {1} и {2}.")]
    [Display(Name = "Брой песни")]
    public int TrackCount { get; set; }

    public List<SelectListItem> Artists { get; set; } = new();
    public List<SelectListItem> Genres { get; set; } = new();
}