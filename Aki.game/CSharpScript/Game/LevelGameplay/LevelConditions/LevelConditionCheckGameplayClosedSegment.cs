using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckGameplayClosedSegment : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (IsInNormalDungeon(inConditionInfo))
		{
			return true;
		}
		if (FindRunningTimerTree() != null)
		{
			return true;
		}
		return false;
	}

	private bool IsInNormalDungeon(Condition inConditionInfo)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		int instanceId = CreatureModel.Instance.GetInstanceId();
		Nullable val = InstanceDungeonConfig.Instance?.GetConfig(instanceId);
		if (val.HasValue)
		{
			InstanceDungeon value = val.Value;
			if (value.InstType == 2)
			{
				return true;
			}
		}
		return false;
	}

	private BaseBehaviorTree? FindRunningTimerTree()
	{
		foreach (BaseBehaviorTree value in GeneralLogicTreeModel.Instance.GetAllBehaviorTrees().Values)
		{
			int num = 1;
			List<string> list = new List<string>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<string> span = CollectionsMarshal.AsSpan(list);
			int index = 0;
			span[index] = ETimerTypeExtensions.ToEnumString((ETimerType)3);
			if (value.HasRunningTimers(null, list))
			{
				return value;
			}
		}
		return null;
	}
}
