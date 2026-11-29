namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolEndingTask : SolarSchoolTaskBase
{
	private readonly SolarSchoolActionBase Action;

	private bool ActionFinished;

	public bool ActionSucceeded { get; private set; }

	public SolarSchoolEndingTask(SolarSchoolActionBase action)
	{
		Action = action;
		Action.SetFinishCallback(OnActionDone, OnActionAbort);
	}

	protected override void OnExecute()
	{
		PushAction(Action);
	}

	protected override void OnTick(float deltaTime)
	{
		if (ActionFinished && !HandlerHasWork)
		{
			Complete();
		}
	}

	private void OnActionDone()
	{
		ActionSucceeded = true;
		ActionFinished = true;
	}

	private void OnActionAbort()
	{
		ActionSucceeded = false;
		ActionFinished = true;
	}
}
