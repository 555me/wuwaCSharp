using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.RoleUi;

public static class ActivityRegressHelper
{
	public static void RefreshItemGrid(SmallItemGrid itemGrid, ItemInfo itemInfo, int itemCount, (bool lockVisible, bool receivableVisible, bool receivedVisible) state)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		int id = itemInfo.Id;
		InventoryDefine.EItemDataType itemDataTypeByConfigId = InventoryConfig.Instance.GetItemDataTypeByConfigId(id);
		var (value, value2, value3) = state;
		switch (itemDataTypeByConfigId)
		{
		case InventoryDefine.EItemDataType.RoleItem:
		{
			RoleInfo value4 = RoleConfig.Instance.GetRoleConfig(id).Value;
			CharacterSmallItemGrid parameters3 = new CharacterSmallItemGrid
			{
				Data = itemInfo,
				ElementId = value4.ElementId,
				ItemConfigId = id,
				BottomText = itemCount.ToString(),
				QualityId = value4.QualityId,
				IsLockVisible = value,
				IsReceivableVisible = value2,
				IsReceivedVisible = value3,
				IsRedDotVisible = value2
			};
			itemGrid.Apply(parameters3);
			break;
		}
		case InventoryDefine.EItemDataType.PhantomItem:
		{
			PhantomSmallItemGrid parameters2 = new PhantomSmallItemGrid
			{
				Data = itemInfo,
				ItemConfigId = id,
				BottomText = itemCount.ToString(),
				IsLockVisible = value,
				IsReceivableVisible = value2,
				IsReceivedVisible = value3,
				IsRedDotVisible = value2
			};
			itemGrid.Apply(parameters2);
			break;
		}
		default:
		{
			PropSmallItemGrid parameters = new PropSmallItemGrid
			{
				Data = itemInfo,
				ItemConfigId = id,
				BottomText = itemCount.ToString(),
				IsLockVisible = value,
				IsReceivableVisible = value2,
				IsReceivedVisible = value3,
				IsRedDotVisible = value2
			};
			itemGrid.Apply(parameters);
			break;
		}
		}
	}

	public static void RefreshItemGridByData(SmallItemGrid itemGrid, IRegressRewardItemInfo data)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		Nullable itemInfo = data.ItemInfo;
		int itemCount = data.ItemCount;
		bool item = data.RewardState == ERegressRewardState.UnReach;
		bool item2 = data.RewardState == ERegressRewardState.Reached;
		bool item3 = data.RewardState == ERegressRewardState.Claim;
		RefreshItemGrid(itemGrid, itemInfo.Value, itemCount, (lockVisible: item, receivableVisible: item2, receivedVisible: item3));
	}

	public static void ReportRecallLog1023(EReportLogEventType eventType)
	{
		ReportLog("1023", eventType);
	}

	public static void ReportRecallLog1024(EReportLogEventType eventType, int questId = 0)
	{
		ReportLog("1024", eventType, questId);
	}

	private static void ReportLog(string eventId, EReportLogEventType eventType, int questId = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected I4, but got Unknown
		ActivityRegressData activityData = ActivityRegressModel.Instance.ActivityData;
		ActivityRecallLogData logData = new ActivityRecallLogData
		{
			event_id = eventId,
			i_activity_id = activityData.Id,
			i_activity_type = (int)activityData.Type,
			i_time_left = (int)activityData.GetActivityOpenTimeLeft(),
			i_type = (int)eventType,
			i_quest_id = questId,
			i_grade_id = (int)ActivityRegressModel.Instance.Grade
		};
		LogReportController.Instance.LogReport(logData);
	}

	public static void ReportRecallLog1023New(EReportLogEventNewType eventType)
	{
		ReportLogNew("1023", eventType);
	}

	public static void ReportRecallLog1024New(EReportLogEventNewType eventType, int questId = 0, int doubleDropType = 0)
	{
		ReportLogNew("1024", eventType, questId, doubleDropType);
	}

	private static void ReportLogNew(string eventId, EReportLogEventNewType eventType, int questId = 0, int doubleDropType = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected I4, but got Unknown
		ActivityRegressData activityData = ActivityRegressModel.Instance.ActivityData;
		ActivityRecallLogData logData = new ActivityRecallLogData
		{
			event_id = eventId,
			i_activity_id = activityData.Id,
			i_activity_type = (int)activityData.Type,
			i_time_left = (int)activityData.GetActivityOpenTimeLeft(),
			i_type = (int)eventType,
			i_quest_id = questId,
			i_grade_id = (int)ActivityRegressModel.Instance.Grade,
			i_id = doubleDropType
		};
		LogReportController.Instance.LogReport(logData);
	}

	public static void ReportRegressLog1060()
	{
		ReportRegressLog("1060");
	}

	public static void ReportRegressLog1061(int questionnaireId)
	{
		ReportRegressLog("1061", questionnaireId);
	}

	private static void ReportRegressLog(string eventId, int questionnaireId = 0)
	{
		ActivityRegressLogData logData = new ActivityRegressLogData
		{
			event_id = eventId,
			i_activity_id = ActivityRegressModel.Instance.ActivityId,
			i_grade_id = (int)ActivityRegressModel.Instance.Grade,
			i_question_id = questionnaireId
		};
		LogReportController.Instance.LogReport(logData);
	}

	public static Nullable GetMinExploreAreaInfo()
	{
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, bool> allUnlockedAreas = MapModel.Instance.GetAllUnlockedAreas();
		if (allUnlockedAreas == null || allUnlockedAreas.Count <= 0)
		{
			return null;
		}
		List<ExploreAreaData> list = new List<ExploreAreaData>();
		foreach (KeyValuePair<int, bool> item in allUnlockedAreas)
		{
			int key = item.Key;
			ExploreAreaData exploreAreaData = ExploreProgressModel.Instance.GetExploreAreaData(key);
			if (exploreAreaData != null)
			{
				list.Add(exploreAreaData);
			}
		}
		list.Sort((ExploreAreaData openAreaDataA, ExploreAreaData openAreaDataB) => openAreaDataA.GetProgress().CompareTo(openAreaDataB.GetProgress()));
		if (list.Count <= 0)
		{
			return null;
		}
		Nullable result = null;
		foreach (ExploreAreaData item2 in list)
		{
			int areaId = item2.AreaId;
			Nullable areaInfo = AreaConfig.Instance.GetAreaInfo(areaId);
			if (!areaInfo.HasValue)
			{
				continue;
			}
			Area value = areaInfo.Value;
			if (value.DeliveryMarkId != 0)
			{
				value = areaInfo.Value;
				int deliveryMarkId = value.DeliveryMarkId;
				MapMark value2 = MapConfig.Instance.GetConfigMark(deliveryMarkId).Value;
				if (MapModel.Instance.CheckFogUnlocked(value2.FogHide))
				{
					result = areaInfo;
					return result;
				}
			}
		}
		return result;
	}
}
