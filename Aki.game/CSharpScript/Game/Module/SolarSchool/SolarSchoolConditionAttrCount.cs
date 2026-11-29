using System;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ActivityCondition;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolConditionAttrCount : ActivityConditionProgressBase, ISolarSchoolProgressCondition
{
	private ESolarSchoolSecondAttr Attr;

	private int TargetCount;

	private bool UseLocalProgress;

	private int ProgressBaseline;

	protected override bool CanListenInternal => true;

	protected override bool OnInitialize(ConditionParams p)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		Nullable attr = SolarSchoolConfig.Instance.GetAttr(p.GetInt("Attr"));
		if (!attr.HasValue)
		{
			return false;
		}
		SolarSchoolAttr value = attr.Value;
		Attr = (ESolarSchoolSecondAttr)value.AttrType;
		TargetCount = p.GetInt("Count");
		return true;
	}

	public override int GetCurrent()
	{
		int rawCurrent = GetRawCurrent();
		if (!UseLocalProgress)
		{
			return rawCurrent;
		}
		return Math.Max(rawCurrent - ProgressBaseline, 0);
	}

	public override int GetTarget()
	{
		return TargetCount;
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
		Attr = ESolarSchoolSecondAttr.None;
		TargetCount = 0;
		UseLocalProgress = false;
		ProgressBaseline = 0;
	}

	public void RestoreProgress(int progress)
	{
		UseLocalProgress = true;
		ProgressBaseline = Math.Max(GetRawCurrent() - progress, 0);
	}

	public int GetSaveProgress()
	{
		return Math.Clamp(GetCurrent(), 0, GetTarget());
	}

	private int GetRawCurrent()
	{
		return SolarSchoolGamePlayModel.Instance.GetConditionAttr(Attr);
	}

	private void OnAttrChanged(ESolarSchoolSecondAttr attr)
	{
		if (attr == Attr)
		{
			FinishExecute();
		}
	}
}
