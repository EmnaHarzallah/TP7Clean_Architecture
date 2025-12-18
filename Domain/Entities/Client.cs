using System.Collections.Generic;
using TP7CleanArch.Domain.Entities;

namespace TP7CleanArch.Domain.Entities
{

    public class Client
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public List<Film> FilmsFavoris { get; set; } = new();
        public ICollection<Avis> Avis { get; set; } = new List<Avis>();
    }
}