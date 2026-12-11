using Microsoft.AspNetCore.Mvc;
using SchoolLibrary.Services;

namespace SchoolLibrary.Web.Controllers;

public class BooksController(BookService service) : Controller
{
    public IActionResult Index(string? search)
    {
        ViewData["Search"] = search;
        return View(service.SearchBooks(search));
    }

    public IActionResult Details(int id)
    {
        var book = service.GetBook(id);
        return book is null ? NotFound() : View(book);
    }
}
