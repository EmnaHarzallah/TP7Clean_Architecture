using System.Collections.Generic;
using System.Linq;
using TP7CleanArch.Domain.Entities;
using TP7CleanArch.Domain.Interfaces;
using TP7CleanArch.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace TP7CleanArch.Infrastructure.Repositories
{
    public class ClientRepository : IClientRepository
    {
        private readonly AppDbContext _context;

        public ClientRepository(AppDbContext context)
        {
            _context = context;
        }

        // Récupérer un client par ID
        public Client GetById(int id)
        {
            return _context.Clients
                .FirstOrDefault(c => c.Id == id);
        }

        // Récupérer les films favoris d'un client
        public IEnumerable<Film> GetFilmsFavoris(int clientId)
        {
            var client = _context.Clients
                .Include(c => c.FilmsFavoris)
                .FirstOrDefault(c => c.Id == clientId);

            return client != null ? client.FilmsFavoris : new List<Film>();
        }

        // Ajouter un client (optionnel)
        public void Add(Client client)
        {
            _context.Clients.Add(client);
            _context.SaveChanges();
        }
    }
}
