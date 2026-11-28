using Microsoft.AspNetCore.Mvc;
using Contact.Models;
using ContactModel = Contact.Models.Contact;

namespace Contact.Controllers;

public class ContactController : Controller
{
    public IActionResult Index()
    {
        var contactInfo = new ContactModel
        {
            email = "chrysanthus@dotnet.com",
            phone = "000-0000-0000",
            address = "123 Manchester Street, London, UK"
        };
        return View(contactInfo);
    }

}