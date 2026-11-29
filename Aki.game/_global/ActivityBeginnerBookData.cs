using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

public class ActivityBeginnerBookData : ActivityBaseData
{
	public List<int> AllBeginnerTargetList = new List<int>();

	public Dictionary<int, bool> UnLockBeginnerMap = new Dictionary<int, bool>();

	public Dictionary<int, bool> FinishBeginnerMap = new Dictionary<int, bool>();

	protected override void PhraseEx(ActivityData data)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		AllBeginnerTargetList.Clear();
		List<WorldNewJourney> list = ConfigCommon.ToList<WorldNewJourney>((IReadOnlyList<WorldNewJourney>)(ActivityBeginnerBookConfig.Instance?.GetAllActivityBeginnerConfig()));
		if (list == null)
		{
			return;
		}
		list.Sort((WorldNewJourney a, WorldNewJourney b) => a.Sort - b.Sort);
		foreach (WorldNewJourney item in list)
		{
			WorldNewJourney current = item;
			AllBeginnerTargetList.Add(current.Id);
		}
	}

	protected override bool GetExDataFinishShowState()
	{
		foreach (int allBeginnerTarget in AllBeginnerTargetList)
		{
			if (!GetFinishState(allBeginnerTarget))
			{
				return false;
			}
		}
		return true;
	}

	public bool GetEnableJump(int beginnerId)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		ActivityBeginnerBookConfig instance = ActivityBeginnerBookConfig.Instance;
		if (instance != null)
		{
			WorldNewJourney activityBeginnerConfig = instance.GetActivityBeginnerConfig(beginnerId);
			if (activityBeginnerConfig.ConditionId == 0)
			{
				return true;
			}
		}
		if (!UnLockBeginnerMap.TryGetValue(beginnerId, out var value))
		{
			return false;
		}
		return value;
	}

	public bool GetFinishState(int beginnerId)
	{
		if (!FinishBeginnerMap.TryGetValue(beginnerId, out var value))
		{
			return false;
		}
		return value;
	}
}
