namespace Aki.Game.Module.WantedCriminal;

public readonly record struct WantedItemRecord
{
	public int ItemId { get; init; }

	public int ObtainCount { get; init; }

	public int TotalCount { get; init; }
}
