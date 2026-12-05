using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.RecallQuest.Model;

namespace CSharpScript.Game.Module.Map;

public static class MapHelper
{
	public static bool IsRecallContextMismatched(int markId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable configMark = MapConfig.Instance.GetConfigMark(markId);
		int num;
		if (!configMark.HasValue)
		{
			num = 0;
		}
		else
		{
			MapMark valueOrDefault = configMark.GetValueOrDefault();
			num = ((valueOrDefault.MarkFuncType == 1) ? 1 : 0);
		}
		bool flag = (byte)num != 0;
		return RecallQuestModel.Instance.IsInRecallInstance() != flag;
	}

	public static void CheckAndShowCrossMapTips(int markId, EMarkType markType, int? areaId, Vector worldPosition)
	{
		int markMapConfigId = MapModel.Instance.GetMarkMapConfigId(markId, markType);
		int instanceId = CreatureModel.Instance.GetInstanceId();
		if (MapUtil.IsDungeonDiffWorld(markMapConfigId, instanceId) != true)
		{
			return;
		}
		if (areaId.HasValue && areaId.Value > 0)
		{
			string levelOneAreaNameLocalTextId = GetLevelOneAreaNameLocalTextId(areaId.Value);
			if (!string.IsNullOrEmpty(levelOneAreaNameLocalTextId))
			{
				string areaLocalName = AreaConfig.Instance.GetAreaLocalName(levelOneAreaNameLocalTextId);
				ScrollingTipsController.Instance.ShowTipsByTextId("CrossMapMainTips", areaLocalName);
				return;
			}
		}
		string mapNameByInstanceId = MapUtil.GetMapNameByInstanceId(markMapConfigId, worldPosition);
		ScrollingTipsController.Instance.ShowTipsByTextId("CrossMapMainTips", mapNameByInstanceId);
	}

	public static string GetLevelOneAreaNameLocalTextId(int areaId)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		int levelOneAreaId = AreaConfig.Instance.GetLevelOneAreaId(areaId);
		int areaId2 = ((levelOneAreaId != 0) ? levelOneAreaId : areaId);
		Nullable areaInfo = AreaConfig.Instance.GetAreaInfo(areaId2);
		object obj;
		if (!areaInfo.HasValue)
		{
			obj = null;
		}
		else
		{
			Area valueOrDefault = areaInfo.GetValueOrDefault();
			obj = valueOrDefault.Title;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	public static (bool, int, int, string, string) GetDoubleRestAndMaxTimes(ConfigMarkItem markItem)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		MapMark value = markItem.MarkConfig.Value;
		if (value.RelativeSubType == 1)
		{
			ActivityDoubleRewardController instance = ActivityDoubleRewardController.Instance;
			int num = 1;
			List<int> list = new List<int>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<int> span = CollectionsMarshal.AsSpan(list);
			int index = 0;
			span[index] = 3;
			ActivityDoubleRewardData dungeonUpActivity = instance.GetDungeonUpActivity(list, isInstance: false);
			bool flag = dungeonUpActivity != null;
			int num2 = 0;
			int item = 0;
			if (dungeonUpActivity != null)
			{
				(string, int, int) numTxtAndParam = dungeonUpActivity.GetNumTxtAndParam();
				num2 = numTxtAndParam.Item2;
				item = numTxtAndParam.Item3;
			}
			if (flag)
			{
				return (flag, num2, item, (num2 > 0) ? "Reward_doubling_time" : "Reward_doubling_end", "Double_reward_tips_02");
			}
		}
		value = markItem.MarkConfig.Value;
		int relativeId = value.RelativeId;
		relativeId = ((relativeId != 0) ? relativeId : InstanceDungeonEntranceConfig.Instance.GetEntranceIdByMarkId(markItem.MarkConfigId));
		if (ActivityRegressModel.Instance.DungeonHasDoubleDropTimes(relativeId, EDungeonType.Boss) || ActivityRegressModel.Instance.LevelPlayHasDoubleDropTimes(relativeId, EDungeonType.Boss))
		{
			return ActivityRegressModel.Instance.GetDetectionDoubleDropTuple(EDungeonType.Boss);
		}
		if (ActivityRegressModel.Instance.DungeonHasDoubleDropTimes(relativeId, EDungeonType.Weekly) || ActivityRegressModel.Instance.LevelPlayHasDoubleDropTimes(relativeId, EDungeonType.Weekly))
		{
			return ActivityRegressModel.Instance.GetDetectionDoubleDropTuple(EDungeonType.Weekly);
		}
		return (false, 0, 0, "", "");
	}
}
