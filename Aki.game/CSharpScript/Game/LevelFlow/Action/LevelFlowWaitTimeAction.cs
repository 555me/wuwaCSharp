namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowWaitTimeAction : LevelFlowActionBase
{
	private float WaitTime;

	private float CurrentTime;

	public LevelFlowWaitTimeAction Init(float waitTime)
	{
		WaitTime = waitTime * (float)TimeUtil.Instance.InverseMillisecond;
		return this;
	}

	protected override void OnExecute()
	{
		CurrentTime = 0f;
	}

	protected override void OnTick(float delta)
	{
		CurrentTime += delta;
		if (CurrentTime >= WaitTime)
		{
			FinishExecute(isSuccess: true);
		}
	}
}
