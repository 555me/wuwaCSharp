namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public abstract class SpringManorGameHandleBase
{
	public abstract int GetCurrentProgress();

	public abstract int GetTotalProgress();

	public abstract void EnterGame();

	public abstract ERedDotName? GetRedDotName();
}
