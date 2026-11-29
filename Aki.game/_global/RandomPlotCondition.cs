using CSharpScript.Game.LevelGamePlay.LevelConditions;

public class RandomPlotCondition : IRandomPlotCondition
{
	public int ConditionGroupId { get; set; }

	public ConditionPassCallback Callback { get; set; }
}
