using System.Collections.Generic;
using TP7CleanArch.Domain.Entities;
namespace TP7CleanArch.Domain.Entities;

public class Avis
{
    public int Id { get; set; }
    public int Note { get; set; }
    public string Commentaire { get; set; } = string.Empty;

    public int FilmId { get; set; }
    public Film Film { get; set; } = null!;

    public int ClientId { get; set; }
    public Client Client { get; set; } = null!;
}

