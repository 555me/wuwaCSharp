using System.Collections.Generic;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolAutoTimeSlotTask : SolarSchoolTaskBase
{
	private readonly List<SolarSchoolActionBase> Actions = new List<SolarSchoolActionBase>();

	private bool Started;

	public SolarSchoolAutoTimeSlotTask(IReadOnlyList<SolarSchoolActionBase>? actions = null)
	{
		if (actions != null)
		{
			Actions.AddRange(actions);
		}
	}

	protected override void OnExecute()
	{
		Started = true;
		foreach (SolarSchoolActionBase action in Actions)
		{
			PushAction(action);
		}
		Actions.Clear();
	}

	protected override void OnTick(float deltaTime)
	{
		TryComplete();
	}

	private void TryComplete()
	{
		if (Started && !HandlerHasWork)
		{
			Complete();
		}
	}
}
