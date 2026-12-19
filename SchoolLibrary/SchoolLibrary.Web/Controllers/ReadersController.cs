using Microsoft.AspNetCore.Mvc;
using SchoolLibrary.Services;
using SchoolLibrary.Web.Models;

namespace SchoolLibrary.Web.Controllers;

public class ReadersController(ReaderService service) : AppController
{
    [HttpGet]
    public IActionResult Index() => View(service.GetAll());

    [HttpGet]
    public IActionResult Details(int id)
    {
        var reader = service.GetById(id);
        return reader is null ? NotFound() : View(reader);
    }

    [HttpGet]
    public IActionResult Create() => View(new ReaderFormModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(ReaderFormModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = service.Create(model.FirstName, model.LastName, model.Grade, model.Email);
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
        var reader = service.GetById(id);
        return reader is null ? NotFound() : View(new ReaderFormModel
        {
            Id = reader.Id,
            FirstName = reader.FirstName,
            LastName = reader.LastName,
            Grade = reader.Grade,
            Email = reader.Email
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit([FromRoute] int id, ReaderFormModel model)
    {
        model.Id = id;
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = service.Update(id, model.FirstName, model.LastName, model.Grade, model.Email);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            return View(model);
        }

        Notify(result);
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public IActionResult Delete(int id)
    {
        var reader = service.GetById(id);
        return reader is null ? NotFound() : View(reader);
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
}
