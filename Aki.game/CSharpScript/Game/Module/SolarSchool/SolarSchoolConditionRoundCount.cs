using CSharpScript.Game.Module.ActivityCondition;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolConditionRoundCount : ActivityConditionBase
{
	private int MinCount;

	private int MaxCount;

	protected override bool CanListenInternal => true;

	protected override bool OnInitialize(ConditionParams p)
	{
		MinCount = p.GetInt("Min", int.MinValue);
		MaxCount = p.GetInt("Max", int.MaxValue);
		return true;
	}

	protected override bool OnCheck()
	{
		int conditionCycleCount = SolarSchoolGamePlayModel.Instance.GetConditionCycleCount();
		if (conditionCycleCount >= MinCount)
		{
			return conditionCycleCount <= MaxCount;
		}
		return false;
	}

	protected override void OnClear()
	{
		MinCount = 0;
		MaxCount = 0;
	}
}
