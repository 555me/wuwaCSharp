using System;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Planning;

public sealed class DartsRuntimeRandomSource : IDartsRandomSource
{
	[StaticVariableRuleIgnore]
	public static readonly DartsRuntimeRandomSource Shared = new DartsRuntimeRandomSource();

	private DartsRuntimeRandomSource()
	{
	}

	public float NextUnitFloat()
	{
		return Random.Shared.NextSingle();
	}

	public int NextInt(int maxExclusive)
	{
		if (maxExclusive > 1)
		{
			return Random.Shared.Next(maxExclusive);
		}
		return 0;
	}
}
