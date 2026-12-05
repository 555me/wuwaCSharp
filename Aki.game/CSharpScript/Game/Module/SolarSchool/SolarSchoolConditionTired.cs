using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ActivityCondition;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolConditionTired : ActivityConditionBase
{
	private int[] Stages = Array.Empty<int>();

	protected override bool CanListenInternal => true;

	protected override bool OnInitialize(ConditionParams p)
	{
		Stages = p.GetIntList("Stages").ToArray();
		return Stages.Length != 0;
	}

	protected override bool OnCheck()
	{
		int currentStage = (int)GetCurrentStage();
		int[] stages = Stages;
		for (int i = 0; i < stages.Length; i++)
		{
			if (stages[i] == currentStage)
			{
				return true;
			}
		}
		return false;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<ESolarSchoolSecondAttr>(EEventName.SolarSchoolAttrChanged, OnAttrChanged);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<ESolarSchoolSecondAttr>(EEventName.SolarSchoolAttrChanged, OnAttrChanged);
	}

	protected override void OnClear()
	{
		Stages = Array.Empty<int>();
	}

	private void OnAttrChanged(ESolarSchoolSecondAttr attr)
	{
		if (attr == ESolarSchoolSecondAttr.Fatigue)
		{
			FinishExecute();
		}
	}

	private ESolarSchoolFatigueStage GetCurrentStage()
	{
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		int paramNumber = SolarSchoolConfig.Instance.GetParamNumber(instance.ActivityId, "TiredThreshold");
		int paramNumber2 = SolarSchoolConfig.Instance.GetParamNumber(instance.ActivityId, "SickThreshold");
		return SolarSchoolUtils.CalcFatigueStage(instance.GetConditionAttr(ESolarSchoolSecondAttr.Fatigue), paramNumber, paramNumber2);
	}
}
