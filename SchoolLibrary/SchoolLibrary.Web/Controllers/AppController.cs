using Microsoft.AspNetCore.Mvc;
using SchoolLibrary.Services;

namespace SchoolLibrary.Web.Controllers;

public abstract class AppController : Controller
{
    protected void Notify(OperationResult result)
    {
        TempData["Message"] = result.Message;
        TempData["MessageSuccess"] = result.Success;
    }
}
