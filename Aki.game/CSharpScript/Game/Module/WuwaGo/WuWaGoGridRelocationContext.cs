using CSharpScript.Game.Module.WuwaGo.Model;

namespace CSharpScript.Game.Module.WuwaGo;

public class WuWaGoGridRelocationContext : IWuWaGoGridRelocationContext
{
	public required WuWaGoGrid Grid { get; init; }

	public required Vector StartCoordinate { get; init; }

	public required Vector TargetCoordinate { get; init; }
}
