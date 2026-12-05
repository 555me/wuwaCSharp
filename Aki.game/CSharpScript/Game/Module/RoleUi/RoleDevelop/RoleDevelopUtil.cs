using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.RoleUi.RoleDevelop.Data;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop;

public class RoleDevelopUtil
{
	public static bool IsHotRoleDevelopValid(int roleProspectId)
	{
		if (!IsHotRole(roleProspectId))
		{
			return false;
		}
		int typeId = RoleDevConfig.Instance.GetRoleDevProsListConfig(roleProspectId).TypeId;
		if (typeId == 1 && !IsRoleInProspectTime(roleProspectId))
		{
			return false;
		}
		if (typeId == 0 || typeId == 4)
		{
			return false;
		}
		return true;
	}

	public static Nullable GetCultivateProject(int roleId)
	{
		int? cultivateProjectId = GetCultivateProjectId(roleId);
		if (!cultivateProjectId.HasValue)
		{
			return null;
		}
		return RoleDevConfig.Instance.GetCultivateProjectConfig(cultivateProjectId.Value);
	}

	public static int? GetCultivateProjectId(int roleId)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleDevProjectConfig = RoleDevConfig.Instance.GetRoleDevProjectConfig(roleId);
		int currentProjectNum = GetCurrentProjectNum();
		RoleDevProject value = roleDevProjectConfig.Value;
		int[] projectGroupArray = value.GetProjectGroupArray();
		if (projectGroupArray.Length <= currentProjectNum)
		{
			return null;
		}
		return projectGroupArray[currentProjectNum];
	}

	public static int GetCurrentProjectNum()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		int originWorldLevel = WorldLevelModel.Instance.OriginWorldLevel;
		if (originWorldLevel == 0)
		{
			return 0;
		}
		IReadOnlyList<RoleDevLevelLimit> levelLimitConfigList = RoleDevConfig.Instance.GetLevelLimitConfigList();
		if (levelLimitConfigList == null)
		{
			return 0;
		}
		foreach (RoleDevLevelLimit item in levelLimitConfigList)
		{
			RoleDevLevelLimit current = item;
			IntPair[] array = current.PlayerLevel();
			if (originWorldLevel >= array[0].Item1 && originWorldLevel <= array[0].Item2)
			{
				return current.ProjectNum;
			}
		}
		return 0;
	}

	public static bool CheckIsAllNeedItemsEnough(List<RoleDevelopNeedItem> needItems)
	{
		foreach (RoleDevelopNeedItem needItem in needItems)
		{
			if (IsUnknownItem(needItem.ItemId))
			{
				return false;
			}
			if (InventoryModel.Instance.GetItemCountByConfigId(needItem.ItemId) < needItem.Count)
			{
				return false;
			}
		}
		return true;
	}

	public static bool IsUnknownItem(int itemId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		RoleDevCulProjectConfig value = RoleDevConfig.Instance.GetRoleDevStaticConfig().Value;
		return itemId == value.UnknownItemId;
	}

	public static bool CheckIsAllNeedItemsEnoughOrCanBeFilled(List<RoleDevelopNeedItem> needItems)
	{
		if (CheckIsItemsHaveUnknownMaterial(needItems))
		{
			return false;
		}
		foreach (RoleDevelopItemGroup item in BuildGroupItemDataByNeedItems(needItems))
		{
			if (RoleDevelopModel.Instance.GetItemGroupRequirementState(item) == EItemRequirementState.NotSatisfied)
			{
				return false;
			}
		}
		return true;
	}

	public static bool CheckIsItemsHaveUnknownMaterial(List<RoleDevelopNeedItem> items)
	{
		foreach (RoleDevelopNeedItem item in items)
		{
			if (IsUnknownItem(item.ItemId))
			{
				return true;
			}
		}
		return false;
	}

	public static List<RoleDevelopNeedItem> SortItemsByQuality(List<RoleDevelopNeedItem> items)
	{
		items.Sort((RoleDevelopNeedItem a, RoleDevelopNeedItem b) =>
		{
			bool flag = IsUnknownItem(a.ItemId);
			bool flag2 = IsUnknownItem(b.ItemId);
			if (flag != flag2)
			{
				if (!flag)
				{
					return 1;
				}
				return -1;
			}
			ItemConfig? itemConfigData = InventoryConfig.Instance.GetItemConfigData(a.ItemId);
			ItemConfig itemConfigData2 = InventoryConfig.Instance.GetItemConfigData(b.ItemId);
			int num = itemConfigData?.QualityId ?? 0;
			int num2 = itemConfigData2?.QualityId ?? 0;
			return num - num2;
		});
		return items;
	}

	public static List<RoleDevelopNeedItem> CalcUpgradeNeedItems(int totalExp, List<RoleDevelopNeedItem> sortedExpItems, Func<int, int> getItemExp)
	{
		if (totalExp <= 0 || sortedExpItems.Count == 0)
		{
			return new List<RoleDevelopNeedItem>();
		}
		List<RoleDevelopNeedItem> list = new List<RoleDevelopNeedItem>();
		int num = totalExp;
		foreach (RoleDevelopNeedItem sortedExpItem in sortedExpItems)
		{
			int num2 = getItemExp(sortedExpItem.ItemId);
			int num3 = Math.Min((int)Math.Ceiling((double)num / (double)num2), sortedExpItem.Count);
			if (num3 > 0)
			{
				list.Add(new RoleDevelopNeedItem
				{
					ItemId = sortedExpItem.ItemId,
					Count = num3
				});
			}
			num -= num3 * num2;
		}
		if (num > 0)
		{
			RoleDevelopNeedItem roleDevelopNeedItem = sortedExpItems[sortedExpItems.Count - 1];
			int num4 = getItemExp(roleDevelopNeedItem.ItemId);
			int num5 = (int)Math.Ceiling((double)num / (double)num4);
			if (num5 > 0)
			{
				RoleDevelopNeedItem roleDevelopNeedItem2 = null;
				foreach (RoleDevelopNeedItem item in list)
				{
					if (item.ItemId == roleDevelopNeedItem.ItemId)
					{
						roleDevelopNeedItem2 = item;
						break;
					}
				}
				if (roleDevelopNeedItem2 != null)
				{
					roleDevelopNeedItem2.Count += num5;
				}
				else
				{
					list.Add(new RoleDevelopNeedItem
					{
						ItemId = roleDevelopNeedItem.ItemId,
						Count = num5
					});
				}
			}
		}
		return list;
	}

	public static List<RoleDevelopItemGroup> BuildGroupItemDataByNeedItems(List<RoleDevelopNeedItem> needItems, bool useSubGroup = false, bool sortByType = true, bool excludeSatisfied = false)
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, RoleDevelopItemGroup> dictionary = new Dictionary<string, RoleDevelopItemGroup>();
		foreach (RoleDevelopNeedItem needItem in needItems)
		{
			if (IsUnknownItem(needItem.ItemId))
			{
				if (needItem.Type.HasValue)
				{
					EItemMaterialType value = needItem.Type.Value;
					string groupKey = $"{(int)value}";
					AddItemToGroup(dictionary, groupKey, value, needItem);
				}
				continue;
			}
			Nullable itemJumpGroupConfig = RoleDevConfig.Instance.GetItemJumpGroupConfig(needItem.ItemId);
			if (itemJumpGroupConfig.HasValue)
			{
				RoleDevItemJumpGroup value2;
				int num;
				if (!needItem.Type.HasValue)
				{
					value2 = itemJumpGroupConfig.Value;
					num = value2.ItemType;
				}
				else
				{
					num = (int)needItem.Type.Value;
				}
				int num2 = num;
				string text;
				if (!useSubGroup)
				{
					text = $"{num2}";
				}
				else
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
					defaultInterpolatedStringHandler.AppendFormatted(num2);
					defaultInterpolatedStringHandler.AppendLiteral("_");
					value2 = itemJumpGroupConfig.Value;
					defaultInterpolatedStringHandler.AppendFormatted(value2.SubGroup);
					text = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				string groupKey2 = text;
				AddItemToGroup(dictionary, groupKey2, (EItemMaterialType)num2, needItem);
			}
		}
		if (excludeSatisfied)
		{
			InventoryModel instance = InventoryModel.Instance;
			List<string> list = new List<string>();
			foreach (KeyValuePair<string, RoleDevelopItemGroup> item in dictionary)
			{
				RoleDevelopItemGroup value3 = item.Value;
				bool flag = false;
				foreach (RoleDevelopNeedItem item2 in value3.Items)
				{
					if (IsUnknownItem(item2.ItemId) || instance.GetItemCountByConfigId(item2.ItemId) < item2.Count)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					list.Add(item.Key);
				}
			}
			foreach (string item3 in list)
			{
				dictionary.Remove(item3);
			}
		}
		List<RoleDevelopItemGroup> list2 = new List<RoleDevelopItemGroup>(dictionary.Values);
		if (sortByType)
		{
			list2.Sort((RoleDevelopItemGroup a, RoleDevelopItemGroup b) => a.Type - b.Type);
		}
		return list2;
	}

	private static void AddItemToGroup(Dictionary<string, RoleDevelopItemGroup> groupMap, string groupKey, EItemMaterialType itemType, RoleDevelopNeedItem item)
	{
		if (!groupMap.TryGetValue(groupKey, out RoleDevelopItemGroup value))
		{
			value = (groupMap[groupKey] = new RoleDevelopItemGroup
			{
				Type = itemType,
				Items = new List<RoleDevelopNeedItem>()
			});
		}
		RoleDevelopNeedItem roleDevelopNeedItem = null;
		foreach (RoleDevelopNeedItem item2 in value.Items)
		{
			if (item2.ItemId == item.ItemId)
			{
				roleDevelopNeedItem = item2;
				break;
			}
		}
		if (roleDevelopNeedItem != null)
		{
			roleDevelopNeedItem.Count += item.Count;
		}
		else
		{
			value.Items.Add(item);
		}
	}

	public static bool IsHotRole(int roleId)
	{
		return RoleDevConfig.Instance.HasRoleDevProsListConfig(roleId);
	}

	public static bool IsRoleInProspectTime(int roleId)
	{
		if (!IsHotRole(roleId))
		{
			return false;
		}
		IRoleDevProsConfig? roleDevProsListConfig = RoleDevConfig.Instance.GetRoleDevProsListConfig(roleId);
		long prospectBeginTime = roleDevProsListConfig.ProspectBeginTime;
		long prospectEndTime = roleDevProsListConfig.ProspectEndTime;
		if (prospectBeginTime == 0L || prospectEndTime == 0L || prospectEndTime < prospectBeginTime)
		{
			return false;
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		if (serverTime >= (double)prospectBeginTime)
		{
			return serverTime <= (double)prospectEndTime;
		}
		return false;
	}

	public static bool IsProspectRole(int roleId)
	{
		if (!IsHotRole(roleId))
		{
			return false;
		}
		return RoleDevConfig.Instance.GetRoleDevProsListConfig(roleId).TypeId == 1;
	}

	public static bool IsProspectRoleValid(int roleId)
	{
		if (!IsHotRole(roleId))
		{
			return false;
		}
		if (RoleDevConfig.Instance.GetRoleDevProsListConfig(roleId).TypeId == 1)
		{
			return IsRoleInProspectTime(roleId);
		}
		return false;
	}

	public static bool IsAnyProspectRole(int roleId)
	{
		if (!IsHotRole(roleId))
		{
			return false;
		}
		return RoleDevConfig.Instance.GetRoleDevProsListConfig(roleId).TypeId switch
		{
			2 => IsRoleInProspectTime(roleId), 
			1 => true, 
			_ => false, 
		};
	}

	public static bool IsCurrentVersionProspectRole(int roleId)
	{
		if (!IsHotRole(roleId))
		{
			return false;
		}
		return RoleDevConfig.Instance.GetRoleDevProsListConfig(roleId).TypeId == 2;
	}

	public static bool IsCurrentVersionProspectRoleInProspect(int roleId)
	{
		if (!IsHotRole(roleId))
		{
			return false;
		}
		if (RoleDevConfig.Instance.GetRoleDevProsListConfig(roleId).TypeId == 2)
		{
			return IsRoleInProspectTime(roleId);
		}
		return false;
	}

	public static bool IsCurrentVersionProspectRoleGachaValid(int roleId)
	{
		if (!IsHotRole(roleId))
		{
			return false;
		}
		if (RoleDevConfig.Instance.GetRoleDevProsListConfig(roleId).TypeId == 2)
		{
			return GetHotRoleGachaId(roleId, checkValid: true).HasValue;
		}
		return false;
	}

	public static bool IsCurrentVersionProspectRoleValid(int roleId)
	{
		if (!IsCurrentVersionProspectRoleInProspect(roleId))
		{
			return IsCurrentVersionProspectRoleGachaValid(roleId);
		}
		return true;
	}

	public static bool IsReturningRole(int roleId)
	{
		if (!IsHotRole(roleId))
		{
			return false;
		}
		return RoleDevConfig.Instance.GetRoleDevProsListConfig(roleId).TypeId == 3;
	}

	public static bool IsReturningRoleInProspect(int roleId)
	{
		if (!IsHotRole(roleId))
		{
			return false;
		}
		if (RoleDevConfig.Instance.GetRoleDevProsListConfig(roleId).TypeId == 3)
		{
			return IsRoleInProspectTime(roleId);
		}
		return false;
	}

	public static bool IsReturningRoleGachaValid(int roleId)
	{
		if (!IsHotRole(roleId))
		{
			return false;
		}
		if (RoleDevConfig.Instance.GetRoleDevProsListConfig(roleId).TypeId == 3)
		{
			return GetHotRoleGachaId(roleId, checkValid: true).HasValue;
		}
		return false;
	}

	public static bool IsReturningRoleValid(int roleId)
	{
		if (!IsReturningRoleInProspect(roleId))
		{
			return IsReturningRoleGachaValid(roleId);
		}
		return true;
	}

	public static int? GetHotRoleGachaId(int id, bool checkValid = false)
	{
		if (!IsHotRole(id))
		{
			return null;
		}
		int gachaId = RoleDevConfig.Instance.GetRoleDevProsListConfig(id).GachaId;
		if (checkValid && !IsGachaValid(gachaId))
		{
			return null;
		}
		return gachaId;
	}

	public static List<int> GetHotRoleSpecialGachaIds(int id, bool checkValid = false)
	{
		List<int> list = new List<int>();
		if (!IsHotRole(id))
		{
			return list;
		}
		foreach (IRoleDevProsSpecialGachaConfig item in RoleDevConfig.Instance.GetRoleDevProsListConfig(id).SpecialGachaId)
		{
			if (!checkValid || IsGachaValid(item.GachaId))
			{
				list.Add(item.GachaId);
			}
		}
		return list;
	}

	public static List<int> GetHotRoleGachaIds(int id, bool checkValid = false)
	{
		List<int> list = new List<int>();
		int? hotRoleGachaId = GetHotRoleGachaId(id, checkValid);
		if (hotRoleGachaId.HasValue)
		{
			list.Add(hotRoleGachaId.Value);
		}
		List<int> hotRoleSpecialGachaIds = GetHotRoleSpecialGachaIds(id, checkValid);
		list.AddRange(hotRoleSpecialGachaIds);
		return list;
	}

	public static bool IsGachaValid(int gachaId)
	{
		return GachaModel.Instance.CheckGachaValidByGachaId(gachaId);
	}

	public static List<int> GetHotWeaponGachaIds(int id, bool checkValid = false)
	{
		if (!IsHotRole(id))
		{
			return new List<int>();
		}
		if (RoleDevConfig.Instance.GetRoleDevProsListConfig(id).TypeId != 4)
		{
			return new List<int>();
		}
		return GetHotRoleGachaIds(id, checkValid);
	}

	public static void OpenWeaponReplaceView(int roleId, int weaponIncId)
	{
		RoleViewViewModel roleViewViewModel = new RoleViewViewModel(roleId, !UiSceneManager.Instance.HasRoleSystemRoleActor());
		roleViewViewModel.WeaponIncId = weaponIncId;
		roleViewViewModel.NeedShowOnViewPlayingStartSequence = true;
		roleViewViewModel.NeedHideOnViewPlayingCloseSequence = true;
		roleViewViewModel.FadeInCurveId = ERoleFadeCurveDefine.RoleFadeInCurve;
		roleViewViewModel.FadeOutCurveId = ERoleFadeCurveDefine.RoleFadeOutCurve;
		RoleStatePlayContext roleStatePlayContext = new RoleStatePlayContext();
		roleStatePlayContext.RoleState = EPerformanceRoleState.Weapon;
		roleStatePlayContext.ReLoop = true;
		roleViewViewModel.RoleStatePlayContextOnShow = roleStatePlayContext;
		RoleStatePlayContext roleStatePlayContext2 = new RoleStatePlayContext();
		roleStatePlayContext2.RoleState = EPerformanceRoleState.Attribute;
		roleViewViewModel.RoleStatePlayContextOnHide = roleStatePlayContext2;
		RoleController.Instance.OpenRoleViewByViewModel(EUiViewName.WeaponReplaceView, roleViewViewModel);
	}

	public static int GetDefaultRecommendPlanId(int roleId)
	{
		List<VisionFetterRecommendInfo> roleFetterRecommendInfo = VisionRecommendModel.Instance.GetRoleFetterRecommendInfo(roleId);
		if (roleFetterRecommendInfo == null)
		{
			return 0;
		}
		SortVisionFetterRecommendInfo(roleFetterRecommendInfo);
		return roleFetterRecommendInfo[0].GetPlanId();
	}

	public static List<int> GetDefaultRecommendFetterGroupIdList(int roleId)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		List<VisionFetterRecommendInfo> roleFetterRecommendInfo = VisionRecommendModel.Instance.GetRoleFetterRecommendInfo(roleId);
		if (roleFetterRecommendInfo == null || roleFetterRecommendInfo.Count == 0)
		{
			return list;
		}
		SortVisionFetterRecommendInfo(roleFetterRecommendInfo);
		VisionFetterRecommendInfo visionFetterRecommendInfo = roleFetterRecommendInfo[0];
		int recommendFetterGroupId = visionFetterRecommendInfo.GetRecommendFetterGroupId();
		EFetterGroupType fetterType = visionFetterRecommendInfo.GetFetterType();
		RoleDevCulProjectConfig value = RoleDevConfig.Instance.GetRoleDevStaticConfig().Value;
		if (NoLinq.Contains<int>(value.GetPhantomSpecialGroupListBytes(), recommendFetterGroupId))
		{
			foreach (IVisionFetterCount fetterCount in visionFetterRecommendInfo.GetFetterCountList())
			{
				list.Add(fetterCount.GroupId);
			}
			return list;
		}
		if (!(RoleDevConfig.Instance?.GetPhantomJumpGroupConfig(recommendFetterGroupId)).HasValue)
		{
			return list;
		}
		list.Add(recommendFetterGroupId);
		if (fetterType == EFetterGroupType.Special)
		{
			int specialFetterSubGroupId = visionFetterRecommendInfo.GetSpecialFetterSubGroupId();
			if (specialFetterSubGroupId > 0 && (RoleDevConfig.Instance?.GetPhantomJumpGroupConfig(specialFetterSubGroupId)).HasValue)
			{
				list.Add(specialFetterSubGroupId);
			}
		}
		return list;
	}

	public static List<VisionFetterRecommendInfo> SortVisionFetterRecommendInfo(List<VisionFetterRecommendInfo> recommendInfo)
	{
		recommendInfo.Sort((VisionFetterRecommendInfo a, VisionFetterRecommendInfo b) => b.GetUsage() - a.GetUsage());
		return recommendInfo;
	}

	public static List<RoleDevelopPhantomSuitData> CreatePhantomSuitDataList(int id, List<VisionFetterRecommendInfo> recommendInfo, int recommendPlanId, int? recommendFirstVisionMonsterId = null)
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		List<RoleDevelopPhantomSuitData> list = new List<RoleDevelopPhantomSuitData>();
		if (recommendInfo == null || recommendInfo.Count == 0)
		{
			return list;
		}
		VisionFetterRecommendInfo visionFetterRecommendInfo = null;
		foreach (VisionFetterRecommendInfo item in recommendInfo)
		{
			if (item.GetPlanId() == recommendPlanId)
			{
				visionFetterRecommendInfo = item;
				break;
			}
		}
		if (visionFetterRecommendInfo == null)
		{
			foreach (VisionFetterRecommendInfo item2 in recommendInfo)
			{
				if (item2.GetRecommendFetterGroupId() == recommendPlanId)
				{
					visionFetterRecommendInfo = item2;
					break;
				}
			}
		}
		if (visionFetterRecommendInfo == null)
		{
			return list;
		}
		int recommendFetterGroupId = visionFetterRecommendInfo.GetRecommendFetterGroupId();
		EFetterGroupType fetterType = visionFetterRecommendInfo.GetFetterType();
		RoleDevCulProjectConfig value = RoleDevConfig.Instance.GetRoleDevStaticConfig().Value;
		if (NoLinq.Contains<int>(value.GetPhantomSpecialGroupListBytes(), recommendFetterGroupId))
		{
			foreach (IVisionFetterCount fetterCount in visionFetterRecommendInfo.GetFetterCountList())
			{
				list.Add(new RoleDevelopPhantomSuitData
				{
					DevelopRoleId = id,
					FetterGroupId = fetterCount.GroupId,
					VisionFetterRecommendInfo = visionFetterRecommendInfo,
					FirstVisionMonsterId = recommendFirstVisionMonsterId
				});
			}
			return list;
		}
		if (!(RoleDevConfig.Instance?.GetPhantomJumpGroupConfig(recommendFetterGroupId)).HasValue)
		{
			return list;
		}
		list.Add(new RoleDevelopPhantomSuitData
		{
			DevelopRoleId = id,
			FetterGroupId = recommendFetterGroupId,
			VisionFetterRecommendInfo = visionFetterRecommendInfo,
			FirstVisionMonsterId = recommendFirstVisionMonsterId
		});
		if (fetterType == EFetterGroupType.Special)
		{
			int specialFetterSubGroupId = visionFetterRecommendInfo.GetSpecialFetterSubGroupId();
			if (specialFetterSubGroupId > 0 && (RoleDevConfig.Instance?.GetPhantomJumpGroupConfig(specialFetterSubGroupId)).HasValue)
			{
				list.Add(new RoleDevelopPhantomSuitData
				{
					DevelopRoleId = id,
					FetterGroupId = specialFetterSubGroupId,
					VisionFetterRecommendInfo = visionFetterRecommendInfo,
					FirstVisionMonsterId = recommendFirstVisionMonsterId
				});
			}
		}
		return list;
	}

	public static RoleDevelopPhantomVisionSuitItemData CreateFetterGroupVisionSuitItem(int fetterGroupId, int roleId, int firstVisionMonsterId)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		PhantomItem val = PhantomBattleConfig.Instance.GetPhantomItemByMonsterId(firstVisionMonsterId)[0];
		return new RoleDevelopPhantomVisionSuitItemData
		{
			Name = val.MonsterName,
			ButtonName = "RoleProject_Button02",
			ItemType = EPhantomSuitItemType.Phantom,
			TypeIcon = "",
			MonsterDataList = new List<PhantomMonsterItemData>
			{
				new PhantomMonsterItemData
				{
					MonsterId = val.MonsterId,
					QualityId = 0,
					RoleId = roleId
				}
			},
			DungeonId = 0,
			FetterGroupId = fetterGroupId,
			RoleId = roleId,
			LogRoleId = roleId,
			LogMainPage = ERoleDevelopCategoryType.Phantom,
			LogSubPage = ERoleDevelopLogSubPage.PhantomDevelopFirstVision
		};
	}

	public static RoleDevelopPhantomVisionSuitItemData CreateDungeonVisionSuitItem(int dungeonId, int roleId)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if (dungeonId == 0)
		{
			return null;
		}
		SilentAreaDetectionRecord silentAreaDetectionRecord = AdventureGuideModel.Instance?.GetSilentAreaDetectData(dungeonId);
		if (silentAreaDetectionRecord == null || silentAreaDetectionRecord.IsLock)
		{
			return null;
		}
		SilentAreaDetection conf = silentAreaDetectionRecord.Conf;
		bool flag = conf.Secondary == 63 || conf.Secondary == 64;
		return new RoleDevelopPhantomVisionSuitItemData
		{
			Name = (conf.Name ?? ""),
			ButtonName = "RoleProject_Button03",
			ItemType = EPhantomSuitItemType.Dungeon,
			TypeIcon = conf.BigIcon,
			MonsterDataList = new List<PhantomMonsterItemData>(),
			RewardDataList = GetDungeonDropRewards(conf),
			DungeonId = dungeonId,
			FetterGroupId = 0,
			RoleId = 0,
			LogRoleId = roleId,
			LogMainPage = ERoleDevelopCategoryType.Phantom,
			LogSubPage = (flag ? ERoleDevelopLogSubPage.PhantomDevelopNightMare : ERoleDevelopLogSubPage.PhantomDevelopVision)
		};
	}

	private static List<DropRewardItemData> GetDungeonDropRewards(SilentAreaDetection conf)
	{
		List<DropRewardItemData> list = new List<DropRewardItemData>();
		if (conf.ShowRewardMapLength != 0)
		{
			Dictionary<int, int> dictionary = ((conf.Secondary == 63 || conf.Secondary == 64) ? AdventureGuideConfig.Instance.GetNightMareShowReward(conf.ShowRewardMapCalabash()) : AdventureGuideConfig.Instance.GetShowReward(conf.ShowRewardMap()));
			if (dictionary != null)
			{
				foreach (KeyValuePair<int, int> item in dictionary)
				{
					int key = item.Key;
					int value = item.Value;
					list.Add(new DropRewardItemData
					{
						ItemId = key,
						Count = value,
						HaveFinish = false
					});
				}
			}
		}
		return list;
	}

	public static Dictionary<EItemMaterialType, int> ConvertSkillItemJumpTypes(List<IntArray> skillItemJumpTypes)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<EItemMaterialType, int> dictionary = new Dictionary<EItemMaterialType, int>();
		foreach (IntArray skillItemJumpType in skillItemJumpTypes)
		{
			IntArray current = skillItemJumpType;
			if (current.ArrayIntLength >= 2)
			{
				EItemMaterialType key = (EItemMaterialType)current.GetArrayIntArray()[0];
				int value = current.GetArrayIntArray()[1];
				dictionary[key] = value;
			}
		}
		return dictionary;
	}

	public static bool HandleItemJump(int roleId, RoleDevelopItemGroup groupItem)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<EItemMaterialType, int> dictionary;
		if (IsProspectRole(roleId))
		{
			dictionary = new Dictionary<EItemMaterialType, int>();
		}
		else
		{
			RoleDevProject value = RoleDevConfig.Instance.GetRoleDevProjectConfig(roleId).Value;
			dictionary = ConvertSkillItemJumpTypes(new List<IntArray>(value.SkillItemJumpType()));
		}
		foreach (RoleDevelopNeedItem item in groupItem.Items)
		{
			if (IsUnknownItem(item.ItemId))
			{
				continue;
			}
			Nullable itemJumpGroupConfig = RoleDevConfig.Instance.GetItemJumpGroupConfig(item.ItemId);
			if (itemJumpGroupConfig.HasValue)
			{
				bool flag = false;
				RoleDevItemJumpGroup value2 = itemJumpGroupConfig.Value;
				int itemType = value2.ItemType;
				value2 = itemJumpGroupConfig.Value;
				int detectionType = value2.DetectionType;
				EItemMaterialType key = (EItemMaterialType)itemType;
				int priorityIndex = (dictionary.ContainsKey(key) ? dictionary[key] : 0);
				switch (detectionType)
				{
				case 1:
					value2 = itemJumpGroupConfig.Value;
					flag = HandleDungeonDetectionJump(new List<int>(value2.DetectionID()), priorityIndex);
					break;
				case 2:
					value2 = itemJumpGroupConfig.Value;
					flag = HandleSilentDetectionJump(new List<int>(value2.DetectionID()), priorityIndex);
					break;
				default:
					value2 = itemJumpGroupConfig.Value;
					flag = HandlePathJump(new List<int>(value2.JumpGroup()), item.ItemId);
					break;
				}
				if (flag)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool HandlePathJump(List<int> ids, int itemId)
	{
		foreach (int id in ids)
		{
			if (CheckAccessPathUnlocked(id))
			{
				SkipTaskManager.RunByConfigId(id, itemId);
				return true;
			}
		}
		return false;
	}

	public static bool CheckAccessPathUnlocked(int accessPathId)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = SkipInterfaceConfig.Instance?.GetAccessPathConfig(accessPathId);
		if (val.HasValue)
		{
			AccessPath value = val.Value;
			if (value.SkipName == 2)
			{
				return CheckDungeonAccessUnlocked(val.Value);
			}
		}
		return true;
	}

	public static bool CheckDungeonAccessUnlocked(AccessPath config)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		int id = int.Parse(config.Val1);
		Nullable config2 = InstanceDungeonEntranceConfig.Instance.GetConfig(id);
		bool flag = false;
		InstanceDungeonEntrance value = config2.Value;
		int[] instanceDungeonListArray = value.GetInstanceDungeonListArray();
		foreach (int instanceId in instanceDungeonListArray)
		{
			InstanceDungeonEntranceModel instance = InstanceDungeonEntranceModel.Instance;
			if (instance != null && instance.CheckInstanceUnlock(instanceId))
			{
				flag = true;
				break;
			}
		}
		int markId = int.Parse(config.Val3);
		Nullable configMark = MapConfig.Instance.GetConfigMark(markId);
		MapConfig instance2 = MapConfig.Instance;
		MapMark value2 = configMark.Value;
		int mapId = value2.MapId;
		value2 = configMark.Value;
		LevelEntityConfig value3 = instance2.GetEntityConfigByMapIdAndEntityId(mapId, value2.EntityConfigId).Value;
		int areaId = value3.AreaId;
		Nullable areaInfo = AreaConfig.Instance.GetAreaInfo(areaId);
		int areaId2 = (areaInfo.HasValue ? AreaModel.Instance.GetAreaId(areaInfo.Value, EAreaLevel.FirstLevel) : 0);
		bool flag2 = MapModel.Instance.CheckAreasUnlocked(areaId2);
		return flag & flag2;
	}

	public static bool HandleSilentDetectionJump(List<int> ids, int priorityIndex)
	{
		if (ids == null || ids.Count == 0)
		{
			return false;
		}
		if (GameModeController.Instance.IsInInstance())
		{
			GenericPromptController.Instance.ShowPromptByCode("DungeonDetection");
			return false;
		}
		if (priorityIndex > 0 && priorityIndex <= ids.Count && TryJumpSingleSilentAreaDetection(ids[priorityIndex - 1]))
		{
			return true;
		}
		foreach (int id in ids)
		{
			if (TryJumpSingleSilentAreaDetection(id))
			{
				return true;
			}
		}
		return TryJumpSingleSilentAreaDetection(ids[ids.Count - 1], skipUnlockCheck: true);
	}

	public static bool HandleDungeonDetectionJump(List<int> ids, int priorityIndex)
	{
		if (ids == null || ids.Count == 0)
		{
			return false;
		}
		if (GameModeController.Instance.IsInInstance())
		{
			GenericPromptController.Instance.ShowPromptByCode("DungeonDetection");
			return false;
		}
		if (priorityIndex > 0 && priorityIndex <= ids.Count && TryJumpSingleDungeonDetection(ids[priorityIndex - 1]))
		{
			return true;
		}
		foreach (int id in ids)
		{
			if (TryJumpSingleDungeonDetection(id))
			{
				return true;
			}
		}
		return TryJumpSingleDungeonDetection(ids[ids.Count - 1], skipUnlockCheck: true);
	}

	private static bool TryPreOpenDetectionJump(int detectionId, ESoundAreaDataType soundAreaType, int preOpenId)
	{
		if (OnlineModel.Instance.GetIsTeamModel())
		{
			return false;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PreOpenSpoilConfirmBoxFromRoleDev);
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			AdventureGuideController.Instance.HandlePreOpenDetection(detectionId, soundAreaType, preOpenId);
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		return true;
	}

	private static bool FocalDetectionMark(int markId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable configMark = MapConfig.Instance.GetConfigMark(markId);
		if (!configMark.HasValue)
		{
			return false;
		}
		WorldMapController instance = WorldMapController.Instance;
		MapMark value = configMark.Value;
		instance.FocalMarkItem((EMarkType)value.ObjectType, markId);
		return true;
	}

	private static bool TryJumpSingleDungeonDetection(int detectionConfId, bool skipUnlockCheck = false)
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		if (detectionConfId == 0)
		{
			return false;
		}
		DungeonDetectionRecord soundAreaDetectData = AdventureGuideModel.Instance.GetSoundAreaDetectData(detectionConfId);
		if (soundAreaDetectData == null)
		{
			return false;
		}
		bool isDetectionPreOpenByRecord = AdventureGuideModel.Instance.GetIsDetectionPreOpenByRecord(soundAreaDetectData);
		DungeonDetection conf;
		InstanceDungeonEntrance value;
		Nullable config;
		if (soundAreaDetectData.IsLock)
		{
			if (isDetectionPreOpenByRecord)
			{
				conf = soundAreaDetectData.Conf;
				int id = conf.Id;
				conf = soundAreaDetectData.Conf;
				return TryPreOpenDetectionJump(id, ESoundAreaDataType.Dungeon, conf.PreOpenId);
			}
			if (skipUnlockCheck)
			{
				InstanceDungeonEntranceConfig instance = InstanceDungeonEntranceConfig.Instance;
				conf = soundAreaDetectData.Conf;
				config = instance.GetConfig(conf.DungeonId);
				if (config.HasValue)
				{
					value = config.Value;
					return FocalDetectionMark(value.MarkId);
				}
			}
			return false;
		}
		if (isDetectionPreOpenByRecord)
		{
			conf = soundAreaDetectData.Conf;
			int id2 = conf.Id;
			conf = soundAreaDetectData.Conf;
			return TryPreOpenDetectionJump(id2, ESoundAreaDataType.Dungeon, conf.PreOpenId);
		}
		InstanceDungeonEntranceConfig instance2 = InstanceDungeonEntranceConfig.Instance;
		conf = soundAreaDetectData.Conf;
		config = instance2.GetConfig(conf.DungeonId);
		if (!config.HasValue)
		{
			return false;
		}
		if (AdventureGuideModel.Instance.TryAdventureJumpByDungeon(soundAreaDetectData))
		{
			return true;
		}
		if (!skipUnlockCheck)
		{
			AdventureGuideController instance3 = AdventureGuideController.Instance;
			value = config.Value;
			if (!instance3.IsMarkUnlock(value.MarkId))
			{
				return false;
			}
			MapModel instance4 = MapModel.Instance;
			value = config.Value;
			if (!instance4.CheckTeleportUnlocked(value.MarkId))
			{
				return false;
			}
		}
		conf = soundAreaDetectData.Conf;
		DetectionType type = (DetectionType)((conf.Secondary != 2) ? 1 : 2);
		AdventureGuideModel.Instance.SetFromManualDetect(fromManual: true);
		AdventureGuideController instance5 = AdventureGuideController.Instance;
		int[] array = new int[1];
		conf = soundAreaDetectData.Conf;
		array[0] = conf.DungeonId;
		conf = soundAreaDetectData.Conf;
		instance5.RequestForDetection(type, array, conf.Id);
		return true;
	}

	private static bool TryJumpSingleSilentAreaDetection(int detectionConfId, bool skipUnlockCheck = false)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		if (detectionConfId == 0)
		{
			return false;
		}
		SilentAreaDetectionRecord silentAreaDetectData = AdventureGuideModel.Instance.GetSilentAreaDetectData(detectionConfId);
		if (silentAreaDetectData == null)
		{
			return false;
		}
		bool isDetectionPreOpenByRecord = AdventureGuideModel.Instance.GetIsDetectionPreOpenByRecord(silentAreaDetectData);
		SilentAreaDetection conf;
		if (silentAreaDetectData.IsLock)
		{
			if (isDetectionPreOpenByRecord)
			{
				conf = silentAreaDetectData.Conf;
				int id = conf.Id;
				conf = silentAreaDetectData.Conf;
				return TryPreOpenDetectionJump(id, ESoundAreaDataType.SilentArea, conf.PreOpenId);
			}
			if (skipUnlockCheck)
			{
				conf = silentAreaDetectData.Conf;
				return FocalDetectionMark(conf.MarkId);
			}
			return false;
		}
		if (isDetectionPreOpenByRecord)
		{
			conf = silentAreaDetectData.Conf;
			int id2 = conf.Id;
			conf = silentAreaDetectData.Conf;
			return TryPreOpenDetectionJump(id2, ESoundAreaDataType.SilentArea, conf.PreOpenId);
		}
		if (AdventureGuideModel.Instance.TryAdventureJumpBySilent(silentAreaDetectData))
		{
			return true;
		}
		if (!skipUnlockCheck)
		{
			AdventureGuideController instance = AdventureGuideController.Instance;
			conf = silentAreaDetectData.Conf;
			if (!instance.IsMarkUnlock(conf.MarkId))
			{
				return false;
			}
			MapModel instance2 = MapModel.Instance;
			conf = silentAreaDetectData.Conf;
			if (!instance2.CheckTeleportUnlocked(conf.MarkId))
			{
				return false;
			}
		}
		AdventureGuideModel.Instance.SetFromManualDetect(fromManual: true);
		AdventureGuideController instance3 = AdventureGuideController.Instance;
		conf = silentAreaDetectData.Conf;
		int[] levelPlayListArray = conf.GetLevelPlayListArray();
		conf = silentAreaDetectData.Conf;
		instance3.RequestForDetection((DetectionType)2, levelPlayListArray, conf.Id);
		return true;
	}

	public static bool IsDungeonShowDouble(EDungeonType dungeonType)
	{
		ActivityDoubleRewardData adventureUpActivity = ActivityDoubleRewardController.Instance.GetAdventureUpActivity(dungeonType);
		if (adventureUpActivity != null && adventureUpActivity.LeftUpCount > 0)
		{
			return true;
		}
		if (ActivityRegressModel.Instance.IsHasDoubleDrop(dungeonType))
		{
			return true;
		}
		return false;
	}

	public static List<EDungeonType> GetDungeonTypesByItemDetection(List<RoleDevelopNeedItem> items)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		HashSet<EDungeonType> hashSet = new HashSet<EDungeonType>();
		AdventureGuideModel instance = AdventureGuideModel.Instance;
		foreach (RoleDevelopNeedItem item in items)
		{
			if (IsUnknownItem(item.ItemId))
			{
				continue;
			}
			Nullable itemJumpGroupConfig = RoleDevConfig.Instance.GetItemJumpGroupConfig(item.ItemId);
			if (!itemJumpGroupConfig.HasValue)
			{
				continue;
			}
			RoleDevItemJumpGroup value = itemJumpGroupConfig.Value;
			int detectionType = value.DetectionType;
			value = itemJumpGroupConfig.Value;
			int[] array = value.DetectionID();
			foreach (int id in array)
			{
				EDungeonType? eDungeonType = null;
				switch (detectionType)
				{
				case 1:
				{
					DungeonDetectionRecord soundAreaDetectData = instance.GetSoundAreaDetectData(id);
					if (soundAreaDetectData != null)
					{
						DungeonDetection conf2 = soundAreaDetectData.Conf;
						eDungeonType = (EDungeonType)conf2.Secondary;
					}
					break;
				}
				case 2:
				{
					SilentAreaDetectionRecord silentAreaDetectData = instance.GetSilentAreaDetectData(id);
					if (silentAreaDetectData != null)
					{
						SilentAreaDetection conf = silentAreaDetectData.Conf;
						eDungeonType = (EDungeonType)conf.Secondary;
					}
					break;
				}
				}
				if (eDungeonType.HasValue)
				{
					hashSet.Add(eDungeonType.Value);
				}
			}
		}
		return new List<EDungeonType>(hashSet);
	}

	public static ERoleDevelopRoleState GetRoleState(int roleId)
	{
		RoleDevelopData roleDevelopData = RoleDevelopModel.Instance.GetRoleDevelopData(roleId);
		if (roleDevelopData == null)
		{
			return ERoleDevelopRoleState.Complete;
		}
		RoleDevelopRoleBaseData developRoleData = roleDevelopData.GetDevelopRoleData();
		if (developRoleData.GetRoleLevel() < developRoleData.GetRoleTargetLevel())
		{
			return ERoleDevelopRoleState.LevelNotEnough;
		}
		return ERoleDevelopRoleState.Complete;
	}

	public static ERoleDevelopWeaponState GetWeaponState(int roleId)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		RoleDevelopData roleDevelopData = RoleDevelopModel.Instance.GetRoleDevelopData(roleId);
		if (roleDevelopData == null)
		{
			return ERoleDevelopWeaponState.Complete;
		}
		RoleDevelopRoleBaseData developRoleData = roleDevelopData.GetDevelopRoleData();
		WeaponInstance weaponInstance = developRoleData.GetWeaponInstance();
		if (weaponInstance == null)
		{
			return ERoleDevelopWeaponState.NotEquipped;
		}
		RoleDevCulProjectConfig value = RoleDevConfig.Instance.GetRoleDevStaticConfig().Value;
		int weaponQualityThreshold = value.WeaponQualityThreshold;
		WeaponConf itemConfig = weaponInstance.GetItemConfig();
		if (itemConfig.QualityId < weaponQualityThreshold)
		{
			return ERoleDevelopWeaponState.QualityLow;
		}
		if (developRoleData.GetWeaponLevel() < developRoleData.GetWeaponTargetLevel())
		{
			return ERoleDevelopWeaponState.LevelNotEnough;
		}
		return ERoleDevelopWeaponState.Complete;
	}

	public static ERoleDevelopPhantomState GetPhantomState(int roleId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		RoleDevCulProjectConfig value = RoleDevConfig.Instance.GetRoleDevStaticConfig().Value;
		int phantomNumThreshold = value.PhantomNumThreshold;
		int phantomQualityThreshold = value.PhantomQualityThreshold;
		int phantomLevelThreshold = value.PhantomLevelThreshold;
		List<int> incrIdList = PhantomBattleModel.Instance.GetBattleDataById(roleId).GetIncrIdList();
		List<PhantomBattleData> list = new List<PhantomBattleData>();
		foreach (int item in incrIdList)
		{
			if (item > 0)
			{
				PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(item);
				if (phantomBattleData != null)
				{
					list.Add(phantomBattleData);
				}
			}
		}
		int num = ((phantomNumThreshold > 0) ? phantomNumThreshold : incrIdList.Count);
		if (list.Count < num)
		{
			return ERoleDevelopPhantomState.CountNotEnough;
		}
		if (GetFetterTriggerCount(list) < 5)
		{
			return ERoleDevelopPhantomState.FetterNotTriggered;
		}
		foreach (PhantomBattleData item2 in list)
		{
			if (item2.GetQuality() < phantomQualityThreshold)
			{
				return ERoleDevelopPhantomState.QualityLow;
			}
		}
		foreach (PhantomBattleData item3 in list)
		{
			int num2 = ((phantomLevelThreshold > 0) ? phantomLevelThreshold : item3.GetLevelLimit());
			if (item3.GetPhantomLevel() < num2)
			{
				return ERoleDevelopPhantomState.LevelNotEnough;
			}
		}
		foreach (PhantomBattleData item4 in list)
		{
			if (item4.GetIfHaveUnIdentifySubProp() || item4.GetIfHaveLockSubProp())
			{
				return ERoleDevelopPhantomState.SubPropLocked;
			}
		}
		return ERoleDevelopPhantomState.Complete;
	}

	public static ERoleDevelopSkillState GetSkillState(int roleId)
	{
		RoleDevelopData roleDevelopData = RoleDevelopModel.Instance.GetRoleDevelopData(roleId);
		if (roleDevelopData == null)
		{
			return ERoleDevelopSkillState.Complete;
		}
		if (!roleDevelopData.GetProjectData().IsSkillPlanFinished())
		{
			return ERoleDevelopSkillState.PlanNotFinished;
		}
		return ERoleDevelopSkillState.Complete;
	}

	public static ERoleDevelopCategoryHintType GetCategoryHintType(int roleId, ERoleDevelopCategoryType categoryType)
	{
		RoleDevelopData roleDevelopData = RoleDevelopModel.Instance.GetRoleDevelopData(roleId);
		if (roleDevelopData == null)
		{
			return ERoleDevelopCategoryHintType.None;
		}
		return GetCategoryHintType(roleDevelopData.GetProjectData(), categoryType);
	}

	public static ERoleDevelopCategoryHintType GetCategoryHintType(RoleDevelopProjectBaseData projectData, ERoleDevelopCategoryType categoryType)
	{
		if (projectData.IsShowFinishHint(categoryType))
		{
			return ERoleDevelopCategoryHintType.Finish;
		}
		if (projectData.IsShowUpgradeHint(categoryType))
		{
			return ERoleDevelopCategoryHintType.Upgrade;
		}
		if (projectData.IsShowCanImproveHint(categoryType))
		{
			return ERoleDevelopCategoryHintType.CanImprove;
		}
		return ERoleDevelopCategoryHintType.None;
	}

	public static bool IsKeyPropertyReached(int roleId)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		RoleDevelopData? roleDevelopData = RoleDevelopModel.Instance.GetRoleDevelopData(roleId);
		RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(roleId);
		if (roleDevelopData == null || roleInstanceById == null)
		{
			return false;
		}
		Nullable roleDevProjectConfig = RoleDevConfig.Instance.GetRoleDevProjectConfig(roleId);
		if (!roleDevProjectConfig.HasValue)
		{
			return false;
		}
		RoleDevProject value = roleDevProjectConfig.Value;
		int keyProperty = value.KeyProperty;
		if (keyProperty == 0)
		{
			return false;
		}
		int attrValueById = roleInstanceById.GetAttributeData().GetAttrValueById(keyProperty);
		value = roleDevProjectConfig.Value;
		return attrValueById >= value.PropertyValue(1);
	}

	public static ERoleDevelopItemState GetItemState(int roleId)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		RoleDevelopData roleDevelopData = RoleDevelopModel.Instance.GetRoleDevelopData(roleId);
		if (roleDevelopData == null)
		{
			return ERoleDevelopItemState.Enough;
		}
		List<RoleDevelopNeedItem> list = GetAllDevelopNeedItems(roleDevelopData.GetProjectData());
		if (IsAnyProspectRole(roleId))
		{
			RoleDevCulProjectConfig value = RoleDevConfig.Instance.GetRoleDevStaticConfig().Value;
			int unknownItemId = value.UnknownItemId;
			list = list.FindAll((RoleDevelopNeedItem item) => item.ItemId != unknownItemId);
		}
		if (!CheckIsAllNeedItemsEnough(list))
		{
			return ERoleDevelopItemState.NotEnough;
		}
		return ERoleDevelopItemState.Enough;
	}

	public static List<RoleDevelopNeedItem> GetAllDevelopNeedItems(RoleDevelopProjectBaseData projectData)
	{
		List<RoleDevelopNeedItem> list = new List<RoleDevelopNeedItem>();
		list.AddRange(projectData.GetRoleUpgradeNeedItems());
		list.AddRange(projectData.GetRoleBreachNeedItems());
		list.AddRange(projectData.GetWeaponUpgradeNeedItems());
		list.AddRange(projectData.GetWeaponBreachNeedItems());
		list.AddRange(projectData.GetSkillPlanNeedItems());
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (RoleDevelopNeedItem item in list)
		{
			dictionary.TryGetValue(item.ItemId, out var value);
			dictionary[item.ItemId] = value + item.Count;
		}
		List<RoleDevelopNeedItem> list2 = new List<RoleDevelopNeedItem>();
		foreach (var (itemId, count) in dictionary)
		{
			list2.Add(new RoleDevelopNeedItem
			{
				ItemId = itemId,
				Count = count
			});
		}
		return list2;
	}

	private static int GetFetterTriggerCount(List<PhantomBattleData> phantomDataList)
	{
		Dictionary<int, int> dictionary = PhantomDataBase.CalculateFetterByPhantomBattleData(new List<PhantomDataBase>(phantomDataList));
		if (dictionary == null)
		{
			return 0;
		}
		int num = 0;
		foreach (var (groupId, num4) in dictionary)
		{
			Dictionary<int, int> fetterGroupFetterDataById = PhantomBattleConfig.Instance.GetFetterGroupFetterDataById(groupId);
			if (fetterGroupFetterDataById == null)
			{
				continue;
			}
			int num5 = 0;
			foreach (int key in fetterGroupFetterDataById.Keys)
			{
				if (key <= num4 && key > num5)
				{
					num5 = key;
				}
			}
			num += num5;
		}
		return num;
	}
}
