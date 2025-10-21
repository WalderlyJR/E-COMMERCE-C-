using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ProjetoSouzaMvc.Models;

namespace ProjetoSouzaMvc.Controllers;

public class HomeController : Controller
{

    // registro básicos de informações para o funcionamento da aplicação
    private readonly ILogger<HomeController> _logger;

    /*  injetamos a dependênci */
    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    // criamos metodos para exibir s nossas views principais da pasta Home

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Sobre()
    {
        return View();
    }

    public IActionResult Ajuda()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult TermosDeUso()
    {
        return View();
    }


    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
