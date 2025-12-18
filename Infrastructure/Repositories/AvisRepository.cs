using System.Collections.Generic;
using System.Linq;
using TP7CleanArch.Domain.Entities;
using TP7CleanArch.Domain.Interfaces;
using TP7CleanArch.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace TP7CleanArch.Infrastructure.Repositories
{
    public class AvisRepository : IAvisRepository
    {
        private readonly AppDbContext _context;

        public AvisRepository(AppDbContext context)
        {
            _context = context;
        }

        // Ajouter un avis dans la base
        public void Add(Avis avis)
        {
            _context.Avis.Add(avis);
            _context.SaveChanges();
        }

        // Récupérer tous les avis pour un film
        public IEnumerable<Avis> GetAvisParFilm(int filmId)
        {
            return _context.Avis
                .Where(a => a.FilmId == filmId)
                .ToList();
        }

        // Calculer la moyenne des notes pour un film
        public double GetMoyennePourFilm(int filmId)
        {
            var avisFilm = _context.Avis.Where(a => a.FilmId == filmId);
            return avisFilm.Any() ? avisFilm.Average(a => a.Note) : 0;
        }

        // Supprimer un avis (optionnel)
        public void Remove(int avisId)
        {
            var avis = _context.Avis.Find(avisId);
            if (avis != null)
            {
                _context.Avis.Remove(avis);
                _context.SaveChanges();
            }
        }
    }
}
