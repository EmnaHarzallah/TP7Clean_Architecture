using TP7CleanArch.Domain.Entities;

namespace TP7CleanArch.Infrastructure
{
    public static class SeedData
    {
        public static void Initialize(AppDbContext context)
        {
            Console.WriteLine("=== Début SeedData.Initialize ===");

            // Vérifie si la DB est déjà remplie
            if (context.Films.Any())
            {
                Console.WriteLine("BD déjà remplie, skip seed");
                return;
            }

            Console.WriteLine(" Ajout des films...");

            // Ajouter des films
            var films = new List<Film>
            {
                new Film { Titre = "Avengers", Genre = "Action" },
                new Film { Titre = "Inception", Genre = "Science-Fiction" },
                new Film { Titre = "La La Land", Genre = "Musical" }
            };
            context.Films.AddRange(films);
            context.SaveChanges();

            Console.WriteLine($"{films.Count} films ajoutés");

            // Ajouter des clients
            var clients = new List<Client>
            {
                new Client { Nom = "Alice", FilmsFavoris = new List<Film> { films[0], films[1] } },
                new Client { Nom = "Bob", FilmsFavoris = new List<Film> { films[2] } }
            };
            context.Clients.AddRange(clients);
            context.SaveChanges(); // Sauvegarder les clients

            Console.WriteLine($" {clients.Count} clients ajoutés");

            // Ajouter des avis
            var avis = new List<Avis>
            {
                new Avis { Film = films[0], Client = clients[0], Note = 5, Commentaire = "Super film !" },
                new Avis { Film = films[1], Client = clients[0], Note = 4, Commentaire = "Très bon film." },
                new Avis { Film = films[2], Client = clients[1], Note = 3, Commentaire = "Sympa." }
            };
            context.Avis.AddRange(avis);
            context.SaveChanges(); // Sauvegarder les avis

            Console.WriteLine($" {avis.Count} avis ajoutés");
            Console.WriteLine("=== Fin SeedData.Initialize ===");
        }
    }
}