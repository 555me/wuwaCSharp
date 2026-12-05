namespace CSharpScript.Game.LevelGameplay.SplineConstrainedDrag.Capability;

public interface IDragGroupStat
{
	int Total { get; set; }

	int[] StateCounts { get; set; }

	int ConditionOkCount { get; set; }

	bool HasActive { get; set; }
}
