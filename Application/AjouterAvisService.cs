

using TP7CleanArch.Domain.Entities;
using TP7CleanArch.Domain.Interfaces;
using System.Collections.Generic;

namespace TP7CleanArch.Application
{

    public class AjouterAvisService
    {
        private readonly IAvisRepository _avisRepository;

        public AjouterAvisService(IAvisRepository avisRepository)
        {
            _avisRepository = avisRepository;
        }

        public void AjouterAvis(Avis avis)
        {
            _avisRepository.Add(avis);
        }
    }
}