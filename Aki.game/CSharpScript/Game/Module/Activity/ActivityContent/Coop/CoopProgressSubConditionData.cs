using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.WorldMap;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Coop;

public class CoopProgressSubConditionData : CoopSubConditionDataBase
{
	private bool IsDone;

	public CoopProgressSubConditionData(int id, ECoopSubConditionType taskType)
		: base(id, taskType)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		Nullable coopTaskConfigById = CoopConfig.Instance.GetCoopTaskConfigById(id);
		if (coopTaskConfigById.HasValue)
		{
			CoopTaskConfig value = coopTaskConfigById.Value;
			Title = value.TaskTitle2 ?? "";
		}
	}

	public override bool IsShowJumpBtn()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		Nullable coopTaskConfigById = CoopConfig.Instance.GetCoopTaskConfigById(Id);
		if (!coopTaskConfigById.HasValue)
		{
			return false;
		}
		CoopTaskConfig value = coopTaskConfigById.Value;
		if (value.ItemId == 0)
		{
			value = coopTaskConfigById.Value;
			return value.Condition2MapId != 0;
		}
		return true;
	}

	public override bool IsTaskDone()
	{
		if (Target == 0)
		{
			return IsDone;
		}
		return Current >= Target;
	}

	public override void RefreshData(CoopTaskCompleteInfo data)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between Unknown and I4
		ConditionTask task = data.Task;
		Current = ((task != null) ? task.Current : 0);
		ConditionTask task2 = data.Task;
		Target = ((task2 != null) ? task2.Target : 0);
		ConditionTask task3 = data.Task;
		IsDone = task3 != null && (int)task3.Status == 1;
	}

	public override void OnJumpClick()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		Nullable coopTaskConfigById = CoopConfig.Instance.GetCoopTaskConfigById(Id);
		CoopTaskConfig value;
		if (coopTaskConfigById.HasValue)
		{
			value = coopTaskConfigById.Value;
			if (value.ItemId != 0)
			{
				value = coopTaskConfigById.Value;
				SkipTaskManager.RunByConfigId(840001, value.ItemId);
			}
		}
		if (!coopTaskConfigById.HasValue)
		{
			return;
		}
		value = coopTaskConfigById.Value;
		if (value.Condition2MapId == 0)
		{
			return;
		}
		value = coopTaskConfigById.Value;
		if (value.Condition2MarkId != 0)
		{
			MapConfig instance = MapConfig.Instance;
			value = coopTaskConfigById.Value;
			OneOf<MapMark, DynamicMapMark> value2 = instance.SearchMarkConfig(value.Condition2MarkId).Value;
			WorldMapViewOpenParams worldMapViewOpenParams = null;
			if (value2.IsT1)
			{
				WorldMapViewOpenParams worldMapViewOpenParams2 = new WorldMapViewOpenParams();
				MapMark asT = value2.AsT1;
				worldMapViewOpenParams2.MarkType = (EMarkType)asT.ObjectType;
				asT = value2.AsT1;
				worldMapViewOpenParams2.MarkId = asT.MarkId;
				worldMapViewOpenParams2.OpenFogId = 0;
				worldMapViewOpenParams = worldMapViewOpenParams2;
			}
			else
			{
				WorldMapViewOpenParams worldMapViewOpenParams3 = new WorldMapViewOpenParams();
				DynamicMapMark asT2 = value2.AsT2;
				worldMapViewOpenParams3.MarkType = (EMarkType)asT2.ObjectType;
				asT2 = value2.AsT2;
				worldMapViewOpenParams3.MarkId = asT2.MarkId;
				worldMapViewOpenParams3.OpenFogId = 0;
				worldMapViewOpenParams = worldMapViewOpenParams3;
			}
			WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, worldMapViewOpenParams);
		}
	}
}
