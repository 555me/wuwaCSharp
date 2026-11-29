using System.Collections.Generic;
using Aki.Protocol;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotoDevelop;

public class ActivityMotorDevelopData : ActivityBaseData
{
	private const int FIRSTOPEN = 1;

	private const int FIRSTUNLOCK = 2;

	private readonly Dictionary<int, ConditionTask> TaskMap = new Dictionary<int, ConditionTask>();

	protected override void PhraseEx(ActivityData data)
	{
		MotorDevelopActivityData motorDevelopActivityData = data.MotorDevelopActivityData;
		RepeatedField<ConditionTask> val = ((motorDevelopActivityData != null) ? motorDevelopActivityData.Task : null);
		if (val != null)
		{
			InitMotorDevelopTask((IReadOnlyList<ConditionTask>)val);
		}
	}

	public void InitMotorDevelopTask(IReadOnlyList<ConditionTask> tasks)
	{
		TaskMap.Clear();
		foreach (ConditionTask task in tasks)
		{
			TaskMap[task.Id] = task;
		}
	}

	public void UpdateMotorDevelopTask(IReadOnlyList<ConditionTask> tasks)
	{
		foreach (ConditionTask task in tasks)
		{
			TaskMap[task.Id] = task;
		}
	}

	public List<ConditionTask> GetMotorDevelopTaskList()
	{
		return new List<ConditionTask>(TaskMap.Values);
	}

	public void SetActivityFirstUnlockUnReadFlag(int flagId)
	{
		ActivityModel.Instance?.SaveActivityData(Id, 2, 0, 0, flagId);
	}

	public void CheckAndCloseFirstUnlockReadFlag()
	{
		if (IsUnLock())
		{
			SetActivityFirstUnlockUnReadFlag(0);
		}
	}

	public override bool GetExDataRedPointShowState()
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Invalid comparison between Unknown and I4
		int? num = ActivityModel.Instance?.GetActivityCacheData(Id, 0, 1, 0, 0);
		if (num.HasValue && num != 0)
		{
			return true;
		}
		int? num2 = ActivityModel.Instance?.GetActivityCacheData(Id, 0, 2, 0, 0);
		if (num2.HasValue && num2 != 0)
		{
			return true;
		}
		foreach (ConditionTask item in new List<ConditionTask>(TaskMap.Values))
		{
			if ((int)item.Status == 1)
			{
				return true;
			}
		}
		return false;
	}

	protected override bool GetExDataFinishShowState()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		foreach (ConditionTask item in new List<ConditionTask>(TaskMap.Values))
		{
			if ((int)item.Status != 2)
			{
				return false;
			}
		}
		return true;
	}
}
