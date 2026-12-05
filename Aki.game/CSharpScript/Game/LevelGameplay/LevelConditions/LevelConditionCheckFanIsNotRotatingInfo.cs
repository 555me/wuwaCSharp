namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckFanIsNotRotatingInfo : CodeCondition
{
	public int EntityId;

	public override ECodeCondition CodeType => ECodeCondition.CheckFanIsNotRotating;
}
