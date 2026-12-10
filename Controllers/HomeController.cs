using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinikSistemi.Models;
using VeterinerKlinikSistemi.Services;

namespace VeterinerKlinikSistemi.Controllers;

public class HomeController : Controller
{
    private readonly IKlinikYonetimService _klinikService;

    public HomeController(IKlinikYonetimService klinikService)
    {
        _klinikService = klinikService;
    }

    // Ana sayfada klinikler listelenir
    public async Task<IActionResult> Index()
    {
        var klinikler = await _klinikService.TumKlinikleriGetirAsync();
        return View(klinikler);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
