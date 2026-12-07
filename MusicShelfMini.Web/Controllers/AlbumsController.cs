using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MusicShelfMini.Services.DTOs.Albums;
using MusicShelfMini.Services.Interfaces;
using MusicShelfMini.Web.ViewModels.Albums;

namespace MusicShelfMini.Web.Controllers;

public class AlbumsController : Controller
{
    private readonly IAlbumService _albumService;
    private readonly IMapper _mapper;

    public AlbumsController(IAlbumService albumService, IMapper mapper)
    {
        _albumService = albumService;
        _mapper = mapper;
    }

    public async Task<IActionResult> Index()
    {
        var model = new AlbumsIndexViewModel
        {
            Albums = await _albumService.GetAllAsync()
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new AlbumsCreateViewModel
        {
            Year = DateTime.Now.Year,
            TrackCount = 1
        };

        await FillLookupsAsync(model);

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Create(AlbumsCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await FillLookupsAsync(model);
            return View(model);
        }

        if (await _albumService.ExistsAsync(model.Title, model.ArtistId))
        {
            ModelState.AddModelError(
                string.Empty,
                "Албум с това заглавие от този изпълнител вече съществува.");

            await FillLookupsAsync(model);
            return View(model);
        }

        var dto = _mapper.Map<AlbumsCreateDto>(model);
        await _albumService.CreateAsync(dto);

        return RedirectToAction(nameof(Index));
    }

    private async Task FillLookupsAsync(AlbumsCreateViewModel model)
    {
        var artists = await _albumService.GetArtistsAsync();
        var genres = await _albumService.GetGenresAsync();

        model.Artists = artists
            .Select(a => new SelectListItem(a.Name, a.Id.ToString()))
            .ToList();

        model.Genres = genres
            .Select(g => new SelectListItem(g.Name, g.Id.ToString()))
            .ToList();
    }
}