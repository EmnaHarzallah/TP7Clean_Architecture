namespace TP7CleanArch.Infrastructure.Repositories;

using TP7CleanArch.Domain.Entities;
using TP7CleanArch.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
public class FilmRepository : IFilmRepository
{
    private readonly AppDbContext _context;

    public FilmRepository(AppDbContext context)
    {
        _context = context;
    }

    public void Add(Film film)
    {
        _context.Films.Add(film);
        _context.SaveChanges();
    }

    public IEnumerable<Film> GetAll() => _context.Films.ToList();

    public Film GetById(int id) => _context.Films.Find(id);

    public IEnumerable<Film> GetByGenre(string genre)
    {
        return _context.Films
            .Where(f => f.Genre == genre)
            .ToList();
    }
}
