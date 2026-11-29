namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckGravityFlipEntityDirectionSameAsPlayerInfo : CodeCondition
{
	public int EntityId;

	public override ECodeCondition CodeType => ECodeCondition.CheckGravityFlipEntityDirectionSameAsPlayer;
}
