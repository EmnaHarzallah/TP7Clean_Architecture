using System.Collections.Generic;
using TP7CleanArch.Domain.Entities;

namespace TP7CleanArch.Domain.Entities
{
    public class Film
    {
        public int Id { get; set; }
        public string Titre { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public List<Avis> Avis { get; set; } = new();
    }
}