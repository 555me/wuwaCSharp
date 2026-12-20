using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Item.Data;
using CSharpScript.Game.Module.Manufacture.Compose.QuicklyPopup;
using CSharpScript.Game.Module.RoleUi.RoleDevelop.Data;
using CSharpScript.Game.Module.RoleUi.RoleDevelop.RoleDevelopWorldDropEnoughTips;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop;

[Model(0)]
public class RoleDevelopModel : ModelBase
{
	private class ItemCalcInfo
	{
		public int ItemId;

		public int QualityId;

		public int Deficit;

		public int NeededPoints;

		public int AvailablePoints;
	}

	private int DevTargetRoleIdInternal;

	private string VersionInternal = "";

	private Dictionary<int, RoleDevelopData> RoleDevelopDataMap = new Dictionary<int, RoleDevelopData>();

	private Dictionary<int, List<RoleDevelopTeamRecommendInfo>> TeamRecommendMap = new Dictionary<int, List<RoleDevelopTeamRecommendInfo>>();

	private Dictionary<int, int>? NeedItemCache;

	private HashSet<int>? NeedItemIdSetCache;

	private HashSet<int>? NeedItemChainItemSet;

	private HashSet<int>? DeficitDetectionIdSetCache;

	private Dictionary<EItemMaterialType, RoleDevelopItemGroup>? NeedItemGroupByTypeCache;

	private Dictionary<EItemMaterialType, List<int>>? ItemIdsByMaterialTypeCache;

	private readonly HashSet<int> ItemJumpGroupItemIdSet = new HashSet<int>();

	private readonly Dictionary<(int LevelConsumeId, int Level), int> RoleLevelUpExpCache = new Dictionary<(int, int), int>();

	private readonly Dictionary<(int SkillNodeId, int Level), List<(int ItemId, int Count)>> SkillTreeConsumeCache = new Dictionary<(int, int), List<(int, int)>>();

	private List<RoleDevelopWorldDropTipEntry> WorldDropTipQueue = new List<RoleDevelopWorldDropTipEntry>();

	private HashSet<int> WorldDropTipShownItemIds = new HashSet<int>();

	private RoleDevelopWorldDropTipEntry? WorldDropTipCurrentEntry;

	public int SelectPlanId;

	public int SelectFirstVisionMonsterId;

	private static RoleDevelopModel? _Instance;

	public bool IsWorldDropTipShowing { get; set; }

	public string Version => VersionInternal;

	public int DevTargetRoleId => DevTargetRoleIdInternal;

	public static RoleDevelopModel Instance => _Instance;

	protected override bool OnInit()
	{
		EventSystem.Instance.Add<int, int, int>(EEventName.RoleLevelUp, OnRoleLevelUp);
		EventSystem.Instance.Add<int, int>(EEventName.RoleBreakUp, OnRoleBreakUp);
		EventSystem.Instance.Add<int, ArrayIntInt>(EEventName.RoleSkillLevelUp, OnRoleSkillLevelUp);
		EventSystem.Instance.Add<int>(EEventName.WeaponRoleEquipChanged, OnTargetRoleChanged);
		EventSystem.Instance.Add<int>(EEventName.WeaponRoleLevelUp, OnTargetRoleChanged);
		EventSystem.Instance.Add<int>(EEventName.WeaponRoleBreakUp, OnTargetRoleChanged);
		EventSystem.Instance.Add<int, int, int, int, int, int, int>(EEventName.OnPlayerLevelChanged, OnPlayerLevelChanged);
		EventSystem.Instance.Add<ItemRewardNotify>(EEventName.OnItemRewardNotify, OnItemRewardNotify);
		EventSystem.Instance.Add<int, int>(EEventName.OnCommonItemCountAnyChange, OnCommonItemCountAnyChange);
		EventSystem.Instance.Add<int>(EEventName.ActiveRole, OnActiveRole);
		EventSystem.Instance.Add<int>(EEventName.RoleSystemChangeRole, OnMainRoleChanged);
		EventSystem.Instance.Add<EFunctionType, bool>(EEventName.OnFunctionOpenUpdate, OnFunctionOpenUpdate);
		EventSystem.Instance.Add<EFunctionType, bool>(EEventName.OnFunctionOpenSet, OnFunctionOpenUpdate);
		return true;
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.Remove<int, int, int>(EEventName.RoleLevelUp, OnRoleLevelUp);
		EventSystem.Instance.Remove<int, int>(EEventName.RoleBreakUp, OnRoleBreakUp);
		EventSystem.Instance.Remove<int, ArrayIntInt>(EEventName.RoleSkillLevelUp, OnRoleSkillLevelUp);
		EventSystem.Instance.Remove<int>(EEventName.WeaponRoleEquipChanged, OnTargetRoleChanged);
		EventSystem.Instance.Remove<int>(EEventName.WeaponRoleLevelUp, OnTargetRoleChanged);
		EventSystem.Instance.Remove<int>(EEventName.WeaponRoleBreakUp, OnTargetRoleChanged);
		EventSystem.Instance.Remove<int, int, int, int, int, int, int>(EEventName.OnPlayerLevelChanged, OnPlayerLevelChanged);
		EventSystem.Instance.Remove<ItemRewardNotify>(EEventName.OnItemRewardNotify, OnItemRewardNotify);
		EventSystem.Instance.Remove<int, int>(EEventName.OnCommonItemCountAnyChange, OnCommonItemCountAnyChange);
		EventSystem.Instance.Remove<int>(EEventName.ActiveRole, OnActiveRole);
		EventSystem.Instance.Remove<int>(EEventName.RoleSystemChangeRole, OnMainRoleChanged);
		EventSystem.Instance.Remove<EFunctionType, bool>(EEventName.OnFunctionOpenUpdate, OnFunctionOpenUpdate);
		EventSystem.Instance.Remove<EFunctionType, bool>(EEventName.OnFunctionOpenSet, OnFunctionOpenUpdate);
		return true;
	}

	private void OnRoleLevelUp(int roleId, int exp, int level)
	{
		OnTargetRoleChanged(roleId);
	}

	private void OnRoleBreakUp(int roleId, int level)
	{
		OnTargetRoleChanged(roleId);
	}

	private void OnRoleSkillLevelUp(int roleId, ArrayIntInt skillInfo)
	{
		OnTargetRoleChanged(roleId);
	}

	private void OnTargetRoleChanged(int roleId)
	{
		if (roleId == DevTargetRoleIdInternal)
		{
			InvalidateNeedItemCache();
		}
	}

	private void OnPlayerLevelChanged(int i, int i1, int arg3, int arg4, int arg5, int arg6, int arg7)
	{
		InvalidateNeedItemCache();
	}

	private void OnActiveRole(int roleId)
	{
		if (RoleDevelopDataMap.Count != 0)
		{
			if (!RoleDevelopDataMap.ContainsKey(roleId) && RoleDevConfig.Instance.GetRoleDevProjectConfig(roleId).HasValue)
			{
				CreateRoleDevelopData(roleId);
			}
			InvalidateNeedItemCache();
		}
	}

	private void OnMainRoleChanged(int roleId)
	{
		if (!RoleModel.Instance.IsMainRole(roleId) || RoleDevelopDataMap.Count == 0)
		{
			return;
		}
		int? num = null;
		foreach (int key in RoleDevelopDataMap.Keys)
		{
			if (RoleModel.Instance.IsMainRole(key) && key != roleId)
			{
				num = key;
				break;
			}
		}
		if (num.HasValue)
		{
			int valueOrDefault = num.GetValueOrDefault();
			RoleDevelopDataMap.Remove(valueOrDefault);
		}
		if (!RoleDevelopDataMap.ContainsKey(roleId) && RoleDevConfig.Instance.GetRoleDevProjectConfig(roleId).HasValue)
		{
			CreateRoleDevelopData(roleId);
		}
		if (DevTargetRoleIdInternal != 0 && RoleModel.Instance.IsMainRole(DevTargetRoleIdInternal) && DevTargetRoleIdInternal != roleId)
		{
			SetDevTargetRoleId(roleId);
		}
		InvalidateNeedItemCache();
	}

	private void OnFunctionOpenUpdate(EFunctionType functionType, bool isOpen)
	{
		if ((functionType == EFunctionType.RoleDev) & isOpen)
		{
			if (GetRoleDevelopNewState() == ERoleDevelopNewState.None)
			{
				SetRoleDevelopNewState(ERoleDevelopNewState.New);
			}
			int? curSelectMainRoleId = RoleModel.Instance.GetCurSelectMainRoleId();
			if (curSelectMainRoleId.HasValue)
			{
				RoleController.Instance.LogRoleDevelopSkillRecommendClick(curSelectMainRoleId.Value, isActive: true);
			}
		}
	}

	public ERoleDevelopNewState GetRoleDevelopNewState()
	{
		return (ERoleDevelopNewState)LocalStorage.GetPlayer(ELocalStoragePlayerKey.RoleDevelopNewState, 0);
	}

	private void SetRoleDevelopNewState(ERoleDevelopNewState state)
	{
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.RoleDevelopNewState, (int)state);
	}

	public void MarkRoleDevelopNewDismissed()
	{
		if (GetRoleDevelopNewState() == ERoleDevelopNewState.New)
		{
			SetRoleDevelopNewState(ERoleDevelopNewState.Dismissed);
		}
	}

	public void UpdateRoleDevConfig(RoleDevelopConfigs configs)
	{
		RepeatedField<RoleDevPropsConfig> devPropsList = configs.DevPropsList;
		if (devPropsList != null && devPropsList.Count > 0)
		{
			RoleDevConfig.Instance.UpdateDevProsListConfig(devPropsList);
		}
		if (configs.DevTargetRole != 0)
		{
			SetDevTargetRoleId(configs.DevTargetRole);
		}
		RepeatedField<RoleDevPropsProjectConfig> devPropsProjectList = configs.DevPropsProjectList;
		if (devPropsProjectList != null && devPropsProjectList.Count > 0)
		{
			RoleDevConfig.Instance.UpdateDevPropsProjectConfig(devPropsProjectList);
		}
		if (!string.IsNullOrEmpty(configs.Version))
		{
			VersionInternal = configs.Version;
		}
	}

	public void UpdateDevTargetRoleId(int roleId)
	{
		SetDevTargetRoleId(roleId);
		InvalidateNeedItemCache();
		PrebuildNeedItemCaches();
	}

	private void SetDevTargetRoleId(int roleId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (!RoleDevelopUtil.IsProspectRole(roleId))
		{
			IReadOnlyList<RoleInfo>? roleList = RoleConfig.Instance.GetRoleList();
			bool flag = false;
			foreach (RoleInfo item in roleList)
			{
				RoleInfo current = item;
				if (current.RoleType == 1 && current.Id == roleId)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				DevTargetRoleIdInternal = 0;
				return;
			}
		}
		RoleModel instance = RoleModel.Instance;
		if (instance.IsMainRole(roleId))
		{
			int? curSelectMainRoleId = instance.GetCurSelectMainRoleId();
			if (curSelectMainRoleId.HasValue)
			{
				int valueOrDefault = curSelectMainRoleId.GetValueOrDefault();
				if (valueOrDefault != roleId)
				{
					DevTargetRoleIdInternal = valueOrDefault;
					return;
				}
			}
		}
		DevTargetRoleIdInternal = roleId;
	}

	public bool IsShowInHotRoleList(int id)
	{
		if (!RoleDevelopUtil.IsHotRole(id))
		{
			return false;
		}
		switch (RoleDevConfig.Instance.GetRoleDevProsListConfig(id).TypeId)
		{
		case 0:
		case 4:
			return false;
		case 1:
			return RoleDevelopUtil.IsProspectRoleValid(id);
		case 2:
			return RoleDevelopUtil.IsCurrentVersionProspectRoleValid(id);
		case 3:
			return RoleDevelopUtil.IsReturningRoleValid(id);
		default:
			return RoleDevelopUtil.GetHotRoleGachaId(id, checkValid: true).HasValue;
		}
	}

	private List<int> GetAllConfigRoleIdList()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		IReadOnlyList<RoleInfo>? roleList = RoleConfig.Instance.GetRoleList();
		RoleModel instance = RoleModel.Instance;
		foreach (RoleInfo item in roleList)
		{
			RoleInfo current = item;
			if (current.RoleType == 1)
			{
				int id = current.Id;
				if ((!instance.IsMainRole(id) || instance.GetCurSelectMainRoleId() == id) && HandBookModel.Instance.GetRoleCanShowInHandBook(id) && !RoleDevelopUtil.IsRoleInProspectTime(id))
				{
					list.Add(id);
				}
			}
		}
		return list;
	}

	public RoleDevelopData? GetRoleDevelopData(int id)
	{
		CreateAllRoleDevelopData();
		RoleDevelopDataMap.TryGetValue(id, out RoleDevelopData value);
		return value;
	}

	private void CreateAllRoleDevelopData()
	{
		if (RoleDevelopDataMap.Count > 0)
		{
			return;
		}
		foreach (IRoleDevProsConfig item in RoleDevConfig.Instance.GetAllRoleDevProsListConfig())
		{
			int id = item.Id;
			if (RoleDevelopDataMap.ContainsKey(id))
			{
				continue;
			}
			IRoleDevProsConfig roleDevProsListConfig = RoleDevConfig.Instance.GetRoleDevProsListConfig(id);
			if (roleDevProsListConfig != null && roleDevProsListConfig.TypeId != 4 && roleDevProsListConfig.TypeId != 0)
			{
				if (RoleDevelopUtil.IsProspectRole(id) && RoleDevConfig.Instance.GetRoleDevProsProjectConfig(id) == null)
				{
					Log.Instance.Error((ELogModule)292, (ELogAuthor)98, "跨版本前瞻角色未配置RoleDevProsProject", new ReadOnlySpan<(string, object)>(("id", (object)id)));
				}
				else if (roleDevProsListConfig.TypeId == 2 && RoleDevelopUtil.IsRoleInProspectTime(id) && RoleDevConfig.Instance.GetRoleDevProsProjectConfig(id) == null)
				{
					Log.Instance.Error((ELogModule)292, (ELogAuthor)98, "在前瞻时间内的当前版本前瞻角色未配置RoleDevProsProject", new ReadOnlySpan<(string, object)>(("id", (object)id)));
				}
				else if (!RoleDevelopUtil.IsProspectRole(id) && !RoleDevConfig.Instance.GetRoleDevProjectConfig(id).HasValue)
				{
					Log.Instance.Error((ELogModule)292, (ELogAuthor)98, "非前瞻的热门角色未配置RoleDevProject", new ReadOnlySpan<(string, object)>(("id", (object)id)));
				}
				else
				{
					CreateRoleDevelopData(item.Id);
				}
			}
		}
		foreach (int allConfigRoleId in GetAllConfigRoleIdList())
		{
			if (!RoleDevelopDataMap.ContainsKey(allConfigRoleId))
			{
				if (!RoleDevConfig.Instance.GetRoleDevProjectConfig(allConfigRoleId).HasValue)
				{
					Log.Instance.Error((ELogModule)292, (ELogAuthor)98, "角色未配置RoleDevProject", new ReadOnlySpan<(string, object)>(("id", (object)allConfigRoleId)));
				}
				else
				{
					CreateRoleDevelopData(allConfigRoleId);
				}
			}
		}
	}

	private RoleDevelopData CreateRoleDevelopData(int id)
	{
		RoleDevelopData roleDevelopData = new RoleDevelopData(id);
		RoleDevelopDataMap[id] = roleDevelopData;
		return roleDevelopData;
	}

	public List<RoleDevelopData> GetAllRoleDevelopData()
	{
		CreateAllRoleDevelopData();
		return new List<RoleDevelopData>(RoleDevelopDataMap.Values);
	}

	public void UpdateTeamRecommendData(RepeatedField<TeamRecommendRole> teamRecommendList)
	{
		TeamRecommendMap.Clear();
		foreach (TeamRecommendRole teamRecommend in teamRecommendList)
		{
			List<RoleDevelopTeamRecommendInfo> list = new List<RoleDevelopTeamRecommendInfo>();
			foreach (TeamRecommendInfo team in teamRecommend.Teams)
			{
				List<RoleDevelopTeamRecommendTeammate> list2 = new List<RoleDevelopTeamRecommendTeammate>();
				foreach (TeamRecommendTeammate teammate in team.Teammates)
				{
					List<RoleDevelopTeamRecommendRoleInfo> list3 = new List<RoleDevelopTeamRecommendRoleInfo>();
					foreach (TeamRecommendRoleInfo spare in teammate.Spares)
					{
						list3.Add(ConvertTeamRecommendRoleInfo(spare));
					}
					list2.Add(new RoleDevelopTeamRecommendTeammate
					{
						Main = ConvertTeamRecommendRoleInfo(teammate.Main),
						Spares = list3
					});
				}
				list.Add(new RoleDevelopTeamRecommendInfo
				{
					SkillBranchId = team.SkillBranchId,
					Teammates = list2
				});
			}
			TeamRecommendMap[teamRecommend.RoleId] = list;
		}
	}

	private static RoleDevelopTeamRecommendRoleInfo? ConvertTeamRecommendRoleInfo(TeamRecommendRoleInfo? info)
	{
		if (info == null)
		{
			return null;
		}
		return new RoleDevelopTeamRecommendRoleInfo
		{
			RoleId = info.RoleId,
			SkillBranchId = info.SkillBranchId
		};
	}

	public List<RoleDevelopTeamRecommendInfo>? GetTeamRecommendData(int roleId)
	{
		return TeamRecommendMap.GetValueOrDefault(roleId);
	}

	public List<RoleDevelopData> GetAllHotRoleDevelopData(bool sort = false)
	{
		List<RoleDevelopData> allRoleDevelopData = GetAllRoleDevelopData();
		List<RoleDevelopData> list = new List<RoleDevelopData>();
		foreach (RoleDevelopData item in allRoleDevelopData)
		{
			if (RoleDevelopUtil.IsHotRole(item.GetId()) && IsShowInHotRoleList(item.GetId()))
			{
				list.Add(item);
			}
		}
		if (sort)
		{
			SortHotRoleDevelopData(list);
		}
		return list;
	}

	private void SortHotRoleDevelopData(List<RoleDevelopData> dataList)
	{
		dataList.Sort((RoleDevelopData a, RoleDevelopData b) =>
		{
			int num = RoleDevConfig.Instance.GetRoleDevProsListConfig(a.GetId())?.SortId ?? int.MaxValue;
			int num2 = RoleDevConfig.Instance.GetRoleDevProsListConfig(b.GetId())?.SortId ?? int.MaxValue;
			return num - num2;
		});
	}

	public List<RoleDevelopData> GetNormalRoleDevelopData()
	{
		List<RoleDevelopData> allRoleDevelopData = GetAllRoleDevelopData();
		List<RoleDevelopData> list = new List<RoleDevelopData>();
		foreach (RoleDevelopData item in allRoleDevelopData)
		{
			if (!RoleDevelopUtil.IsProspectRole(item.GetId()) && !RoleDevelopUtil.IsCurrentVersionProspectRoleInProspect(item.GetId()) && HandBookModel.Instance.GetRoleCanShowInHandBook(item.GetId()))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public EItemRequirementState GetItemGroupRequirementState(RoleDevelopItemGroup itemGroup, IReadOnlyDictionary<int, int>? excludeCountMap = null)
	{
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		List<RoleDevelopNeedItem> list = new List<RoleDevelopNeedItem>();
		if (itemGroup.Items != null)
		{
			foreach (RoleDevelopNeedItem item in itemGroup.Items)
			{
				if (!RoleDevelopUtil.IsUnknownItem(item.ItemId))
				{
					list.Add(item);
				}
			}
		}
		List<string> list2 = new List<string>();
		foreach (RoleDevelopNeedItem item2 in list)
		{
			list2.Add($"{item2.ItemId}:{item2.Count}");
		}
		if (list.Count == 0)
		{
			return EItemRequirementState.Satisfied;
		}
		InventoryModel instance = InventoryModel.Instance;
		ComposePopupModel instance2 = ComposePopupModel.Instance;
		RoleDevConfig instance3 = RoleDevConfig.Instance;
		CSharpScript.Game.Module.Item.ItemConfig instance4 = CSharpScript.Game.Module.Item.ItemConfig.Instance;
		List<ItemCalcInfo> list3 = new List<ItemCalcInfo>();
		Dictionary<int, ItemCalcInfo> dictionary = new Dictionary<int, ItemCalcInfo>();
		bool flag = true;
		foreach (RoleDevelopNeedItem item3 in list)
		{
			int num = Math.Max(0, instance.GetItemCountByConfigId(item3.ItemId) - (excludeCountMap?.GetValueOrDefault(item3.ItemId, 0) ?? 0));
			if (num < item3.Count)
			{
				flag = false;
			}
			int maxGiftExchangeCount = instance2.GetMaxGiftExchangeCount(item3.ItemId);
			int num2 = num + maxGiftExchangeCount;
			RoleDevItemJumpGroup value = instance3.GetItemJumpGroupConfig(item3.ItemId).Value;
			int synthesisValue = value.SynthesisValue;
			ItemInfo value2 = instance4.GetConfig(item3.ItemId).Value;
			int qualityId = value2.QualityId;
			int num3 = Math.Max(0, item3.Count - num2);
			int num4 = Math.Max(0, num2 - item3.Count);
			ItemCalcInfo itemCalcInfo = new ItemCalcInfo
			{
				ItemId = item3.ItemId,
				QualityId = qualityId,
				Deficit = num3,
				NeededPoints = synthesisValue * num3,
				AvailablePoints = synthesisValue * num4
			};
			list3.Add(itemCalcInfo);
			dictionary[item3.ItemId] = itemCalcInfo;
		}
		if (flag)
		{
			return EItemRequirementState.Satisfied;
		}
		list3.Sort((ItemCalcInfo a, ItemCalcInfo b) => a.QualityId - b.QualityId);
		foreach (ItemCalcInfo item4 in list3)
		{
			if (item4.Deficit > 0)
			{
				if (item4.NeededPoints <= 0)
				{
					return EItemRequirementState.NotSatisfied;
				}
				if (item4.AvailablePoints >= item4.NeededPoints)
				{
					item4.AvailablePoints -= item4.NeededPoints;
				}
				else if (!TrySupplementFromMaterials(item4, dictionary, excludeCountMap))
				{
					return EItemRequirementState.NotSatisfied;
				}
			}
		}
		return EItemRequirementState.Supplement;
	}

	private static bool TrySupplementFromMaterials(ItemCalcInfo calcItem, Dictionary<int, ItemCalcInfo> itemCalcMap, IReadOnlyDictionary<int, int>? excludeCountMap = null)
	{
		int num = calcItem.NeededPoints - calcItem.AvailablePoints;
		if (num <= 0)
		{
			return true;
		}
		HashSet<int> visited = new HashSet<int> { calcItem.ItemId };
		num = ConsumeFromSynthesisTree(num, calcItem.ItemId, itemCalcMap, visited, excludeCountMap);
		calcItem.AvailablePoints = 0;
		return num <= 0;
	}

	private static int ConsumeFromSynthesisTree(int needed, int itemId, Dictionary<int, ItemCalcInfo> itemCalcMap, HashSet<int> visited, IReadOnlyDictionary<int, int>? excludeCountMap = null)
	{
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		ComposePopupModel instance = ComposePopupModel.Instance;
		List<IComposeItemData> composeMaterialList = instance.GetComposeMaterialList(itemId);
		if (composeMaterialList == null || composeMaterialList.Count == 0)
		{
			return needed;
		}
		InventoryModel instance2 = InventoryModel.Instance;
		RoleDevConfig instance3 = RoleDevConfig.Instance;
		CSharpScript.Game.Module.Item.ItemConfig instance4 = CSharpScript.Game.Module.Item.ItemConfig.Instance;
		RoleDevelopModel instance5 = Instance;
		int num = needed;
		foreach (IComposeItemData item in composeMaterialList)
		{
			if (num <= 0)
			{
				break;
			}
			if (visited.Contains(item.ItemId))
			{
				continue;
			}
			visited.Add(item.ItemId);
			if (!itemCalcMap.TryGetValue(item.ItemId, out ItemCalcInfo value))
			{
				if (!instance5.IsItemInJumpGroup(item.ItemId))
				{
					continue;
				}
				Nullable itemJumpGroupConfig = instance3.GetItemJumpGroupConfig(item.ItemId);
				if (!itemJumpGroupConfig.HasValue)
				{
					continue;
				}
				int num2 = Math.Max(0, instance2.GetItemCountByConfigId(item.ItemId) - (excludeCountMap?.GetValueOrDefault(item.ItemId, 0) ?? 0));
				int maxGiftExchangeCount = instance.GetMaxGiftExchangeCount(item.ItemId);
				int num3 = num2 + maxGiftExchangeCount;
				RoleDevItemJumpGroup value2 = itemJumpGroupConfig.Value;
				int synthesisValue = value2.SynthesisValue;
				Nullable config = instance4.GetConfig(item.ItemId);
				int num4;
				if (!config.HasValue)
				{
					num4 = 0;
				}
				else
				{
					ItemInfo valueOrDefault = config.GetValueOrDefault();
					num4 = valueOrDefault.QualityId;
				}
				int qualityId = num4;
				value = new ItemCalcInfo
				{
					ItemId = item.ItemId,
					QualityId = qualityId,
					Deficit = 0,
					NeededPoints = 0,
					AvailablePoints = synthesisValue * num3
				};
				itemCalcMap[item.ItemId] = value;
			}
			int num5 = Math.Min(value.AvailablePoints, num);
			value.AvailablePoints -= num5;
			num -= num5;
			if (num > 0)
			{
				num = ConsumeFromSynthesisTree(num, item.ItemId, itemCalcMap, visited, excludeCountMap);
			}
		}
		return num;
	}

	public bool IsItemGroupCanBeSupplemented(RoleDevelopItemGroup itemGroup)
	{
		return GetItemGroupRequirementState(itemGroup) == EItemRequirementState.Supplement;
	}

	public EItemRequirementState GetItemRequirementState(int itemId, int needCount)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (RoleDevelopUtil.IsUnknownItem(itemId))
		{
			return EItemRequirementState.Satisfied;
		}
		InventoryModel instance = InventoryModel.Instance;
		ComposePopupModel instance2 = ComposePopupModel.Instance;
		RoleDevConfig instance3 = RoleDevConfig.Instance;
		int itemCountByConfigId = instance.GetItemCountByConfigId(itemId);
		if (itemCountByConfigId >= needCount)
		{
			return EItemRequirementState.Satisfied;
		}
		int maxGiftExchangeCount = instance2.GetMaxGiftExchangeCount(itemId);
		if (itemCountByConfigId + maxGiftExchangeCount >= needCount)
		{
			return EItemRequirementState.Supplement;
		}
		Nullable itemJumpGroupConfig = instance3.GetItemJumpGroupConfig(itemId);
		if (itemJumpGroupConfig.HasValue)
		{
			RoleDevItemJumpGroup value = itemJumpGroupConfig.Value;
			if (value.SynthesisValue > 0)
			{
				int num = needCount - itemCountByConfigId - maxGiftExchangeCount;
				value = itemJumpGroupConfig.Value;
				int neededPoints = value.SynthesisValue * num;
				HashSet<int> visited = new HashSet<int> { itemId };
				if (BorrowSynthesisPointsFromMaterials(itemId, neededPoints, visited) > 0)
				{
					return EItemRequirementState.NotSatisfied;
				}
				return EItemRequirementState.Supplement;
			}
		}
		return EItemRequirementState.NotSatisfied;
	}

	private int BorrowSynthesisPointsFromMaterials(int parentId, int neededPoints, HashSet<int> visited)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		ComposePopupModel instance = ComposePopupModel.Instance;
		InventoryModel instance2 = InventoryModel.Instance;
		RoleDevConfig instance3 = RoleDevConfig.Instance;
		List<IComposeItemData> composeMaterialList = instance.GetComposeMaterialList(parentId);
		if (composeMaterialList == null || composeMaterialList.Count == 0)
		{
			return neededPoints;
		}
		int num = neededPoints;
		foreach (IComposeItemData item in composeMaterialList)
		{
			if (num <= 0)
			{
				break;
			}
			if (visited.Contains(item.ItemId))
			{
				continue;
			}
			visited.Add(item.ItemId);
			if (!IsItemInJumpGroup(item.ItemId))
			{
				continue;
			}
			Nullable itemJumpGroupConfig = instance3.GetItemJumpGroupConfig(item.ItemId);
			if (!itemJumpGroupConfig.HasValue)
			{
				continue;
			}
			RoleDevItemJumpGroup value = itemJumpGroupConfig.Value;
			if (value.SynthesisValue > 0)
			{
				int itemCountByConfigId = instance2.GetItemCountByConfigId(item.ItemId);
				int maxGiftExchangeCount = instance.GetMaxGiftExchangeCount(item.ItemId);
				int developRoleNeedItemCount = GetDevelopRoleNeedItemCount(item.ItemId);
				int num2 = Math.Max(0, itemCountByConfigId + maxGiftExchangeCount - developRoleNeedItemCount);
				value = itemJumpGroupConfig.Value;
				int num3 = Math.Min(num2 * value.SynthesisValue, num);
				num -= num3;
				if (num > 0)
				{
					num = BorrowSynthesisPointsFromMaterials(item.ItemId, num, visited);
				}
			}
		}
		return num;
	}

	public bool IsItemCanBeSupplemented(int itemId, int needCount)
	{
		return GetItemRequirementState(itemId, needCount) == EItemRequirementState.Supplement;
	}

	public int GetItemComposeChainSupplyCount(int itemId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		RoleDevConfig instance = RoleDevConfig.Instance;
		Nullable itemJumpGroupConfig = instance.GetItemJumpGroupConfig(itemId);
		if (itemJumpGroupConfig.HasValue)
		{
			RoleDevItemJumpGroup value = itemJumpGroupConfig.Value;
			if (value.SynthesisValue > 0)
			{
				ComposePopupModel instance2 = ComposePopupModel.Instance;
				InventoryModel instance3 = InventoryModel.Instance;
				HashSet<int> visited = new HashSet<int> { itemId };
				long totalAvailablePoints = 0L;
				AccumulateComposeChainPoints(itemId, visited, instance, instance2, instance3, ref totalAvailablePoints);
				long num = totalAvailablePoints;
				value = itemJumpGroupConfig.Value;
				return (int)(num / value.SynthesisValue);
			}
		}
		return 0;
	}

	private void AccumulateComposeChainPoints(int currentItemId, HashSet<int> visited, RoleDevConfig roleDevConfig, ComposePopupModel composePopupModel, InventoryModel inventoryModel, ref long totalAvailablePoints)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		List<IComposeItemData> composeMaterialList = composePopupModel.GetComposeMaterialList(currentItemId);
		if (composeMaterialList == null || composeMaterialList.Count == 0)
		{
			return;
		}
		foreach (IComposeItemData item in composeMaterialList)
		{
			if (visited.Contains(item.ItemId))
			{
				continue;
			}
			visited.Add(item.ItemId);
			if (IsItemInJumpGroup(item.ItemId))
			{
				Nullable itemJumpGroupConfig = roleDevConfig.GetItemJumpGroupConfig(item.ItemId);
				if (itemJumpGroupConfig.HasValue)
				{
					int itemCountByConfigId = inventoryModel.GetItemCountByConfigId(item.ItemId);
					int maxGiftExchangeCount = composePopupModel.GetMaxGiftExchangeCount(item.ItemId);
					long num = totalAvailablePoints;
					RoleDevItemJumpGroup value = itemJumpGroupConfig.Value;
					totalAvailablePoints = num + (long)value.SynthesisValue * (long)(itemCountByConfigId + maxGiftExchangeCount);
					AccumulateComposeChainPoints(item.ItemId, visited, roleDevConfig, composePopupModel, inventoryModel, ref totalAvailablePoints);
				}
			}
		}
	}

	public bool IsDevelopRoleNeedItem(int itemId)
	{
		return GetNeedItemCache().ContainsKey(itemId);
	}

	public bool IsDevelopRoleNeedItemCanBeSupplemented(int itemId)
	{
		if (!IsDevelopRoleNeedItem(itemId))
		{
			return false;
		}
		return IsItemCanBeSupplemented(itemId, GetDevelopRoleNeedItemCount(itemId));
	}

	public EItemRequirementState GetItemBelongingGroupRequirementState(int itemId)
	{
		RoleDevelopItemGroup roleDevelopItemGroup = BuildNeedItemGroupByItemId(itemId);
		if (roleDevelopItemGroup == null)
		{
			return EItemRequirementState.Satisfied;
		}
		return GetItemGroupRequirementState(roleDevelopItemGroup);
	}

	public bool IsItemBelongingGroupCanBeSupplemented(int itemId)
	{
		return GetItemBelongingGroupRequirementState(itemId) == EItemRequirementState.Supplement;
	}

	private RoleDevelopItemGroup? BuildNeedItemGroupByItemId(int itemId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		Nullable itemJumpGroupConfig = RoleDevConfig.Instance.GetItemJumpGroupConfig(itemId);
		if (!itemJumpGroupConfig.HasValue)
		{
			return null;
		}
		RoleDevItemJumpGroup value = itemJumpGroupConfig.Value;
		EItemMaterialType itemType = (EItemMaterialType)value.ItemType;
		if (!GetNeedItemGroupByTypeCache().TryGetValue(itemType, out RoleDevelopItemGroup value2))
		{
			return null;
		}
		value = itemJumpGroupConfig.Value;
		int subGroup = value.SubGroup;
		List<RoleDevelopNeedItem> list = new List<RoleDevelopNeedItem>();
		foreach (RoleDevelopNeedItem item in value2.Items)
		{
			Nullable itemJumpGroupConfig2 = RoleDevConfig.Instance.GetItemJumpGroupConfig(item.ItemId);
			if (itemJumpGroupConfig2.HasValue)
			{
				value = itemJumpGroupConfig2.Value;
				if (value.SubGroup == subGroup)
				{
					list.Add(item);
				}
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		return new RoleDevelopItemGroup
		{
			Type = itemType,
			Items = list
		};
	}

	private Dictionary<EItemMaterialType, RoleDevelopItemGroup> GetNeedItemGroupByTypeCache()
	{
		if (NeedItemGroupByTypeCache == null)
		{
			NeedItemGroupByTypeCache = BuildNeedItemGroupByTypeMap();
		}
		return NeedItemGroupByTypeCache;
	}

	private Dictionary<EItemMaterialType, RoleDevelopItemGroup> BuildNeedItemGroupByTypeMap()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<EItemMaterialType, RoleDevelopItemGroup> dictionary = new Dictionary<EItemMaterialType, RoleDevelopItemGroup>();
		foreach (KeyValuePair<int, int> item in GetNeedItemCache())
		{
			int key = item.Key;
			int value = item.Value;
			if (value <= 0)
			{
				continue;
			}
			Nullable itemJumpGroupConfig = RoleDevConfig.Instance.GetItemJumpGroupConfig(key);
			if (itemJumpGroupConfig.HasValue)
			{
				RoleDevItemJumpGroup value2 = itemJumpGroupConfig.Value;
				EItemMaterialType itemType = (EItemMaterialType)value2.ItemType;
				if (!dictionary.TryGetValue(itemType, out var value3))
				{
					value3 = (dictionary[itemType] = new RoleDevelopItemGroup
					{
						Type = itemType,
						Items = new List<RoleDevelopNeedItem>()
					});
				}
				value3.Items.Add(new RoleDevelopNeedItem
				{
					ItemId = key,
					Count = value
				});
			}
		}
		return dictionary;
	}

	public int GetDevelopRoleNeedItemCount(int itemId)
	{
		GetNeedItemCache().TryGetValue(itemId, out var value);
		return value;
	}

	public List<RoleDevelopNeedItem> GetAllDevelopRoleNeedItems()
	{
		List<RoleDevelopNeedItem> list = new List<RoleDevelopNeedItem>();
		foreach (KeyValuePair<int, int> item in GetNeedItemCache())
		{
			list.Add(new RoleDevelopNeedItem
			{
				ItemId = item.Key,
				Count = item.Value
			});
		}
		return list;
	}

	public List<RoleDevelopItemGroup> GetAllDevelopRoleNeedItemGroups()
	{
		return RoleDevelopUtil.BuildGroupItemDataByNeedItems(GetAllDevelopRoleNeedItems());
	}

	public EItemMaterialType? GetDevelopRoleItemMaterialType(int itemId)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		Nullable itemJumpGroupConfig = RoleDevConfig.Instance.GetItemJumpGroupConfig(itemId);
		if (!itemJumpGroupConfig.HasValue)
		{
			return null;
		}
		RoleDevItemJumpGroup value = itemJumpGroupConfig.Value;
		return (EItemMaterialType)value.ItemType;
	}

	public RoleDevelopSettlementJumpData CheckSettlementQuickJumpData(IReadOnlyList<RoleDevelopSettlementRewardItem> rewardItems, ERoleDevelopSettlementSourceDungeonType sourceDungeonType)
	{
		RoleDevelopSettlementJumpData roleDevelopSettlementJumpData = CreateEmptySettlementJumpData(sourceDungeonType);
		if (DevTargetRoleIdInternal == 0 || sourceDungeonType == ERoleDevelopSettlementSourceDungeonType.None || rewardItems.Count <= 0)
		{
			return roleDevelopSettlementJumpData;
		}
		string developRoleIconPath = GetDevelopRoleIconPath();
		if (string.IsNullOrEmpty(developRoleIconPath))
		{
			return roleDevelopSettlementJumpData;
		}
		roleDevelopSettlementJumpData.RoleId = DevTargetRoleIdInternal;
		roleDevelopSettlementJumpData.RoleIconPath = developRoleIconPath;
		foreach (RoleDevelopSettlementRewardItem rewardItem in rewardItems)
		{
			if (rewardItem == null || rewardItem.ItemId <= 0 || rewardItem.Count <= 0 || !IsDevelopRoleNeedItem(rewardItem.ItemId))
			{
				continue;
			}
			roleDevelopSettlementJumpData.MatchedItemIds.Add(rewardItem.ItemId);
			EItemMaterialType? developRoleItemMaterialType = GetDevelopRoleItemMaterialType(rewardItem.ItemId);
			if (!developRoleItemMaterialType.HasValue || developRoleItemMaterialType == EItemMaterialType.Drop || ((developRoleItemMaterialType == EItemMaterialType.RoleExp || developRoleItemMaterialType == EItemMaterialType.WeaponExp) && sourceDungeonType != ERoleDevelopSettlementSourceDungeonType.Simulation))
			{
				continue;
			}
			roleDevelopSettlementJumpData.NeedCheckItemIds.Add(rewardItem.ItemId);
			int developRoleNeedItemCount = GetDevelopRoleNeedItemCount(rewardItem.ItemId);
			if (InventoryModel.Instance.GetItemCountByConfigId(rewardItem.ItemId) + rewardItem.Count < developRoleNeedItemCount)
			{
				int needCount = Math.Max(0, developRoleNeedItemCount - rewardItem.Count);
				if (!IsItemCanBeSupplemented(rewardItem.ItemId, needCount))
				{
					return CreateEmptySettlementJumpData(sourceDungeonType);
				}
			}
		}
		roleDevelopSettlementJumpData.CanShow = roleDevelopSettlementJumpData.MatchedItemIds.Count > 0;
		return roleDevelopSettlementJumpData;
	}

	public int GetDevelopRoleHaveItemCount(int itemId)
	{
		return InventoryModel.Instance.GetItemCountByConfigId(itemId);
	}

	public (int HaveCount, int NeedCount) GetDevelopRoleHaveAndNeedCount(int itemId)
	{
		return (HaveCount: GetDevelopRoleHaveItemCount(itemId), NeedCount: GetDevelopRoleNeedItemCount(itemId));
	}

	public string GetDevelopRoleIconPath()
	{
		if (DevTargetRoleIdInternal == 0)
		{
			return "";
		}
		RoleDevelopData roleDevelopData = GetRoleDevelopData(DevTargetRoleIdInternal);
		if (roleDevelopData == null)
		{
			return "";
		}
		return roleDevelopData.GetDevelopRoleData().GetRoleIconPath();
	}

	public string GetDevelopRoleSmallIconPath()
	{
		if (DevTargetRoleIdInternal == 0)
		{
			return "";
		}
		RoleDevelopData roleDevelopData = GetRoleDevelopData(DevTargetRoleIdInternal);
		if (roleDevelopData == null)
		{
			return "";
		}
		return roleDevelopData.GetDevelopRoleData().GetRoleSmallIconPath();
	}

	public string GetDevelopRoleCircleIconPath()
	{
		if (DevTargetRoleIdInternal == 0)
		{
			return "";
		}
		RoleDevelopData roleDevelopData = GetRoleDevelopData(DevTargetRoleIdInternal);
		if (roleDevelopData == null)
		{
			return "";
		}
		return roleDevelopData.GetDevelopRoleData().GetRoleCircleIconPath();
	}

	public EItemRequirementState GetRoleExpItemRequirementState()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		RoleDevelopData roleDevelopData = GetRoleDevelopData(DevTargetRoleIdInternal);
		if (roleDevelopData == null)
		{
			return EItemRequirementState.NotSatisfied;
		}
		int roleUpgradeExp = roleDevelopData.GetProjectData().GetRoleUpgradeExp();
		if (roleUpgradeExp <= 0)
		{
			return EItemRequirementState.Satisfied;
		}
		RoleModel instance = RoleModel.Instance;
		InventoryModel instance2 = InventoryModel.Instance;
		ComposePopupModel instance3 = ComposePopupModel.Instance;
		ItemInfo[] roleCostExpList = instance.GetRoleCostExpList();
		int num = 0;
		int num2 = 0;
		ItemInfo[] array = roleCostExpList;
		for (int i = 0; i < array.Length; i++)
		{
			ItemInfo val = array[i];
			int valueOrDefault = instance.GetRoleExpItemExp(val.Id).GetValueOrDefault();
			num += valueOrDefault * instance2.GetCommonItemCount(val.Id);
			num2 += valueOrDefault * instance3.GetMaxGiftExchangeCount(val.Id);
		}
		if (num >= roleUpgradeExp)
		{
			return EItemRequirementState.Satisfied;
		}
		if (num + num2 >= roleUpgradeExp)
		{
			return EItemRequirementState.Supplement;
		}
		return EItemRequirementState.NotSatisfied;
	}

	public EItemRequirementState GetWeaponExpItemRequirementState()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		RoleDevelopData roleDevelopData = GetRoleDevelopData(DevTargetRoleIdInternal);
		if (roleDevelopData == null)
		{
			return EItemRequirementState.NotSatisfied;
		}
		int weaponUpgradeExp = roleDevelopData.GetProjectData().GetWeaponUpgradeExp();
		if (weaponUpgradeExp <= 0)
		{
			return EItemRequirementState.Satisfied;
		}
		InventoryModel instance = InventoryModel.Instance;
		ComposePopupModel instance2 = ComposePopupModel.Instance;
		WeaponModel instance3 = WeaponModel.Instance;
		List<ItemInfo> weaponExpItemConfigList = instance3.GetWeaponExpItemConfigList();
		int num = 0;
		int num2 = 0;
		foreach (ItemInfo item in weaponExpItemConfigList)
		{
			ItemInfo current = item;
			int weaponItemExp = instance3.GetWeaponItemExp(0, current.Id);
			num += weaponItemExp * instance.GetCommonItemCount(current.Id);
			num2 += weaponItemExp * instance2.GetMaxGiftExchangeCount(current.Id);
		}
		if (num >= weaponUpgradeExp)
		{
			return EItemRequirementState.Satisfied;
		}
		if (num + num2 >= weaponUpgradeExp)
		{
			return EItemRequirementState.Supplement;
		}
		return EItemRequirementState.NotSatisfied;
	}

	public EItemRequirementState GetExpItemRequirementState(int itemId)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		ItemInfo[] roleCostExpList = RoleModel.Instance.GetRoleCostExpList();
		for (int i = 0; i < roleCostExpList.Length; i++)
		{
			ItemInfo val = roleCostExpList[i];
			if (val.Id == itemId)
			{
				return GetRoleExpItemRequirementState();
			}
		}
		foreach (ItemInfo weaponExpItemConfig in WeaponModel.Instance.GetWeaponExpItemConfigList())
		{
			ItemInfo current = weaponExpItemConfig;
			if (current.Id == itemId)
			{
				return GetWeaponExpItemRequirementState();
			}
		}
		return EItemRequirementState.NotSatisfied;
	}

	public void InvalidateNeedItemCache()
	{
		NeedItemCache = null;
		NeedItemIdSetCache = null;
		NeedItemChainItemSet = null;
		NeedItemGroupByTypeCache = null;
		DeficitDetectionIdSetCache = null;
		ClearWorldDropTip();
		EventSystem.Instance.Emit(EEventName.RoleDevelopNeedItemsChanged);
	}

	private void InvalidateNeedItemCountCache()
	{
		NeedItemCache = null;
		NeedItemGroupByTypeCache = null;
		DeficitDetectionIdSetCache = null;
	}

	private void OnCommonItemCountAnyChange(int configId, int count)
	{
		if (DevTargetRoleIdInternal == 0 || (NeedItemChainItemSet == null && DeficitDetectionIdSetCache == null))
		{
			return;
		}
		bool flag = GetNeedItemChainItemSet().Contains(configId);
		bool num = NeedItemIdSetCache?.Contains(configId) ?? false;
		if (flag && IsExperienceItem(configId))
		{
			InvalidateNeedItemCountCache();
		}
		if (num | flag)
		{
			DeficitDetectionIdSetCache = null;
		}
		if (!WorldDropTipShownItemIds.Contains(configId) || !IsDevelopRoleNeedItem(configId))
		{
			return;
		}
		int developRoleNeedItemCount = GetDevelopRoleNeedItemCount(configId);
		if (count < developRoleNeedItemCount)
		{
			WorldDropTipShownItemIds.Remove(configId);
			return;
		}
		RoleDevelopItemGroup roleDevelopItemGroup = BuildNeedItemGroupByItemId(configId);
		if (roleDevelopItemGroup != null)
		{
			EItemRequirementState itemGroupRequirementState = GetItemGroupRequirementState(roleDevelopItemGroup);
			if (itemGroupRequirementState != EItemRequirementState.Satisfied && itemGroupRequirementState != EItemRequirementState.Supplement)
			{
				WorldDropTipShownItemIds.Remove(configId);
			}
		}
	}

	private bool IsExperienceItem(int configId)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (!IsItemInJumpGroup(configId))
		{
			return false;
		}
		Nullable itemJumpGroupConfig = RoleDevConfig.Instance.GetItemJumpGroupConfig(configId);
		if (!itemJumpGroupConfig.HasValue)
		{
			return false;
		}
		RoleDevItemJumpGroup value = itemJumpGroupConfig.Value;
		EItemMaterialType itemType = (EItemMaterialType)value.ItemType;
		if (itemType != EItemMaterialType.RoleExp)
		{
			return itemType == EItemMaterialType.WeaponExp;
		}
		return true;
	}

	private void OnItemRewardNotify(ItemRewardNotify notify)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (notify == null || DevTargetRoleIdInternal == 0)
		{
			return;
		}
		Dictionary<int, int> dictionary = AggregateRewardItemCounts(notify);
		if (dictionary.Count <= 0)
		{
			return;
		}
		RoleDevConfig instance = RoleDevConfig.Instance;
		if (instance == null)
		{
			return;
		}
		Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
		int? num = null;
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			int key = item.Key;
			int value = item.Value;
			if (!IsDevelopRoleNeedItem(key))
			{
				continue;
			}
			Nullable itemJumpGroupConfig = instance.GetItemJumpGroupConfig(key);
			if (!itemJumpGroupConfig.HasValue)
			{
				continue;
			}
			RoleDevItemJumpGroup value2 = itemJumpGroupConfig.Value;
			EItemMaterialType itemType = (EItemMaterialType)value2.ItemType;
			if (itemType == EItemMaterialType.Map || itemType == EItemMaterialType.Drop)
			{
				dictionary2[key] = value;
				if (!num.HasValue)
				{
					num = key;
				}
			}
		}
		if (num.HasValue)
		{
			HandleDropTypeReward(num.Value, dictionary2);
		}
	}

	private Dictionary<int, int> AggregateRewardItemCounts(ItemRewardNotify notify)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		MapField<int, RewardItemInfoList> rewardItems = notify.RewardItems;
		if (rewardItems == null)
		{
			return dictionary;
		}
		RewardItemInfoList val = default;
		foreach (int key in rewardItems.Keys)
		{
			if (!rewardItems.TryGetValue(key, ref val) || val == null)
			{
				continue;
			}
			RepeatedField<RewardItemInfo> itemList = val.ItemList;
			if (itemList == null)
			{
				continue;
			}
			foreach (RewardItemInfo item in itemList)
			{
				int itemId = item.ItemId;
				int count = item.Count;
				if (itemId > 0 && count > 0)
				{
					dictionary[itemId] = dictionary.GetValueOrDefault(itemId, 0) + count;
				}
			}
		}
		return dictionary;
	}

	private void HandleDropTypeReward(int representativeItemId, Dictionary<int, int> dropExcludeMap)
	{
		RoleDevelopItemGroup roleDevelopItemGroup = BuildNeedItemGroupByItemId(representativeItemId);
		if (roleDevelopItemGroup != null)
		{
			EItemRequirementState itemGroupRequirementState = GetItemGroupRequirementState(roleDevelopItemGroup, dropExcludeMap);
			EItemRequirementState itemGroupRequirementState2 = GetItemGroupRequirementState(roleDevelopItemGroup);
			if (!Enough(itemGroupRequirementState) && Enough(itemGroupRequirementState2))
			{
				ShowDropEnoughTip(representativeItemId);
			}
		}
		static bool Enough(EItemRequirementState s)
		{
			if (s != EItemRequirementState.Satisfied)
			{
				return s == EItemRequirementState.Supplement;
			}
			return true;
		}
	}

	private void ShowDropEnoughTip(int itemId)
	{
		int? dropPromptDisplayItemId = GetDropPromptDisplayItemId(itemId);
		if (dropPromptDisplayItemId.HasValue)
		{
			RoleDevelopWorldDropEnoughTipsController.TryShow(itemId, dropPromptDisplayItemId.Value);
		}
	}

	private int? GetDropPromptDisplayItemId(int itemId)
	{
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		ComposePopupModel instance = ComposePopupModel.Instance;
		CSharpScript.Game.Module.Item.ItemConfig instance2 = CSharpScript.Game.Module.Item.ItemConfig.Instance;
		HashSet<int> hashSet = new HashSet<int> { itemId };
		Queue<int> val = new Queue<int>(4);
		val.Push(itemId);
		while (val.Size > 0)
		{
			int itemId2 = val.Pop();
			List<IComposeItemData> composeMaterialList = instance.GetComposeMaterialList(itemId2);
			if (composeMaterialList == null || composeMaterialList.Count == 0)
			{
				continue;
			}
			foreach (IComposeItemData item in composeMaterialList)
			{
				int itemId3 = item.ItemId;
				if (itemId3 != 0 && !hashSet.Contains(itemId3))
				{
					hashSet.Add(itemId3);
					val.Push(itemId3);
				}
			}
		}
		if (hashSet.Count < 2)
		{
			return itemId;
		}
		InventoryDefine.EQuality eQuality = ((WorldLevelModel.Instance.OriginWorldLevel > 5) ? InventoryDefine.EQuality.Orange : InventoryDefine.EQuality.Purple);
		foreach (int item2 in hashSet)
		{
			Nullable config = instance2.GetConfig(item2);
			int num;
			if (!config.HasValue)
			{
				num = 0;
			}
			else
			{
				ItemInfo valueOrDefault = config.GetValueOrDefault();
				num = valueOrDefault.QualityId;
			}
			if (num == (int)eQuality)
			{
				return item2;
			}
		}
		return itemId;
	}

	public bool EnqueueWorldDropTip(int itemId, int displayItemId)
	{
		if (WorldDropTipShownItemIds.Contains(itemId))
		{
			return false;
		}
		WorldDropTipShownItemIds.Add(itemId);
		WorldDropTipQueue.Add(new RoleDevelopWorldDropTipEntry
		{
			ItemId = itemId,
			DisplayItemId = displayItemId
		});
		return true;
	}

	public bool AdvanceWorldDropTipToNext()
	{
		if (WorldDropTipQueue.Count <= 0)
		{
			WorldDropTipCurrentEntry = null;
			IsWorldDropTipShowing = false;
			return false;
		}
		WorldDropTipCurrentEntry = WorldDropTipQueue[0];
		WorldDropTipQueue.RemoveAt(0);
		IsWorldDropTipShowing = true;
		return true;
	}

	public RoleDevelopWorldDropTipEntry? GetWorldDropTipCurrentEntry()
	{
		return WorldDropTipCurrentEntry;
	}

	public bool HasPendingWorldDropTip()
	{
		return WorldDropTipQueue.Count > 0;
	}

	public void ClearWorldDropTip()
	{
		WorldDropTipQueue.Clear();
		WorldDropTipShownItemIds.Clear();
		WorldDropTipCurrentEntry = null;
		IsWorldDropTipShowing = false;
	}

	public void PrebuildNeedItemCaches()
	{
		if (DevTargetRoleIdInternal != 0 && (NeedItemCache == null || NeedItemChainItemSet == null))
		{
			BuildNeedItemCaches();
		}
	}

	private Dictionary<int, int> GetNeedItemCache()
	{
		if (NeedItemCache == null)
		{
			BuildNeedItemCaches();
		}
		return NeedItemCache;
	}

	public HashSet<int> GetNeedItemChainItemSet()
	{
		if (NeedItemChainItemSet == null)
		{
			BuildNeedItemCaches();
		}
		return NeedItemChainItemSet;
	}

	public int GetRoleLevelUpExpCached(int levelConsumeId, int level)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (RoleLevelUpExpCache.TryGetValue((levelConsumeId, level), out var value))
		{
			return value;
		}
		Nullable roleLevelConsume = RoleConfig.Instance.GetRoleLevelConsume(levelConsumeId, level);
		int num;
		if (!roleLevelConsume.HasValue)
		{
			num = 1;
		}
		else
		{
			RoleLevelConsume value2 = roleLevelConsume.Value;
			num = value2.ExpCount;
		}
		value = num;
		RoleLevelUpExpCache[(levelConsumeId, level)] = value;
		return value;
	}

	public IReadOnlyList<(int ItemId, int Count)> GetSkillTreeConsumeCached(int skillNodeId, int level)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (SkillTreeConsumeCache.TryGetValue((skillNodeId, level), out List<(int, int)> value))
		{
			return value;
		}
		value = new List<(int, int)>();
		foreach (Nullable item in RoleSkillConfig.Instance.GetRoleSkillTreeConsume(skillNodeId, level))
		{
			List<(int, int)> list = value;
			DicIntInt value2 = item.Value;
			int key = value2.Key;
			value2 = item.Value;
			list.Add((key, value2.Value));
		}
		SkillTreeConsumeCache[(skillNodeId, level)] = value;
		return value;
	}

	private Dictionary<EItemMaterialType, List<int>> GetItemIdsByMaterialType()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (ItemIdsByMaterialTypeCache != null)
		{
			return ItemIdsByMaterialTypeCache;
		}
		Dictionary<EItemMaterialType, List<int>> dictionary = new Dictionary<EItemMaterialType, List<int>>();
		ItemJumpGroupItemIdSet.Clear();
		IReadOnlyList<RoleDevItemJumpGroup> allItemJumpGroupConfigs = RoleDevConfig.Instance.GetAllItemJumpGroupConfigs();
		if (allItemJumpGroupConfigs != null)
		{
			foreach (RoleDevItemJumpGroup item in allItemJumpGroupConfigs)
			{
				RoleDevItemJumpGroup current = item;
				ItemJumpGroupItemIdSet.Add(current.ItemId);
				EItemMaterialType itemType = (EItemMaterialType)current.ItemType;
				if (!dictionary.TryGetValue(itemType, out var value))
				{
					value = (dictionary[itemType] = new List<int>());
				}
				value.Add(current.ItemId);
			}
		}
		ItemIdsByMaterialTypeCache = dictionary;
		return dictionary;
	}

	private bool IsItemInJumpGroup(int itemId)
	{
		GetItemIdsByMaterialType();
		return ItemJumpGroupItemIdSet.Contains(itemId);
	}

	private void BuildNeedItemCaches()
	{
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		bool flag = NeedItemChainItemSet == null;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		RoleDevelopData roleDevelopData = GetRoleDevelopData(DevTargetRoleIdInternal);
		if (roleDevelopData == null)
		{
			NeedItemCache = dictionary;
			if (NeedItemIdSetCache == null)
			{
				NeedItemIdSetCache = new HashSet<int>();
			}
			NeedItemIdSetCache.Clear();
			if (flag)
			{
				NeedItemChainItemSet = new HashSet<int>();
			}
			return;
		}
		RoleDevelopProjectBaseData projectData = roleDevelopData.GetProjectData();
		foreach (List<RoleDevelopNeedItem> item in new List<List<RoleDevelopNeedItem>>
		{
			projectData.GetRoleUpgradeNeedItems(),
			projectData.GetRoleBreachNeedItems(),
			projectData.GetWeaponUpgradeNeedItems(),
			projectData.GetWeaponBreachNeedItems(),
			projectData.GetSkillPlanNeedItems()
		})
		{
			foreach (RoleDevelopNeedItem item2 in item)
			{
				if (!RoleDevelopUtil.IsUnknownItem(item2.ItemId))
				{
					dictionary.TryGetValue(item2.ItemId, out var value);
					dictionary[item2.ItemId] = value + item2.Count;
				}
			}
		}
		NeedItemCache = dictionary;
		if (NeedItemIdSetCache == null)
		{
			NeedItemIdSetCache = new HashSet<int>();
		}
		NeedItemIdSetCache.Clear();
		foreach (int key in dictionary.Keys)
		{
			NeedItemIdSetCache.Add(key);
		}
		if (!flag)
		{
			return;
		}
		ComposePopupModel instance = ComposePopupModel.Instance;
		ItemAccessedFromGiftPathConfig instance2 = ItemAccessedFromGiftPathConfig.Instance;
		RoleDevConfig instance3 = RoleDevConfig.Instance;
		HashSet<int> hashSet = new HashSet<int>(dictionary.Keys);
		HashSet<int> hashSet2 = new HashSet<int>();
		Queue<int> val = new Queue<int>(4);
		foreach (int key2 in dictionary.Keys)
		{
			val.Push(key2);
		}
		HashSet<EItemMaterialType> hashSet3 = new HashSet<EItemMaterialType>();
		foreach (int key3 in dictionary.Keys)
		{
			Nullable itemJumpGroupConfig = instance3.GetItemJumpGroupConfig(key3);
			if (itemJumpGroupConfig.HasValue)
			{
				RoleDevItemJumpGroup value2 = itemJumpGroupConfig.Value;
				EItemMaterialType itemType = (EItemMaterialType)value2.ItemType;
				if (itemType == EItemMaterialType.RoleExp || itemType == EItemMaterialType.WeaponExp)
				{
					hashSet3.Add(itemType);
				}
			}
		}
		if (hashSet3.Count > 0)
		{
			Dictionary<EItemMaterialType, List<int>> itemIdsByMaterialType = GetItemIdsByMaterialType();
			foreach (EItemMaterialType item3 in hashSet3)
			{
				if (!itemIdsByMaterialType.TryGetValue(item3, out var value3))
				{
					continue;
				}
				foreach (int item4 in value3)
				{
					hashSet2.Add(item4);
					if (hashSet.Add(item4))
					{
						val.Push(item4);
					}
				}
			}
		}
		while (!val.Empty)
		{
			int num = val.Pop();
			List<IComposeItemData> composeMaterialList = instance.GetComposeMaterialList(num);
			if (composeMaterialList != null)
			{
				foreach (IComposeItemData item5 in composeMaterialList)
				{
					if (hashSet.Add(item5.ItemId))
					{
						hashSet2.Add(item5.ItemId);
						val.Push(item5.ItemId);
					}
				}
			}
			foreach (int item6 in instance2.GetGiftItemGroupById(num, ignoreNotExistError: true))
			{
				if (hashSet.Add(item6))
				{
					hashSet2.Add(item6);
					val.Push(item6);
				}
			}
		}
		NeedItemChainItemSet = hashSet2;
	}

	public HashSet<int> GetDevelopRoleDeficitDetectionIdSet()
	{
		if (DeficitDetectionIdSetCache == null)
		{
			DeficitDetectionIdSetCache = BuildDeficitDetectionIdSet();
		}
		HashSet<int> hashSet = new HashSet<int>(DeficitDetectionIdSetCache);
		foreach (int item in BuildPhantomPlanDetectionIdSet())
		{
			hashSet.Add(item);
		}
		return hashSet;
	}

	public int GetDevelopRoleNeedItemDeficitCount(int itemId)
	{
		int developRoleNeedItemCount = GetDevelopRoleNeedItemCount(itemId);
		int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(itemId);
		return Math.Max(0, developRoleNeedItemCount - itemCountByConfigId);
	}

	private HashSet<int> BuildDeficitDetectionIdSet()
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		HashSet<int> hashSet = new HashSet<int>();
		if (DevTargetRoleIdInternal == 0)
		{
			return hashSet;
		}
		RoleDevConfig instance = RoleDevConfig.Instance;
		foreach (KeyValuePair<int, int> item in GetNeedItemCache())
		{
			int key = item.Key;
			int value = item.Value;
			if (RoleDevelopUtil.IsUnknownItem(key) || InventoryModel.Instance.GetItemCountByConfigId(key) >= value)
			{
				continue;
			}
			Nullable itemJumpGroupConfig = instance.GetItemJumpGroupConfig(key);
			if (!itemJumpGroupConfig.HasValue)
			{
				continue;
			}
			RoleDevItemJumpGroup value2 = itemJumpGroupConfig.Value;
			int itemType = value2.ItemType;
			if (itemType < 1 || itemType > 5)
			{
				continue;
			}
			value2 = itemJumpGroupConfig.Value;
			int detectionType = value2.DetectionType;
			if (detectionType != 1 && detectionType != 2)
			{
				continue;
			}
			value2 = itemJumpGroupConfig.Value;
			int detectionIDLength = value2.DetectionIDLength;
			if (detectionIDLength <= 0)
			{
				continue;
			}
			for (int i = 0; i < detectionIDLength; i++)
			{
				value2 = itemJumpGroupConfig.Value;
				int num = value2.DetectionID(i);
				if (num != 0)
				{
					hashSet.Add(num);
				}
			}
		}
		return hashSet;
	}

	private HashSet<int> BuildPhantomPlanDetectionIdSet()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		HashSet<int> hashSet = new HashSet<int>();
		if (DevTargetRoleIdInternal == 0)
		{
			return hashSet;
		}
		RoleDevConfig instance = RoleDevConfig.Instance;
		foreach (int defaultRecommendFetterGroupId in RoleDevelopUtil.GetDefaultRecommendFetterGroupIdList(DevTargetRoleIdInternal))
		{
			Nullable phantomJumpGroupConfig = instance.GetPhantomJumpGroupConfig(defaultRecommendFetterGroupId);
			if (!phantomJumpGroupConfig.HasValue)
			{
				continue;
			}
			RoleDevPhantomJumpGroup value = phantomJumpGroupConfig.Value;
			Span<int> phantomJumpIdBytes = value.GetPhantomJumpIdBytes();
			for (int i = 0; i < phantomJumpIdBytes.Length; i++)
			{
				int num = phantomJumpIdBytes[i];
				if (num != 0)
				{
					hashSet.Add(num);
				}
			}
		}
		return hashSet;
	}

	private RoleDevelopSettlementJumpData CreateEmptySettlementJumpData(ERoleDevelopSettlementSourceDungeonType sourceDungeonType)
	{
		return new RoleDevelopSettlementJumpData
		{
			CanShow = false,
			RoleId = 0,
			RoleIconPath = "",
			MatchedItemIds = new List<int>(),
			NeedCheckItemIds = new List<int>(),
			SourceDungeonType = sourceDungeonType
		};
	}

	public static RoleDevelopModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new RoleDevelopModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RoleDevelopModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
