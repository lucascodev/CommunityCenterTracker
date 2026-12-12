using CommunityCenterTracker.Domain.Enums;

namespace CommunityCenterTracker.Application.Ports;

public interface IInventoryReader
{
    int CountOwned(string itemId, ItemQuality minimumQuality);
    int GetMoney();
}
