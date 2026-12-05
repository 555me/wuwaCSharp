namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolInstanceInProgressState : SolarSchoolInProgressStateBase
{
	private SolarSchoolInstanceExploreTask? ExploreTask => CurrentTask as SolarSchoolInstanceExploreTask;

	protected override void OnEnterState(ESolarSchoolStageStateType? prev)
	{
		RunTask(new SolarSchoolInstanceExploreTask());
	}

	protected override void OnTaskFinish(int taskId)
	{
		FinishDay();
	}

	public override void OnClickGoOut()
	{
		SolarSchoolInstanceExploreTask exploreTask = ExploreTask;
		if (exploreTask == null)
		{
			base.OnClickGoOut();
		}
		else
		{
			exploreTask.OnClickGoOut();
		}
	}

	public override void OnClickMapLocation(int locationId)
	{
		SolarSchoolInstanceExploreTask exploreTask = ExploreTask;
		if (exploreTask == null)
		{
			base.OnClickMapLocation(locationId);
		}
		else
		{
			exploreTask.OnClickMapLocation(locationId);
		}
	}

	public override void OnPlayerChooseOption(int locationId, int optionId)
	{
		SolarSchoolInstanceExploreTask exploreTask = ExploreTask;
		if (exploreTask == null)
		{
			base.OnPlayerChooseOption(locationId, optionId);
		}
		else
		{
			exploreTask.OnPlayerChooseOption(locationId, optionId);
		}
	}
}
