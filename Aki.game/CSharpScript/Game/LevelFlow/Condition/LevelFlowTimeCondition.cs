namespace CSharpScript.Game.LevelFlow.Condition;

public class LevelFlowTimeCondition : LevelFlowConditionBase
{
	private float WaitTime;

	private float CurrentTime;

	public void Init(float waitTime)
	{
		WaitTime = waitTime;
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
