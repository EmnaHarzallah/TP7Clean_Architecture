namespace TP7CleanArch.Domain.Interfaces;

using TP7CleanArch.Domain.Entities;
using System.Collections.Generic;
public interface IClientRepository
{
    Client GetById(int id);
    IEnumerable<Film> GetFilmsFavoris(int clientId);
}
