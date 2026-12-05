namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckCharacterTagInfo : CodeCondition
{
	public int TagId;

	public bool IsContain;

	public override ECodeCondition CodeType => ECodeCondition.CheckCharacterTag;
}
