using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanArchitecture.PracticalTest.Domain.Common;

public enum EntityStatusFilter
{
    OnlyActive,
    OnlyInactive,
    All
}

public abstract class BaseDomainModel
{
    public Guid Id { get; protected set; }

    public DateTime CreatedAt { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public Guid? UpdatedBy { get; set; }

    public bool IsActive { get; set; } = true;

    // ✅ CLAVE para PostgreSQL + EF Core
    [Timestamp]
    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public byte[] RowVersion { get; set; }
}