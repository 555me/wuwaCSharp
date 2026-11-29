using CSharpScript.Game.LevelGamePlay.LevelConditions;

public interface IRandomPlotCondition
{
	int ConditionGroupId { get; set; }

	ConditionPassCallback Callback { get; set; }
}
