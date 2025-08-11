using Microsoft.AspNetCore.Mvc;
using peliculas.Models;
using System.Collections.Generic;
using System.Linq;

namespace peliculas.Controllers
{
    public class MoviesController : Controller
    {
        private static readonly List<string> Categories = new() { "Acción", "Comedia", "Drama" };
        private static readonly List<Movie> Movies = new()
        {
            new Movie { Id = 2, Title = "Mad Max", Category = "Acción", Description = "Acción post-apocalíptica." },
            new Movie { Id = 2, Title = "Superbad", Category = "Comedia", Description = "Comedia adolescente." },
            new Movie { Id = 3, Title = "El Padrino", Category = "Drama", Description = "Crimen y drama familiar." }
        };

        public IActionResult Index()
        {
            return View(Categories);
        }

        public IActionResult List(string category)
        {
            var movies = Movies.Where(m => m.Category == category).ToList();
            ViewBag.Category = category;
            return View(movies);
        }

        [HttpGet]
        public IActionResult Suggest()
        {
            ViewBag.Categories = Categories;
            return View();
        }

        [HttpPost]
        public IActionResult Suggest(MovieSuggestion suggestion)
        {
            ViewBag.Categories = Categories;
            if (!ModelState.IsValid)
            {
                return View(suggestion);
            }
            TempData["SuggestedTitle"] = suggestion.Title;
            return RedirectToAction("ThankYou");
        }

        public IActionResult ThankYou()
        {
            ViewBag.Title = TempData["SuggestedTitle"];
            return View();
        }
    }
}
