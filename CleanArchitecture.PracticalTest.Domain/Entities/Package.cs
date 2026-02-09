using CleanArchitecture.PracticalTest.Domain.Common;
using CleanArchitecture.PracticalTest.Domain.Enums;
using CleanArchitecture.PracticalTest.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.PracticalTest.Domain.Entities
{
    public class Package : BaseDomainModel
    {
       
        public decimal WeightKg { get; private set; }
        public decimal LengthCm { get; private set; }
        public decimal WidthCm { get; private set; }
        public decimal HeightCm { get; private set; }

        public decimal VolumeCm3 => LengthCm * WidthCm * HeightCm;

        public PackageStatus Status { get; private set; }

        public Guid? RouteId { get; private set; }

        public decimal? ShippingCost { get; private set; }

        public List<PackageStatusHistory> StatusHistory { get; private set; } = new();

        private Package() { } // Para EF Core

        public Package(decimal weightKg, decimal lengthCm, decimal widthCm, decimal heightCm)
        {
            ValidateDimensions(weightKg, lengthCm, widthCm, heightCm);

            Id = Guid.NewGuid();
            CreatedAt = DateTime.UtcNow;

            WeightKg = weightKg;
            LengthCm = lengthCm;
            WidthCm = widthCm;
            HeightCm = heightCm;

            Status = PackageStatus.Registrado;

            AddHistory(null, PackageStatus.Registrado, "Creación del paquete");
        }

        private void ValidateDimensions(decimal weight, decimal length, decimal width, decimal height)
        {
            if (weight < 0.1m || weight > 50m)
                throw new DomainException("Package.InvalidWeight",
                    "El peso debe estar entre 0.1 y 50 kg");

            if (length > 150 || width > 150 || height > 150)
                throw new DomainException("Package.InvalidDimensions",
                    "Ninguna dimensión puede superar 150 cm");

            var volume = length * width * height;

            if (volume > 1_000_000m)
                throw new DomainException("Package.InvalidVolume",
                    "El volumen no puede superar 1,000,000 cm³");
        }

        public void ChangeStatus(PackageStatus newStatus, string? reason = null)
        {
            if (Status == PackageStatus.Entregado || Status == PackageStatus.Devuelto)
                throw new DomainException("Package.InvalidStatusTransition",
                    "No se puede cambiar el estado de un paquete entregado o devuelto");

            if (!IsValidTransition(newStatus))
                throw new DomainException("Package.InvalidStatusTransition",
                    $"No se puede cambiar de {Status} a {newStatus}");

            var previous = Status;
            Status = newStatus;
            UpdatedAt = DateTime.UtcNow;

            AddHistory(previous, newStatus, reason);
        }

        private bool IsValidTransition(PackageStatus newStatus)
        {
            return Status switch
            {
                PackageStatus.Registrado => newStatus == PackageStatus.EnBodega,
                PackageStatus.EnBodega =>
                    newStatus == PackageStatus.EnTransito ||
                    newStatus == PackageStatus.Devuelto,
                PackageStatus.EnTransito =>
                    newStatus == PackageStatus.EnReparto ||
                    newStatus == PackageStatus.Devuelto,
                PackageStatus.EnReparto =>
                    newStatus == PackageStatus.Entregado ||
                    newStatus == PackageStatus.Devuelto,
                _ => false
            };
        }

        public void AssignRoute(Route route)
        {
            if (Status != PackageStatus.EnBodega)
                throw new DomainException("Package.RouteInvalidState",
                    "Solo se puede asignar ruta cuando el paquete está EnBodega");

            RouteId = route.Id;
            ChangeStatus(PackageStatus.EnTransito, "Ruta asignada");
        }

        public void SetShippingCost(decimal cost)
        {
            ShippingCost = cost;
            UpdatedAt = DateTime.UtcNow;
        }

        private void AddHistory(PackageStatus? previous, PackageStatus current, string? reason)
        {
            StatusHistory.Add(new PackageStatusHistory(
                Id,
                previous ?? current,
                current,
                reason));
        }
    }
}
