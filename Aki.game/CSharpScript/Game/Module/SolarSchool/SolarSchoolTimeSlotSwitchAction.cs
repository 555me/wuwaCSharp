using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.ActivityAction;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolTimeSlotSwitchAction : SolarSchoolActionBase
{
	public const string ParamKeyTimeSlot = "SolarSchoolTimeSlot";

	public const string ParamKeySilent = "SolarSchoolTimeSlotSilent";

	private ESolarSchoolTimeSlot TargetSlot;

	private bool Silent;

	protected override void OnParse(IReadOnlyDictionary<string, string> parameters)
	{
		TargetSlot = (ESolarSchoolTimeSlot)ActivityActionBase.GetParamInt(parameters, "SolarSchoolTimeSlot", (int)TargetSlot);
		Silent = ActivityActionBase.GetParamInt(parameters, "SolarSchoolTimeSlotSilent", Silent ? 1 : 0) != 0;
	}

	protected override void OnStart()
	{
		if (TargetSlot == ESolarSchoolTimeSlot.None)
		{
			Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] TimeSlotSwitchAction 缺少有效 TargetSlot", default(ReadOnlySpan<(string, object)>));
			MarkFailed();
			return;
		}
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		SolarSchoolTimeData timeData = instance.TimeData;
		if (Silent)
		{
			timeData.SetTimeSlot(TargetSlot, syncDisplay: false);
			MarkDone();
			return;
		}
		ESolarSchoolMapTimePhase mapTimePhase = SolarSchoolTimeData.GetMapTimePhase(TargetSlot);
		if (instance.ShouldPlaySlotTransition(timeData.CurrentSlot, TargetSlot) && timeData.DisplayMapTimePhase != mapTimePhase)
		{
			instance.SetSlotTransitionUnplayed();
		}
		timeData.SetTimeSlot(TargetSlot);
		if (!instance.HasSlotTransitionUnplayed)
		{
			instance.RootViewModel?.SnapTimeSlotPhase?.Invoke(mapTimePhase);
		}
		MarkDone();
	}

	protected override void OnDelete()
	{
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		instance.ClearSlotTransitionUnplayed();
		instance.RootViewModel?.StopTimeSlotTransition?.Invoke();
	}
}
