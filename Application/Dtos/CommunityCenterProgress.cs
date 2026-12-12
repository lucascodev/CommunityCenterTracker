namespace CommunityCenterTracker.Application.Dtos;

public sealed record CommunityCenterProgress(bool IsJojaRoute, IReadOnlyList<RoomProgress> Rooms)
{
    public static CommunityCenterProgress JojaRoute { get; } = new(true, Array.Empty<RoomProgress>());

    public bool IsComplete => !IsJojaRoute && Rooms.All(room => room.IsComplete);
}
