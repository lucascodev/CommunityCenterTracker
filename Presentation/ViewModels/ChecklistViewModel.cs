namespace CommunityCenterTracker.Presentation.ViewModels;

public sealed record ChecklistViewModel(
    string Title,
    string? GlobalMessage,
    string RoomCompleteMessage,
    string FooterHint,
    IReadOnlyList<RoomTabViewModel> Rooms)
{
    public int DefaultRoomIndex
    {
        get
        {
            for (var index = 0; index < Rooms.Count; index++)
            {
                if (!Rooms[index].IsComplete)
                    return index;
            }

            return 0;
        }
    }
}
