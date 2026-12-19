using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SchoolLibrary.Data.Models;
using SchoolLibrary.Services;
using SchoolLibrary.Web.Models;

namespace SchoolLibrary.Web.Controllers;

public class LoansController(LoanService loans, BookService books, ReaderService readers) : AppController
{
    [HttpGet]
    public IActionResult Index(LoanFilter filter = LoanFilter.Active)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest();
        }

        var today = DateTime.Today;
        return View(new LoanListModel(filter, today, loans.GetLoans(filter, today)));
    }

    [HttpGet]
    public IActionResult Create(int? bookId)
    {
        return LoanForm(new LoanFormModel { BookId = bookId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(LoanFormModel model)
    {
        if (!ModelState.IsValid)
        {
            return LoanForm(model);
        }

        var result = loans.Borrow(model.BookId!.Value, model.ReaderId!.Value, DateTime.Today);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            return LoanForm(model);
        }

        Notify(result);
        return RedirectToAction(nameof(Index));
    }

    private ViewResult LoanForm(LoanFormModel model)
    {
        model.Books = books.SearchBooks(null)
            .Where(book => book.AvailableCopies > 0)
            .Select(book => new SelectListItem(
                $"{book.Title} — {book.Author} (налични: {book.AvailableCopies})", book.Id.ToString()))
            .ToList();
        model.Readers = readers.GetAll()
            .Select(reader => new SelectListItem(
                $"{reader.FullName} ({reader.Grade})", reader.Id.ToString()))
            .ToList();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Return([FromRoute] int id, LoanFilter filter = LoanFilter.Active)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest();
        }

        Notify(loans.Return(id, DateTime.Today));
        return RedirectToAction(nameof(Index), new { filter });
    }
}
