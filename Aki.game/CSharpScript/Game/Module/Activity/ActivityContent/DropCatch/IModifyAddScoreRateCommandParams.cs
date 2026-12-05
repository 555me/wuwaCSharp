namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;

public class IModifyAddScoreRateCommandParams
{
	public EDropCatchModifierType Type;

	public float Value;

	public float? Duration;

	public EDropCatchCommandSource? Source;
}
