using System;
using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Coop;

public class CoopTimeMapTaskSubConditionData : CoopSubConditionDataBase
{
	public long UnlockTime;

	public CoopTimeMapTaskSubConditionData(int id, ECoopSubConditionType taskType)
		: base(id, taskType)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		Nullable coopTaskConfigById = CoopConfig.Instance.GetCoopTaskConfigById(id);
		if (coopTaskConfigById.HasValue)
		{
			CoopTaskConfig value = coopTaskConfigById.Value;
			Title = value.TaskTitle5 ?? "";
		}
	}

	public override bool IsTaskDone()
	{
		if (UnlockTime == 0L)
		{
			return false;
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		return (double)UnlockTime <= serverTime;
	}

	public override void RefreshData(CoopTaskCompleteInfo data)
	{
		UnlockTime = data.UnLockTime;
	}
}
