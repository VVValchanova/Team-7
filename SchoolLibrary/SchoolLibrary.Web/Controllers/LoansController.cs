using Microsoft.AspNetCore.Mvc;
using SchoolLibrary.Data.Models;
using SchoolLibrary.Services;
using SchoolLibrary.Web.Models;

namespace SchoolLibrary.Web.Controllers;

public class LoansController(LoanService loans) : AppController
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
