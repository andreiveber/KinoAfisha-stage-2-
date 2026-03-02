using Microsoft.AspNetCore.Mvc;
using KinoAfisha.Models;

namespace KinoAfisha.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        var films = SampleData.GetFilms();
        return View(films); 
    }
}