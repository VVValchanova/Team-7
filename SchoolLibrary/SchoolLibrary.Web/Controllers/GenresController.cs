using Microsoft.AspNetCore.Mvc;
using SchoolLibrary.Services;
using SchoolLibrary.Web.Models;

namespace SchoolLibrary.Web.Controllers;

public class GenresController(GenreService service) : AppController
{
    [HttpGet]
    public IActionResult Index()
    {
        return View(service.GetAll().Select(genre => new GenreListItem(genre.Id, genre.Name, genre.Books.Count)).ToList());
    }

    [HttpGet]
    public IActionResult Create() => View(new GenreFormModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(GenreFormModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = service.Create(model.Name);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            return View(model);
        }

        Notify(result);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var genre = service.GetById(id);
        return genre is null ? NotFound() : View(new GenreFormModel { Id = genre.Id, Name = genre.Name });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit([FromRoute] int id, GenreFormModel model)
    {
        model.Id = id;
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = service.Rename(id, model.Name);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            return View(model);
        }

        Notify(result);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete([FromRoute] int id)
    {
        Notify(service.Delete(id));
        return RedirectToAction(nameof(Index));
    }
}
