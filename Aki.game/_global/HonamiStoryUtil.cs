using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.NewWorld.Pawn.Component;
using UnrealEngine;

public class HonamiStoryUtil
{
	public static bool CheckEventDataInItemViewport(ULGUIPointerEventData eventData, UUIItem item, bool needOffset = false)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		FVector val = (needOffset ? GetOffsetVector(eventData.GetWorldPointInPlane()) : eventData.GetWorldPointInPlane());
		FVector uIWorldPosition = item.GetUIWorldPosition();
		float width = item.GetWidth();
		float height = item.GetHeight();
		float num = uIWorldPosition.X - width / 2f;
		float num2 = num + width;
		float num3 = uIWorldPosition.Z - height / 2f;
		float num4 = num3 + height;
		if (val.X < num || val.X > num2 || val.Z < num3 || val.Z > num4)
		{
			return false;
		}
		return true;
	}

	public static bool IsMobileView()
	{
		if (Info.Instance.IsMobileInputModel())
		{
			return !Info.Instance.IsInGamepad();
		}
		return false;
	}

	public static FVector GetOffsetVector(FVector origin)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		(int, int) dragOffset = HonamiStoryConfig.Instance.GetDragOffset();
		origin.X += dragOffset.Item1;
		origin.Z += dragOffset.Item2;
		return origin;
	}

	public static IHonamiStoryAvailablePosInfo FindFirstAvailablePosition(HashSet<int> emptyGridSet, HonamiStoryItemDataBase itemData, int backpackWidth, HashSet<int>? ignorePos = null)
	{
		return FindAvailablePosition(emptyGridSet, itemData, backpackWidth, needSort: true, ignorePos ?? new HashSet<int>());
	}

	public static IHonamiStoryAvailablePosInfo FindAvailablePosition(HashSet<int> emptyGridSet, HonamiStoryItemDataBase itemData, int backpackWidth, bool needSort, HashSet<int>? ignorePos = null)
	{
		List<int> list = new List<int>();
		if (needSort)
		{
			foreach (int item in emptyGridSet)
			{
				list.Add(item);
			}
			list.Sort((int a, int b) => a - b);
		}
		else
		{
			foreach (int item2 in emptyGridSet)
			{
				list.Add(item2);
			}
		}
		foreach (int item3 in list)
		{
			if (ignorePos != null && ignorePos.Contains(item3))
			{
				continue;
			}
			if (CheckGridPositionValid(item3, itemData.GetBaseGridWidth(isCross: false), backpackWidth))
			{
				List<int> gridFillPositionByPosition = itemData.GetGridFillPositionByPosition(item3, isCross: false);
				if (CheckEmptyGridContainPos(emptyGridSet, gridFillPositionByPosition, ignorePos))
				{
					return new HonamiStoryAvailablePosInfo
					{
						Position = item3,
						IsCross = false
					};
				}
			}
			if (CheckGridPositionValid(item3, itemData.GetBaseGridWidth(isCross: true), backpackWidth))
			{
				List<int> gridFillPositionByPosition2 = itemData.GetGridFillPositionByPosition(item3, isCross: true);
				if (CheckEmptyGridContainPos(emptyGridSet, gridFillPositionByPosition2, ignorePos))
				{
					return new HonamiStoryAvailablePosInfo
					{
						Position = item3,
						IsCross = true
					};
				}
			}
		}
		return new HonamiStoryAvailablePosInfo
		{
			Position = -1,
			IsCross = false
		};
	}

	public static bool CheckGridPositionValid(int position, int itemWidth, int backpackWidth)
	{
		if (position % backpackWidth + itemWidth > backpackWidth)
		{
			return false;
		}
		return true;
	}

	public static bool CheckEmptyGridContainPos(HashSet<int> emptyGridSet, List<int> positionList, HashSet<int>? ignorePos)
	{
		foreach (int position in positionList)
		{
			if (!emptyGridSet.Contains(position) || (ignorePos != null && ignorePos.Contains(position)))
			{
				return false;
			}
		}
		return true;
	}

	public static void RemoveEmptyGridPosition(HashSet<int> emptyGridSet, int[] positionList)
	{
		foreach (int item in positionList)
		{
			emptyGridSet.Remove(item);
		}
	}

	public static HonamiStoryBagUpdateInfo GetHonamiStoryItemSwapInfo(HonamiStoryItemDataBase itemData, int position)
	{
		HonamiStoryBagUpdateInfo val = HonamiStoryBagUpdateInfo.Create();
		val.ItemIncrId = itemData.GetIncId();
		val.Type = 1;
		val.OriHonamiStoryPosInfo = HonamiStoryPosInfo.Create();
		val.OriHonamiStoryPosInfo.Position = itemData.GetPosition();
		val.OriHonamiStoryPosInfo.IsCross = itemData.GetIsCross();
		val.HonamiStoryPosInfo = HonamiStoryPosInfo.Create();
		val.HonamiStoryPosInfo.Position = position;
		val.HonamiStoryPosInfo.IsCross = itemData.GetIsDragCross();
		itemData.SetOldCross(itemData.GetIsCross());
		return val;
	}

	public static HonamiStoryBagUpdateInfo GetHonamiStoryItemAddInfo(HonamiStoryItemDataBase itemData, int position)
	{
		HonamiStoryBagUpdateInfo val = HonamiStoryBagUpdateInfo.Create();
		val.ItemIncrId = itemData.GetIncId();
		val.Type = 0;
		val.HonamiStoryPosInfo = HonamiStoryPosInfo.Create();
		val.HonamiStoryPosInfo.Position = position;
		val.HonamiStoryPosInfo.IsCross = itemData.GetIsDragCross();
		itemData.SetOldCross(itemData.GetIsCross());
		return val;
	}

	public static HonamiStoryBagUpdateInfo GetHonamiStoryItemRemoveInfo(HonamiStoryItemDataBase itemData)
	{
		HonamiStoryBagUpdateInfo val = HonamiStoryBagUpdateInfo.Create();
		val.ItemIncrId = itemData.GetIncId();
		val.Type = 2;
		val.OriHonamiStoryPosInfo = HonamiStoryPosInfo.Create();
		val.OriHonamiStoryPosInfo.Position = itemData.GetPosition();
		val.OriHonamiStoryPosInfo.IsCross = itemData.GetIsCross();
		itemData.SetOldCross(itemData.GetIsCross());
		return val;
	}

	public static HonamiStoryItemDataBase[] GetHonamiStoryItemDataInRange(float range)
	{
		List<EntityHandle> list = new List<EntityHandle>();
		List<HonamiStoryItemDataBase> list2 = new List<HonamiStoryItemDataBase>();
		CreatureModel.Instance.GetEntitiesInRange(range, (EEntityTypeQuery)15, list);
		HashSet<CreatureDataComponent> hashSet = new HashSet<CreatureDataComponent>();
		foreach (EntityHandle item2 in list)
		{
			PawnInteractNewComponent pawnInteractNewComponent = ((Entity)item2.Entity).CheckGetComponent<PawnInteractNewComponent>();
			if (pawnInteractNewComponent != null && !pawnInteractNewComponent.GetClientCanInteraction() && HonamiStoryModel.Instance.PickedEntityId.Contains(((ObjectBase)item2.Entity).Id))
			{
				continue;
			}
			CreatureDataComponent component = ((Entity)item2.Entity).GetComponent<CreatureDataComponent>();
			if (!hashSet.Contains(component) && component != null && component.HonamiStoryItemInfo != null)
			{
				hashSet.Add(component);
				if (!HonamiStoryModel.Instance.CheckItemPlayerAlreadyPick(component.HonamiStoryItemInfo.IncrId))
				{
					HonamiStoryItemDataBase item = HonamiStoryModel.Instance.CreateHonamiStoryItemData(component.HonamiStoryItemInfo);
					list2.Add(item);
				}
			}
		}
		return list2.ToArray();
	}

	public static bool CheckIsPluginBoxItem(int itemId)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		HonamiStoryActivityData activityData = HonamiStoryModel.Instance.GetActivityData(needErrorLog: false);
		if (activityData == null)
		{
			return false;
		}
		foreach (HonamiStoryPluginBoxItem honamiStoryPluginBoxItem in HonamiStoryConfig.Instance.GetHonamiStoryPluginBoxItemList(activityData.Id))
		{
			HonamiStoryPluginBoxItem current = honamiStoryPluginBoxItem;
			if (current.Id == itemId)
			{
				return true;
			}
		}
		return false;
	}

	public static bool CheckActivityQuestFinished()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		foreach (HonamiStoryActivity item in HonamiStoryConfig.Instance.GetAllActivityConfig())
		{
			HonamiStoryActivity current = item;
			int mainQuestId = current.MainQuestId;
			if (!QuestNewModel.Instance.CheckQuestFinished(mainQuestId))
			{
				return false;
			}
		}
		return true;
	}

	public static bool CheckInActivityQuest()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		foreach (HonamiStoryActivity item in HonamiStoryConfig.Instance.GetAllActivityConfig())
		{
			HonamiStoryActivity current = item;
			int mainQuestId = current.MainQuestId;
			if ((int)QuestNewModel.Instance.GetQuestState(mainQuestId) == 2)
			{
				return true;
			}
		}
		return false;
	}

	public static bool CheckInHonamiStoryDungeon()
	{
		if (CheckInHonamiStoryMainDungeon())
		{
			return true;
		}
		return CheckInHonamiStoryAreaDungeon();
	}

	public static bool CheckInHonamiStoryAreaDungeon()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = GameModeModel.Instance?.InstanceDungeon;
		if (!val.HasValue)
		{
			return false;
		}
		InstanceDungeon value = val.Value;
		if (value.InstSubType != 39)
		{
			return false;
		}
		value = val.Value;
		int id = value.Id;
		foreach (HonamiStoryActivity item in HonamiStoryConfig.Instance.GetAllActivityConfig())
		{
			HonamiStoryActivity current = item;
			if (current.AreaInstId == id || current.TopTowerInstId == id)
			{
				return true;
			}
		}
		return false;
	}

	public static bool CheckInHonamiStoryTopTower()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = GameModeModel.Instance?.InstanceDungeon;
		if (!val.HasValue)
		{
			return false;
		}
		InstanceDungeon value = val.Value;
		if (value.InstSubType != 39)
		{
			return false;
		}
		value = val.Value;
		int id = value.Id;
		foreach (HonamiStoryActivity item in HonamiStoryConfig.Instance.GetAllActivityConfig())
		{
			HonamiStoryActivity current = item;
			if (current.TopTowerInstId == id)
			{
				return true;
			}
		}
		return false;
	}

	public static int GetMainLineInstId()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<HonamiStoryActivity> allActivityConfig = HonamiStoryConfig.Instance.GetAllActivityConfig();
		int result = 0;
		foreach (HonamiStoryActivity item in allActivityConfig)
		{
			HonamiStoryActivity current = item;
			foreach (KeyValuePair<int, int> item2 in current.MainLineInstIdUnlock())
			{
				FunctionModel instance = FunctionModel.Instance;
				if (instance != null && instance.IsOpen(item2.Key))
				{
					result = item2.Value;
					continue;
				}
				break;
			}
		}
		return result;
	}

	public static bool CheckInHonamiStoryMainDungeon()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = GameModeModel.Instance?.InstanceDungeon;
		if (!val.HasValue)
		{
			return false;
		}
		InstanceDungeon value = val.Value;
		int id = value.Id;
		foreach (HonamiStoryActivity item in HonamiStoryConfig.Instance.GetAllActivityConfig())
		{
			HonamiStoryActivity current = item;
			if (Array.IndexOf(current.MainLineInstId(), id) >= 0)
			{
				return true;
			}
		}
		return false;
	}

	public static bool CheckEnterOrExitHonamiStoryDungeon(int dungeonId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<HonamiStoryActivity> allActivityConfig = HonamiStoryConfig.Instance.GetAllActivityConfig();
		Nullable config = ConfigInstanceDungeonById.GetConfig(dungeonId, true);
		foreach (HonamiStoryActivity item in allActivityConfig)
		{
			HonamiStoryActivity current = item;
			if (Array.IndexOf(current.MainLineInstId(), dungeonId) >= 0)
			{
				return true;
			}
			if (config.HasValue)
			{
				InstanceDungeon value = config.Value;
				if (value.InstSubType == 39)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool CheckHonamiQuestOpen()
	{
		if (HonamiStoryModel.Instance.GetActivityData(needErrorLog: false) == null)
		{
			return false;
		}
		return CheckInHonamiStoryAreaDungeon();
	}

	public static int GetSteadyConsumeByCostGroup(int costGroup)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<HonamiSteadyConsume> configList = ConfigHonamiSteadyConsumeByCostGroup.GetConfigList(costGroup, true);
		if (configList != null)
		{
			int dangerLevel = HonamiStoryModel.Instance.DangerLevel;
			foreach (HonamiSteadyConsume item in configList)
			{
				HonamiSteadyConsume current = item;
				if (current.DangerLevel == dangerLevel)
				{
					return current.SteadyConsume;
				}
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("消耗组", costGroup);
			buffer[1] = ("当前危险等级", dangerLevel);
			instance.Warn((ELogModule)287, (ELogAuthor)94, "根据消耗组获取稳定值 未匹配到危险等级", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			Log.Instance.Warn((ELogModule)287, (ELogAuthor)94, "根据消耗组获取稳定值", new ReadOnlySpan<(string, object)>(("未配置的消耗组", (object)costGroup)));
		}
		return 0;
	}

	public static int GetDropQualityInMainQuest()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		int result = -1;
		foreach (HonamiStoryActivity item in HonamiStoryConfig.Instance.GetAllActivityConfig())
		{
			HonamiStoryActivity current = item;
			result = current.MainDropQuality;
		}
		return result;
	}

	public static bool CheckInMainQuest()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		int questId = 880000044;
		return (int)QuestNewModel.Instance.GetQuestState(questId) == 2;
	}

	public static string GetPriceNumFormat(int price)
	{
		string text = "";
		long num = 0L;
		if (price < 1000)
		{
			return $"{price}";
		}
		if (price >= 1000 && price < 1000000)
		{
			num = 1000L;
			text = "K";
		}
		else if (price >= 1000000 && price < 1000000000)
		{
			num = 1000000L;
			text = "M";
		}
		else if (price >= 1000000000 && price < 1000000000000L)
		{
			num = 1000000000L;
			text = "B";
		}
		else if (price > 1000000000000L)
		{
			num = 1000000000000L;
			text = "T";
		}
		return Math.Floor((double)price / (double)num * 10.0) / 10.0 + text;
	}

	public static bool CheckRolePowerValid(int roleA, int roleB)
	{
		if (roleA == 0 || roleB == 0)
		{
			return false;
		}
		if (roleA == roleB)
		{
			return true;
		}
		bool num = RoleModel.Instance?.IsMainRole(roleA) ?? false;
		bool flag = RoleModel.Instance?.IsMainRole(roleB) ?? false;
		return num & flag;
	}
}
