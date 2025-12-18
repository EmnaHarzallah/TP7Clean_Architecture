

using TP7CleanArch.Domain.Entities;
using TP7CleanArch.Domain.Interfaces;
using System.Collections.Generic;

namespace TP7CleanArch.Application
{
    public class ObtenirFilmsFavorisService
    {
        private readonly IClientRepository _clientRepository;

        public ObtenirFilmsFavorisService(IClientRepository clientRepository)
        {
            _clientRepository = clientRepository;
        }

        public IEnumerable<Film> GetFilmsFavoris(int clientId)
        {
            return _clientRepository.GetFilmsFavoris(clientId);
        }
    }
}