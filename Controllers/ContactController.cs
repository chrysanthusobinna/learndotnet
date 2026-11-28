using Microsoft.AspNetCore.Mvc;
using Learndotnet.Models;

namespace Learndotnet.Controllers;

public class ContactController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

}