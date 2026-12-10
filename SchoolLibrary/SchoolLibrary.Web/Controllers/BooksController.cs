using Microsoft.AspNetCore.Mvc;
using SchoolLibrary.Services;

namespace SchoolLibrary.Web.Controllers;

public class BooksController : Controller
{
    private readonly BookService service;
    public BooksController(BookService service)
    {
        this.service = service;
    }

    public IActionResult Index(string? search)
    {
        ViewData["Search"] = search;
        return View(service.SearchBooks(search));
    }

    public IActionResult Details(int id)
    {
        var book = service.GetBook(id);
        if (book == null) return NotFound();
        return View(book);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Borrow(int id)
    {
        TempData["Message"] = service.BorrowBook(id);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Return(int id)
    {
        TempData["Message"] = service.ReturnBook(id);
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Create()
    {
        return View("QuickCreate");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(string? title, string? author)
    {
        TempData["Message"] = service.AddBook(title, author);
        return RedirectToAction(nameof(Index));
    }
}
