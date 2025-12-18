namespace TP7CleanArch.Domain.Interfaces;

using TP7CleanArch.Domain.Entities;
using System.Collections.Generic;
public interface IFilmRepository
{
    Film GetById(int id);
    IEnumerable<Film> GetAll();
    IEnumerable<Film> GetByGenre(string genre);
    void Add(Film film);
}