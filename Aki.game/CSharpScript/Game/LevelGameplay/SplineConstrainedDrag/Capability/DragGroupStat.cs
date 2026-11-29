namespace CSharpScript.Game.LevelGameplay.SplineConstrainedDrag.Capability;

public class DragGroupStat : IDragGroupStat
{
	public int Total { get; set; }

	public required int[] StateCounts { get; set; }

	public int ConditionOkCount { get; set; }

	public bool HasActive { get; set; }
}
