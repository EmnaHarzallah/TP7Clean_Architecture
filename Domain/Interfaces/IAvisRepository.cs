namespace TP7CleanArch.Domain.Interfaces;

using TP7CleanArch.Domain.Entities;
public interface IAvisRepository
{
    void Add(Avis avis);
    double GetMoyennePourFilm(int filmId);
}