using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ActivityCondition;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolConditionAvgParam : ActivityConditionBase
{
	private string Key = string.Empty;

	private bool ExpectedValue;

	protected override bool CanListenInternal => true;

	protected override bool OnInitialize(ConditionParams p)
	{
		Key = p.GetString("Key");
		ExpectedValue = p.GetBool("Value", def: true);
		return true;
	}

	protected override bool OnCheck()
	{
		return SolarSchoolGamePlayModel.Instance.AvgParamData.GetParam(Key) == ExpectedValue;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.SolarSchoolAvgParamChanged, (Action)OnAvgParamChanged);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.SolarSchoolAvgParamChanged, (Action)OnAvgParamChanged);
	}

	protected override void OnClear()
	{
		Key = string.Empty;
		ExpectedValue = false;
	}

	private void OnAvgParamChanged()
	{
		FinishExecute();
	}
}
