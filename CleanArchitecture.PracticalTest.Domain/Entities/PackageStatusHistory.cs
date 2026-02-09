using CleanArchitecture.PracticalTest.Domain.Common;
using CleanArchitecture.PracticalTest.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.PracticalTest.Domain.Entities
{
    public class PackageStatusHistory : BaseDomainModel
    {
        public Guid Id { get; private set; }
        public Guid PackageId { get; private set; }
        public PackageStatus PreviousStatus { get; private set; }
        public PackageStatus NewStatus { get; private set; }
        public DateTime ChangedAt { get; private set; }
        public string? Reason { get; private set; }

        private PackageStatusHistory() { }

        public PackageStatusHistory(
            Guid packageId,
            PackageStatus previousStatus,
            PackageStatus newStatus,
            string? reason = null)
        {
            Id = Guid.NewGuid();
            PackageId = packageId;
            PreviousStatus = previousStatus;
            NewStatus = newStatus;
            ChangedAt = DateTime.UtcNow;
            Reason = reason;
        }
    }
}
