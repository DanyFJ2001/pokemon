using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.Services;
namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly PokemonServices _productServices;
        public HomeController(ILogger<HomeController> logger, PokemonServices productServices)
        {
            _logger = logger;
            _productServices = productServices;
        }
        public async Task<IActionResult> Index(int page = 1)
        {
            int limit = 20;
            int offset = (page - 1) * limit;
            var pokemonResponse = await _productServices.GetProductsAsync(offset, limit);
            ViewBag.CurrentPage = page;
            ViewBag.HasNext = !string.IsNullOrEmpty(pokemonResponse.Next);
            ViewBag.HasPrevious = !string.IsNullOrEmpty(pokemonResponse.Previous);
            return View(pokemonResponse.Results);
        }
        public async Task<IActionResult> Details(int id)
        {
            var response = await _productServices.GetPokemonDetailAsync(id);
            return View("View", response);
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
}