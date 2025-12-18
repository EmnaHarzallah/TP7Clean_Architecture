using Microsoft.AspNetCore.Mvc;
using TP7CleanArch.Application;
using TP7CleanArch.Domain.Entities;
using TP7CleanArch.Domain.Interfaces;
using TP7CleanArch.Infrastructure.Repositories;

namespace TP7CleanArch.Interface.Controllers
{
    public class FilmController : Controller
    {
        private readonly ObtenirFilmsFavorisService _filmsFavorisService;
        private readonly AjouterAvisService _ajouterAvisService;
        private readonly IAvisRepository _avisRepository;

        private readonly IFilmRepository _filmRepository;

        public FilmController(
     ObtenirFilmsFavorisService filmsFavorisService,
     AjouterAvisService ajouterAvisService,
     IAvisRepository avisRepository,
     IFilmRepository filmRepository)
        {
            _filmsFavorisService = filmsFavorisService;
            _ajouterAvisService = ajouterAvisService;
            _avisRepository = avisRepository;
            _filmRepository = filmRepository;
        }

        public IActionResult Index()
        {
            return View();
        }


        [HttpGet]
        [HttpGet]
        public IActionResult FilmsParGenre(string genre)
        {
            Console.WriteLine($"=== FilmsParGenre appelé avec genre: '{genre}' ===");

            var films = _filmRepository.GetByGenre(genre);

            Console.WriteLine($"Nombre de films trouvés: {films.Count()}");
            foreach (var film in films)
            {
                Console.WriteLine($"- {film.Titre} ({film.Genre})");
            }

            ViewBag.Genre = genre;
            return View(films);
        }

        // 1. Page des films favoris d'un client
        public IActionResult Favoris(int clientId)
        {
            var films = _filmsFavorisService.GetFilmsFavoris(clientId);
            return View(films);
        }

        // 2. Formulaire pour ajouter un avis
        [HttpGet]
        public IActionResult AjouterAvis(int filmId)
        {
            var avis = new Avis { FilmId = filmId };
            return View(avis);
        }

        [HttpPost]
        public IActionResult AjouterAvis(Avis avis)
        {
            if (ModelState.IsValid)
            {
                _ajouterAvisService.AjouterAvis(avis);
                return RedirectToAction("Moyenne", new { filmId = avis.FilmId });
            }
            return View(avis);
        }

        // 3. Afficher la moyenne des notes pour un film
        public IActionResult Moyenne(int filmId)
        {
            var moyenne = _avisRepository.GetMoyennePourFilm(filmId);
            ViewBag.FilmId = filmId;
            ViewBag.Moyenne = moyenne;
            return View();
        }
    }
}
