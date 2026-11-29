namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class ConditionPassCallback
{
	public TConditionPassCallback Callback;

	public object[]? Params;

	public ConditionPassCallback(TConditionPassCallback callback, object[]? parameters = null)
	{
		Callback = callback;
		Params = parameters;
	}
}
