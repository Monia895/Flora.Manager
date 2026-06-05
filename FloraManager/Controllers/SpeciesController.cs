using Microsoft.AspNetCore.Mvc;

public class SpeciesController : Controller // Dziedziczy z Controller, więc ma metodę View()
{
    public IActionResult Index() => View(); // To działa!
}