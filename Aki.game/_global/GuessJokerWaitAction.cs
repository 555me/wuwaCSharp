public class GuessJokerWaitAction : GuessJokerActionBase
{
	public GuessJokerWaitAction(float waitTime)
	{
		Duration = waitTime;
	}

	protected override void OnStart()
	{
	}
}
