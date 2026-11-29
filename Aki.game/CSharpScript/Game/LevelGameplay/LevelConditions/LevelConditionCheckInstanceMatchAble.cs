using System;
using Aki.Config;
using CSharpScript.Module.InstanceDungeon;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckInstanceMatchAble : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between Unknown and I4
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("EntranceId");
		if (limitParams == null)
		{
			return false;
		}
		int num = int.Parse(limitParams);
		InstanceDungeonEntranceModel instance = InstanceDungeonEntranceModel.Instance;
		int selectInstanceId = instance.SelectInstanceId;
		int entranceId = instance.EntranceId;
		if (num == entranceId)
		{
			Nullable config = ConfigInstanceDungeonById.GetConfig(selectInstanceId, true);
			if (!config.HasValue)
			{
				return true;
			}
			InstanceDungeon valueOrDefault = config.GetValueOrDefault();
			return (int)valueOrDefault.OnlineType != 1;
		}
		return false;
	}
}
