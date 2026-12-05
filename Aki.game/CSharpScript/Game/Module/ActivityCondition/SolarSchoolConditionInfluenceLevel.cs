using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.SolarSchool;

namespace CSharpScript.Game.Module.ActivityCondition;

public class SolarSchoolConditionInfluenceLevel : ActivityConditionBase
{
	private ESolarSchoolInfluence Influence;

	private bool IsValidInfluence;

	private bool HasExactLevel;

	private int ExactLevel;

	private int MinLevel;

	private int MaxLevel;

	protected override bool CanListenInternal => true;

	protected override bool OnInitialize(ConditionParams p)
	{
		Influence = (ESolarSchoolInfluence)p.GetInt("InfluenceId");
		IsValidInfluence = Influence != ESolarSchoolInfluence.None && Enum.IsDefined(typeof(ESolarSchoolInfluence), Influence);
		HasExactLevel = p.Has("Level");
		ExactLevel = p.GetInt("Level");
		MinLevel = p.GetInt("Min", int.MinValue);
		MaxLevel = p.GetInt("Max", int.MaxValue);
		return true;
	}

	protected override bool OnCheck()
	{
		if (!IsValidInfluence)
		{
			return false;
		}
		int conditionInfluenceLevel = SolarSchoolGamePlayModel.Instance.GetConditionInfluenceLevel(Influence);
		if (!HasExactLevel)
		{
			if (conditionInfluenceLevel >= MinLevel)
			{
				return conditionInfluenceLevel <= MaxLevel;
			}
			return false;
		}
		return conditionInfluenceLevel == ExactLevel;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.SolarSchoolInfluenceChanged, (Action)OnInfluenceChanged);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.SolarSchoolInfluenceChanged, (Action)OnInfluenceChanged);
	}

	protected override void OnClear()
	{
		Influence = ESolarSchoolInfluence.None;
		IsValidInfluence = false;
		HasExactLevel = false;
		ExactLevel = 0;
		MinLevel = 0;
		MaxLevel = 0;
	}

	private void OnInfluenceChanged()
	{
		FinishExecute();
	}
}
