using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Coop;

public class CoopLevelData
{
	public int LevelId;

	public int Level;

	public int RoleId;

	public ECoopLevelStatus State;

	public bool IsHaveSubCondition;

	public int SubConditionId;

	public Dictionary<ECoopSubConditionType, CoopSubConditionDataBase> CoopSubConditionDataDict = new Dictionary<ECoopSubConditionType, CoopSubConditionDataBase>();

	public bool IsShowDoingNew
	{
		get
		{
			if (State != ECoopLevelStatus.Doing)
			{
				return false;
			}
			return !(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)33) as ServerStorageSet).Has(LevelId);
		}
	}

	public CoopLevelData(int id)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		LevelId = id;
		Nullable coopConfigById = CoopConfig.Instance.GetCoopConfigById(id);
		CoopRoleLevel value = coopConfigById.Value;
		Level = value.CoopLevel;
		value = coopConfigById.Value;
		RoleId = value.CoopRoleId;
		Nullable coopConfigById2 = CoopConfig.Instance.GetCoopConfigById(id);
		value = coopConfigById2.Value;
		SubConditionId = value.TaskGroupId;
		value = coopConfigById2.Value;
		IsHaveSubCondition = value.TaskGroupId != 0;
		if (IsHaveSubCondition)
		{
			Nullable coopTaskConfigById = CoopConfig.Instance.GetCoopTaskConfigById(SubConditionId);
			CoopTaskConfig value2 = coopTaskConfigById.Value;
			if (value2.CoopPreQuest != 0)
			{
				CoopPreTaskSubConditionData value3 = new CoopPreTaskSubConditionData(SubConditionId, ECoopSubConditionType.ECoopPreTaskSubConditionData);
				CoopSubConditionDataDict.Add(ECoopSubConditionType.ECoopPreTaskSubConditionData, value3);
			}
			value2 = coopTaskConfigById.Value;
			if (!string.IsNullOrEmpty(value2.TaskTitle2))
			{
				CoopProgressSubConditionData value4 = new CoopProgressSubConditionData(SubConditionId, ECoopSubConditionType.ECoopProgressSubConditionData);
				CoopSubConditionDataDict.Add(ECoopSubConditionType.ECoopProgressSubConditionData, value4);
			}
			value2 = coopTaskConfigById.Value;
			if (!string.IsNullOrEmpty(value2.TaskTitle3))
			{
				CoopMapTaskSubConditionData1 value5 = new CoopMapTaskSubConditionData1(SubConditionId, ECoopSubConditionType.ECoopMapTaskSubConditionData1);
				CoopSubConditionDataDict.Add(ECoopSubConditionType.ECoopMapTaskSubConditionData1, value5);
			}
			value2 = coopTaskConfigById.Value;
			if (!string.IsNullOrEmpty(value2.TaskTitle4))
			{
				CoopMapTaskSubConditionData2 value6 = new CoopMapTaskSubConditionData2(SubConditionId, ECoopSubConditionType.ECoopMapTaskSubConditionData2);
				CoopSubConditionDataDict.Add(ECoopSubConditionType.ECoopMapTaskSubConditionData2, value6);
			}
			value2 = coopTaskConfigById.Value;
			if (!string.IsNullOrEmpty(value2.TaskTitle5))
			{
				CoopTimeMapTaskSubConditionData value7 = new CoopTimeMapTaskSubConditionData(SubConditionId, ECoopSubConditionType.ECoopTimeMapTaskSubConditionData);
				CoopSubConditionDataDict.Add(ECoopSubConditionType.ECoopTimeMapTaskSubConditionData, value7);
			}
		}
	}

	public void UpdateSubConditionState(CoopTaskCompleteInfo data)
	{
		foreach (CoopSubConditionDataBase value in CoopSubConditionDataDict.Values)
		{
			value.RefreshData(data);
		}
	}

	public List<CoopSubConditionDataBase> GetSubConditionList()
	{
		return new List<CoopSubConditionDataBase>(CoopSubConditionDataDict.Values);
	}

	public bool IsAllSubConditionDone()
	{
		if (!IsHaveSubCondition)
		{
			return true;
		}
		foreach (CoopSubConditionDataBase value in CoopSubConditionDataDict.Values)
		{
			if (!value.IsTaskDone())
			{
				return false;
			}
		}
		return true;
	}
}
