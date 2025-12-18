using Microsoft.AspNetCore.Mvc;
using TP7CleanArch.Application;

namespace TP7CleanArch.Interface
{
    public class ClientController : Controller
    {
        private readonly ObtenirFilmsFavorisService _service;

        public ClientController(ObtenirFilmsFavorisService service)
        {
            _service = service;
        }

        // Affiche les films favoris d'un client
        public IActionResult GetFilmsFavoris(int id)
        {
            var films = _service.GetFilmsFavoris(id);
            return View(films);
        }
    }
}
