using CleanArchitecture.PracticalTest.Domain.Common;
using CleanArchitecture.PracticalTest.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CleanArchitecture.PracticalTest.Domain.Entities
{
    public class Route : BaseDomainModel
    {
        public Guid Id { get; private set; }
        public string Origin { get; private set; }
        public string Destination { get; private set; }
        public decimal DistanceKm { get; private set; }
        public decimal EstimatedHours { get; private set; }

        private Route() { } // Para EF Core

        public Route(string origin, string destination, decimal distanceKm, decimal estimatedHours)
        {
            if (string.IsNullOrWhiteSpace(origin))
                throw new DomainException("Route.OriginRequired", "El origen es obligatorio");

            if (string.IsNullOrWhiteSpace(destination))
                throw new DomainException("Route.DestinationRequired", "El destino es obligatorio");

            if (distanceKm <= 0)
                throw new DomainException("Route.InvalidDistance", "La distancia debe ser mayor a 0");

            if (estimatedHours <= 0)
                throw new DomainException("Route.InvalidTime", "El tiempo estimado debe ser mayor a 0");

            Id = Guid.NewGuid();
            Origin = origin;
            Destination = destination;
            DistanceKm = distanceKm;
            EstimatedHours = estimatedHours;
        }
    }
}
