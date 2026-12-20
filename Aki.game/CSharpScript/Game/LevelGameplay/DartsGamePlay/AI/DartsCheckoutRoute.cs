using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.AI;

public sealed class DartsCheckoutRoute
{
	public DartsTargetZone[] Targets { get; }

	public int Count => Targets.Length;

	public DartsCheckoutRoute(DartsTargetZone[] targets)
	{
		Targets = targets;
	}
}
