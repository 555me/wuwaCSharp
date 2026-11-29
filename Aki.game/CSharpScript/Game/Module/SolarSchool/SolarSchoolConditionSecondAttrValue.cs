using System;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ActivityCondition;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolConditionSecondAttrValue : ActivityConditionBase
{
	private ESolarSchoolSecondAttr Attr;

	private int MinValue;

	private int MaxValue;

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
		MinValue = p.GetInt("Min", int.MinValue);
		MaxValue = p.GetInt("Max", int.MaxValue);
		return true;
	}

	protected override bool OnCheck()
	{
		int conditionAttr = SolarSchoolGamePlayModel.Instance.GetConditionAttr(Attr);
		if (conditionAttr >= MinValue)
		{
			return conditionAttr <= MaxValue;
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
		Attr = ESolarSchoolSecondAttr.None;
		MinValue = 0;
		MaxValue = 0;
	}

	private void OnAttrChanged(ESolarSchoolSecondAttr attr)
	{
		if (attr == Attr)
		{
			FinishExecute();
		}
	}
}
