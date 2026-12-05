namespace CSharpScript.Game.LevelGamePlay.Common.GameplayAction.ActionImplement;

public class WaitAction : GameplayAction
{
	private float WaitMillisecond;

	protected override bool NeedTickInner => true;

	public void Init(float waitMillisecond)
	{
		WaitMillisecond = waitMillisecond;
	}

	protected override void OnExecuteAction()
	{
	}

	protected override void OnInterruptAction()
	{
	}

	public override void TickAction(float delta)
	{
		WaitMillisecond -= delta;
		if (WaitMillisecond <= 0f)
		{
			FinishExecute();
		}
	}
}
