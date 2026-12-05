using System.Collections.Generic;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolDayEndTask : SolarSchoolTaskBase
{
	private readonly List<SolarSchoolActionBase> Actions;

	public SolarSchoolDayEndTask(List<SolarSchoolActionBase> actions)
	{
		Actions = actions;
	}

	protected override void OnExecute()
	{
		RunThen(Actions, () =>
		{
			Complete();
		});
	}
}
