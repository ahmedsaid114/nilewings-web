namespace NileWings.Domain.Common;

/// <summary>Entities carrying an optimistic-concurrency token.</summary>
public interface IHasRowVersion
{
    byte[] RowVersion { get; set; }
}
