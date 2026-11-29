namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckEntityTagInfo : CodeCondition
{
	public int TagId;

	public int EntityId;

	public bool IsContain;

	public override ECodeCondition CodeType => ECodeCondition.CheckEntityTag;
}
