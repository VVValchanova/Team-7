using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SchoolLibrary.Data.Models;
using SchoolLibrary.Services;
using SchoolLibrary.Web.Models;

namespace SchoolLibrary.Web.Controllers;

public class BooksController(BookService service, GenreService genres) : AppController
{
    [HttpGet]
    public IActionResult Index([FromQuery] BookFilter filter)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest();
        }

        return View(new BooksIndexViewModel(filter, service.SearchBooks(filter), genres.GetAll()));
    }

    [HttpGet]
    public IActionResult Details(int id)
    {
        var book = service.GetBook(id);
        return book is null ? NotFound() : View(book);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return BookForm(new BookFormModel { Year = DateTime.Today.Year, TotalCopies = 1 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(BookFormModel model)
    {
        if (!ModelState.IsValid)
        {
            return BookForm(model);
        }

        var result = service.Create(model.Title, model.Author, model.Year!.Value, model.TotalCopies!.Value, model.GenreId!.Value);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            return BookForm(model);
        }

        Notify(result);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var book = service.GetBook(id);
        return book is null ? NotFound() : BookForm(new BookFormModel
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            Year = book.Year,
            TotalCopies = book.TotalCopies,
            GenreId = book.GenreId
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit([FromRoute] int id, BookFormModel model)
    {
        model.Id = id;
        if (!ModelState.IsValid)
        {
            return BookForm(model);
        }

        var result = service.Update(id, model.Title, model.Author, model.Year!.Value, model.TotalCopies!.Value, model.GenreId!.Value);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            return BookForm(model);
        }

        Notify(result);
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public IActionResult Delete(int id)
    {
        var book = service.GetBook(id);
        return book is null ? NotFound() : View(book);
    }

    [HttpPost]
    [ActionName(nameof(Delete))]
    [ValidateAntiForgeryToken]
    public IActionResult ConfirmDelete([FromRoute] int id)
    {
        var result = service.Delete(id);
        Notify(result);
        return result.Success
            ? RedirectToAction(nameof(Index))
            : RedirectToAction(nameof(Details), new { id });
    }

    private ViewResult BookForm(BookFormModel model)
    {
        model.Genres = new SelectList(genres.GetAll(), "Id", "Name", model.GenreId);
        return View(model);
    }
}
