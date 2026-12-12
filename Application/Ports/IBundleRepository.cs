using CommunityCenterTracker.Domain.Entities;

namespace CommunityCenterTracker.Application.Ports;

public interface IBundleRepository
{
    IReadOnlyList<Bundle> GetAll();
}
