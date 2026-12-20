using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using CSharpScript.Game.Ui;
using Google.Protobuf.Collections;

[Model(0)]
public class MotorcycleDevelopModel : ModelBase
{
	private int LastLevel = -1;

	private int LastExp = -1;

	private int DailyLimitExp;

	private int DailyLimitMaxExp;

	private bool IsFirstDailyExpLimit;

	private int CurLevel = 1;

	private int CurExp;

	private int CurRewardedMaxLv;

	private ILevelUpViewViedData? CacheLvUpData;

	private readonly string ModifierHandle = "MotorLevel";

	private int CurTreeType;

	private int SelectedTreeType;

	private readonly List<int> UnlockTreeTypeList = new List<int>();

	public Dictionary<int, MotorTechTreeNode> TechNodeMap = new Dictionary<int, MotorTechTreeNode>();

	public Dictionary<long, int> DamgeIdToSkillLevel = new Dictionary<long, int>();

	private readonly Dictionary<int, int> TaskRewardMap = new Dictionary<int, int>();

	private readonly Dictionary<int, MotorTechTaskNode> TaskNodeMap = new Dictionary<int, MotorTechTaskNode>();

	private TimerHandle? SwitchTechTreeLockTimerId;

	private static MotorcycleDevelopModel? _Instance;

	public static MotorcycleDevelopModel Instance => _Instance;

	public void UpdateMotorInfo(MotorPb data)
	{
		CurLevel = data.MotorLevel;
		CurExp = data.MotorExp;
		CurRewardedMaxLv = data.MotorRewardedLvMax;
		DailyLimitExp = data.MotorExpLimitGainDaily;
		DailyLimitMaxExp = data.MotorExpMonsterDropDailyLimit;
		CurTreeType = data.TreeInUse;
		IsFirstDailyExpLimit = LocalStorage.GetPlayer(ELocalStoragePlayerKey.MotorDevelopIsFirstDailyExpLimit, defaultValue: false);
		if (LastLevel == -1)
		{
			LastLevel = CurLevel;
		}
		if (LastExp == -1)
		{
			LastExp = CurExp;
		}
		UpdateTechTree((IReadOnlyList<MotorTechOneTreePb>)data.UnlockedTree);
		UpdateAllTreeTask((IReadOnlyList<MotorTaskTreePb>)data.TaskTrees);
		UpdateMotorLevelEffect();
	}

	protected override bool OnClear()
	{
		RemoveSwitchTechTreeLockTimer();
		return true;
	}

	public List<UiDynamicTab> GetMotorTabList()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		List<UiDynamicTab> viewTabList = DynamicTabConfig.Instance.GetViewTabList(EUiViewName.MotorcycleRootView);
		int count = viewTabList.Count;
		List<UiDynamicTab> list = new List<UiDynamicTab>();
		for (int i = 0; i < count; i++)
		{
			UiDynamicTab item = viewTabList[i];
			if (FunctionModel.Instance.IsOpen(item.FunctionId))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public int GetLastLevel()
	{
		return LastLevel;
	}

	public int GetLastExp()
	{
		return LastExp;
	}

	public int GetCurLevel()
	{
		return CurLevel;
	}

	public int GetCurExp()
	{
		return CurExp;
	}

	public int GetCurRewardedMaxLv()
	{
		return CurRewardedMaxLv;
	}

	public float GetAttrValueByType(int attrType, int level)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		float result = 0f;
		int curWorldLevel = WorldLevelModel.Instance.CurWorldLevel;
		Nullable motorLevelConfig = MotorConfig.Instance.GetMotorLevelConfig(level);
		if (motorLevelConfig.HasValue)
		{
			MotorLvl value = motorLevelConfig.Value;
			int? worldLv2Attack = value.GetWorldLv2Attack(curWorldLevel);
			value = motorLevelConfig.Value;
			int? worldLv2MotorShield = value.GetWorldLv2MotorShield(curWorldLevel);
			switch (attrType)
			{
			case 3:
				result = (worldLv2Attack.HasValue ? worldLv2Attack.Value : 0);
				break;
			case 1:
				value = motorLevelConfig.Value;
				result = value.Speed;
				break;
			case 5:
				value = motorLevelConfig.Value;
				result = value.NitrogenSpeedValue;
				break;
			case 2:
				value = motorLevelConfig.Value;
				result = value.NitrogenValue;
				break;
			case 7:
				value = motorLevelConfig.Value;
				result = value.NitrogenRecoverRate;
				break;
			case 8:
				value = motorLevelConfig.Value;
				result = value.NitrogenRecoverCoolDown;
				break;
			case 6:
				value = motorLevelConfig.Value;
				result = value.NitrogenConsumeRate;
				break;
			case 9:
				value = motorLevelConfig.Value;
				result = value.MotorInitialShieldRate;
				break;
			case 4:
				result = (worldLv2MotorShield.HasValue ? worldLv2MotorShield.Value : 0);
				break;
			case 10:
				value = motorLevelConfig.Value;
				result = value.MotorShieldRecoverRate;
				break;
			case 11:
				value = motorLevelConfig.Value;
				result = value.MotorShieldCoolDown;
				break;
			case 12:
				value = motorLevelConfig.Value;
				result = value.SoaringEnergy;
				break;
			}
		}
		return result;
	}

	public int GetNextLevelExp()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<MotorLvl> allMotorLevelList = MotorConfig.Instance.GetAllMotorLevelList();
		int level = Math.Min(CurLevel + 1, allMotorLevelList.Count);
		int result = 0;
		Nullable motorLevelConfig = MotorConfig.Instance.GetMotorLevelConfig(level);
		if (motorLevelConfig.HasValue)
		{
			MotorLvl value = motorLevelConfig.Value;
			result = value.Exp;
		}
		return result;
	}

	public List<TItem> GetPreviewRewardByLevel(int level)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		List<TItem> list = new List<TItem>();
		Nullable motorLevelConfig = MotorConfig.Instance.GetMotorLevelConfig(level);
		if (motorLevelConfig.HasValue)
		{
			MotorLvl value = motorLevelConfig.Value;
			list = GetPreviewReward(value.RewardId);
		}
		list.Sort((TItem a, TItem b) =>
		{
			int itemId = a.ItemData.ItemId;
			int itemId2 = b.ItemData.ItemId;
			ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(itemId);
			ItemConfig itemConfigData2 = InventoryConfig.Instance.GetItemConfigData(itemId2);
			int num = itemConfigData?.QualityId ?? 0;
			int num2 = itemConfigData2?.QualityId ?? 0;
			return (num != num2) ? (num2 - num) : (itemId - itemId2);
		});
		return list;
	}

	public List<TItem> GetAllPreviewReward()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		List<TItem> list = new List<TItem>();
		IReadOnlyList<MotorLvl> allMotorLevelList = MotorConfig.Instance.GetAllMotorLevelList();
		Dictionary<int, TItem> dictionary = new Dictionary<int, TItem>();
		foreach (MotorLvl item in allMotorLevelList)
		{
			MotorLvl current = item;
			int rewardId = current.RewardId;
			if (rewardId == 0)
			{
				continue;
			}
			Nullable dropPackage = RewardConfig.Instance.GetDropPackage(rewardId);
			object obj;
			if (!dropPackage.HasValue)
			{
				obj = null;
			}
			else
			{
				DropPackage valueOrDefault = dropPackage.GetValueOrDefault();
				obj = valueOrDefault.DropPreview();
			}
			Dictionary<int, int> dictionary2 = (Dictionary<int, int>)obj;
			if (dictionary2 == null)
			{
				continue;
			}
			foreach (KeyValuePair<int, int> item2 in dictionary2)
			{
				int key = item2.Key;
				int value = item2.Value;
				if (!dictionary.TryGetValue(key, out var value2))
				{
					value2 = (dictionary[key] = new TItem
					{
						ItemData = new InventoryDefine.GetItemData(key, 0),
						Count = value
					});
				}
				else
				{
					value2.Count += value;
					dictionary[key] = value2;
				}
			}
		}
		foreach (KeyValuePair<int, TItem> item3 in dictionary)
		{
			list.Add(item3.Value);
		}
		list.Sort((TItem a, TItem b) =>
		{
			int itemId = a.ItemData.ItemId;
			int itemId2 = b.ItemData.ItemId;
			ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(itemId);
			ItemConfig itemConfigData2 = InventoryConfig.Instance.GetItemConfigData(itemId2);
			int num = itemConfigData?.QualityId ?? 0;
			int num2 = itemConfigData2?.QualityId ?? 0;
			return (num != num2) ? (num2 - num) : (itemId - itemId2);
		});
		return list;
	}

	public List<TItem> GetPreviewReward(int dropId)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		List<TItem> list = new List<TItem>();
		if (dropId == 0)
		{
			return list;
		}
		Nullable dropPackage = RewardConfig.Instance.GetDropPackage(dropId);
		object obj;
		if (!dropPackage.HasValue)
		{
			obj = null;
		}
		else
		{
			DropPackage valueOrDefault = dropPackage.GetValueOrDefault();
			obj = valueOrDefault.DropPreview();
		}
		Dictionary<int, int> dictionary = (Dictionary<int, int>)obj;
		if (dictionary == null)
		{
			return list;
		}
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			int key = item2.Key;
			int value = item2.Value;
			TItem item = new TItem
			{
				ItemData = new InventoryDefine.GetItemData(key, 0),
				Count = value
			};
			list.Add(item);
		}
		return list;
	}

	public bool IsDailyExpToLimit()
	{
		if (DailyLimitMaxExp > 0)
		{
			return DailyLimitExp >= DailyLimitMaxExp;
		}
		return false;
	}

	public void UpdateMotorExpAndLevel(MotorExpAddNotify data)
	{
		CurExp = data.CurExp;
		CurLevel = data.CurLevel;
		DailyLimitExp = data.MotorExpLimitGainDaily;
		DailyLimitMaxExp = data.MotorExpMonsterDropDailyLimit;
		UpdateMotorLevelEffect();
	}

	public void UpdateMotorRewardedMaxLevel(MotorLevelOneKeyRewardResponse data)
	{
		CurRewardedMaxLv = data.MotorRewardedLvMax;
	}

	public void CheckMotorExpChange()
	{
		if (LastLevel < CurLevel)
		{
			SetLevelUp(LastLevel, CurLevel, CurExp, LastExp);
			LastLevel = CurLevel;
		}
		LastExp = CurExp;
		if (DailyLimitExp == 0)
		{
			IsFirstDailyExpLimit = false;
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.MotorDevelopIsFirstDailyExpLimit, value: false);
		}
		if (IsDailyExpToLimit() && !IsFirstDailyExpLimit)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("MotorBike_ExpLimit_Tips");
			IsFirstDailyExpLimit = true;
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.MotorDevelopIsFirstDailyExpLimit, value: true);
		}
	}

	public void SetExpChange(int currentLevel, int currentExp, int lastExp, int maxExp, int differenceExp)
	{
		LevelUpViewViedData data = new LevelUpViewViedData
		{
			AddExp = true,
			PreLevel = currentLevel,
			PreExp = lastExp,
			CurLevel = currentLevel,
			CurExp = currentExp
		};
		TryOpenLevelUpView(data);
	}

	public void SetLevelUp(int lastLevel, int currentLevel, int currentExp, int lastExp)
	{
		LevelUpViewViedData data = new LevelUpViewViedData
		{
			AddExp = true,
			PreLevel = lastLevel,
			PreExp = lastExp,
			CurLevel = currentLevel,
			CurExp = currentExp
		};
		TryOpenLevelUpView(data);
	}

	private void RefreshCacheData(ILevelUpViewViedData data)
	{
		if (CacheLvUpData != null)
		{
			if (data.AddExp)
			{
				CacheLvUpData.AddExp = data.AddExp;
			}
			if (data.PreLevel < CacheLvUpData.PreLevel)
			{
				CacheLvUpData.PreLevel = data.PreLevel;
				CacheLvUpData.PreExp = data.PreExp;
			}
			else if (data.PreLevel == CacheLvUpData.PreLevel && data.PreExp <= CacheLvUpData.PreExp)
			{
				CacheLvUpData.PreExp = data.PreExp;
			}
			if (data.CurLevel > CacheLvUpData.CurLevel)
			{
				CacheLvUpData.CurLevel = data.CurLevel;
				CacheLvUpData.CurExp = data.CurExp;
			}
			else if (data.CurLevel == CacheLvUpData.CurLevel && data.CurExp >= CacheLvUpData.CurExp)
			{
				CacheLvUpData.CurExp = data.CurExp;
			}
		}
	}

	private void TryOpenLevelUpView(ILevelUpViewViedData data)
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.MotorcycleLevelUpView) && CacheLvUpData != null)
		{
			RefreshCacheData(data);
			return;
		}
		CacheLvUpData = data;
		if (UiManager.Instance.GetViewByName(EUiViewName.MotorcycleLevelUpView) == null)
		{
			UiManager.Instance.OpenView(EUiViewName.MotorcycleLevelUpView, CacheLvUpData);
		}
	}

	public ILevelUpViewViedData GetCacheData()
	{
		return CacheLvUpData;
	}

	public void ClearCacheData()
	{
		CacheLvUpData = null;
	}

	public void UpdateMotorLevelEffect()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		Nullable motorLevelConfig = MotorConfig.Instance.GetMotorLevelConfig(CurLevel);
		if (!motorLevelConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)246, (ELogAuthor)86, "无效的等级", new ReadOnlySpan<(string, object)>(("Level", (object)CurLevel)));
			return;
		}
		FormationAttributeController instance = FormationAttributeController.Instance;
		string modifierHandle = ModifierHandle;
		MotorLvl value = motorLevelConfig.Value;
		instance.AddSpeedModifier(modifierHandle, EFormationAttributeId.MotorcycleStrength, EModifierType.Override, value.NitrogenRecoverRate, 0);
	}

	public bool RedDotHasLevelUpReward()
	{
		return CurRewardedMaxLv < CurLevel;
	}

	private void InitTechNodes()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (TechNodeMap.Count > 0)
		{
			return;
		}
		int[] allMotorTreeIds = MotorConfig.Instance.GetAllMotorTreeIds();
		foreach (int treeType in allMotorTreeIds)
		{
			foreach (MotorTech motorTechConfig in MotorConfig.Instance.GetMotorTechConfigList(treeType))
			{
				MotorTech current = motorTechConfig;
				MotorTechTreeNode value = new MotorTechTreeNode(current.Id, current.TreeType, current.PreNode());
				TechNodeMap[current.Id] = value;
			}
		}
	}

	public void UpdateCurTreeType(int treeType)
	{
		CurTreeType = treeType;
	}

	public void UpdateSelectedTreeType(int treeType)
	{
		SelectedTreeType = treeType;
	}

	public void UpdateDamgeIdToSkillLevel(int nodeId, int preLevel, int newLevel)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		if (preLevel == newLevel)
		{
			return;
		}
		MotorEffect value;
		long[] damageIdListArray;
		if (preLevel > 0)
		{
			Nullable val = GetnodeEffectConfig(nodeId, preLevel);
			if (val.HasValue)
			{
				value = val.Value;
				damageIdListArray = value.GetDamageIdListArray();
				foreach (long key in damageIdListArray)
				{
					DamgeIdToSkillLevel.Remove(key);
				}
			}
		}
		if (newLevel <= 0)
		{
			return;
		}
		Nullable val2 = GetnodeEffectConfig(nodeId, newLevel);
		if (!val2.HasValue)
		{
			return;
		}
		value = val2.Value;
		if (value.DamageIdListLength <= 0)
		{
			return;
		}
		value = val2.Value;
		damageIdListArray = value.GetDamageIdListArray();
		foreach (long num in damageIdListArray)
		{
			if (DamgeIdToSkillLevel.ContainsKey(num))
			{
				Log.Instance.Error((ELogModule)246, (ELogAuthor)86, "重复的结算ID", new ReadOnlySpan<(string, object)>(("ID", (object)num)));
				continue;
			}
			Dictionary<long, int> damgeIdToSkillLevel = DamgeIdToSkillLevel;
			value = val2.Value;
			damgeIdToSkillLevel[num] = value.SkillLevel;
		}
	}

	public void UpdateTechNodeList(MotorTechPb[] data)
	{
		foreach (MotorTechPb val in data)
		{
			if (TechNodeMap.TryGetValue(val.Id, out MotorTechTreeNode value))
			{
				UpdateDamgeIdToSkillLevel(val.Id, value.NodeLevel, val.Level);
				value.NodeLevel = val.Level;
				value.CurrentValue = val.Current;
				value.TargetValue = val.Target;
				if (val.Unlock)
				{
					value.Status = ((val.Level >= 1) ? EMotorTechTreeNodeStatus.Activated : EMotorTechTreeNodeStatus.CanUnlock);
				}
			}
		}
	}

	public void UpdateOneTechTree(MotorTechOneTreePb data)
	{
		RepeatedField<MotorTechPb> tech = data.Tech;
		InitTechNodes();
		foreach (MotorTechPb item in tech)
		{
			if (TechNodeMap.TryGetValue(item.Id, out MotorTechTreeNode value))
			{
				UpdateDamgeIdToSkillLevel(item.Id, value.NodeLevel, item.Level);
				value.NodeLevel = item.Level;
				value.CurrentValue = item.Current;
				value.TargetValue = item.Target;
				if (item.Unlock)
				{
					value.Status = ((item.Level >= 1) ? EMotorTechTreeNodeStatus.Activated : EMotorTechTreeNodeStatus.CanUnlock);
				}
			}
		}
	}

	public void UpdateTechTree(IReadOnlyList<MotorTechOneTreePb> dataList)
	{
		foreach (MotorTechOneTreePb data in dataList)
		{
			UnlockTechTree(data.TreeId);
			UpdateOneTechTree(data);
		}
	}

	public void UpdateTechTreeNewUnlocked(int treeType, bool isNew)
	{
		ServerStorageSet serverStorageSet = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)25) as ServerStorageSet;
		if (isNew)
		{
			serverStorageSet.Add(treeType);
		}
		else
		{
			serverStorageSet.Remove(treeType);
		}
	}

	public void UnlockTechNode(IReadOnlyList<int> nodeIds)
	{
		foreach (int nodeId in nodeIds)
		{
			RefreshTechTreeNode(nodeId, EMotorTechTreeNodeStatus.CanUnlock);
		}
	}

	public void UnlockTechTree(int treeType)
	{
		if (!UnlockTreeTypeList.Contains(treeType))
		{
			UnlockTreeTypeList.Add(treeType);
		}
		UnlockTreeTypeList.Sort((int a, int b) =>
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			Nullable motorTechTreeConfig = MotorConfig.Instance.GetMotorTechTreeConfig(a);
			Nullable motorTechTreeConfig2 = MotorConfig.Instance.GetMotorTechTreeConfig(b);
			int num;
			MotorTechTree value;
			if (!motorTechTreeConfig.HasValue)
			{
				num = 0;
			}
			else
			{
				value = motorTechTreeConfig.Value;
				num = value.Order;
			}
			int num2;
			if (!motorTechTreeConfig2.HasValue)
			{
				num2 = 0;
			}
			else
			{
				value = motorTechTreeConfig2.Value;
				num2 = value.Order;
			}
			int num3 = num2;
			return num - num3;
		});
	}

	public int[] GetCommonTechNodeIdList(int treeType)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		List<MotorTech> list = new List<MotorTech>();
		List<int> list2 = new List<int>();
		foreach (MotorTech motorTechConfig in MotorConfig.Instance.GetMotorTechConfigList(treeType))
		{
			MotorTech current = motorTechConfig;
			if (current.Type == 0)
			{
				list.Add(current);
			}
		}
		list.Sort((MotorTech a, MotorTech b) => a.GeneralNodeSortOrder - b.GeneralNodeSortOrder);
		foreach (MotorTech item in list)
		{
			MotorTech current2 = item;
			list2.Add(current2.Id);
		}
		return list2.ToArray();
	}

	public int FindTechNodeIdByCoord(int[] coord, int treeType)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		int result = -1;
		foreach (MotorTech motorTechConfig in MotorConfig.Instance.GetMotorTechConfigList(treeType))
		{
			MotorTech current = motorTechConfig;
			int[] exclusiveNodeSortOrderArray = current.GetExclusiveNodeSortOrderArray();
			if (coord[0] == exclusiveNodeSortOrderArray[0] && coord[1] == exclusiveNodeSortOrderArray[1])
			{
				result = current.Id;
				break;
			}
		}
		return result;
	}

	public int? GetSkillLevelByDamageId(long damageId)
	{
		if (!DamgeIdToSkillLevel.TryGetValue(damageId, out var value))
		{
			return null;
		}
		return value;
	}

	public int GetCurTreeType()
	{
		return CurTreeType;
	}

	public int GetSelectedTreeType()
	{
		return SelectedTreeType;
	}

	public List<int> GetActivatedTreeTypeList()
	{
		return UnlockTreeTypeList;
	}

	public MotorTechTreeNode? GetTechNodeById(int nodeId)
	{
		if (!TechNodeMap.TryGetValue(nodeId, out MotorTechTreeNode value))
		{
			return null;
		}
		return value;
	}

	public List<IMotorTechNodeListData> GetExclusiveNodeParamList(int treeType)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		List<IMotorTechNodeListData> list = new List<IMotorTechNodeListData>();
		IReadOnlyList<MotorTech> motorTechConfigList = MotorConfig.Instance.GetMotorTechConfigList(treeType);
		List<int[]> list2 = new List<int[]>();
		foreach (MotorTech item3 in motorTechConfigList)
		{
			MotorTech current = item3;
			if (current.Type == 1)
			{
				int[] exclusiveNodeSortOrderArray = current.GetExclusiveNodeSortOrderArray();
				list2.Add(exclusiveNodeSortOrderArray);
			}
		}
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
		foreach (int[] item4 in list2)
		{
			int num = item4[0];
			int item = item4[1];
			if (num > 0)
			{
				if (!dictionary.TryGetValue(num, out var value))
				{
					value = (dictionary[num] = new List<int>());
				}
				if (!value.Contains(item))
				{
					value.Add(item);
				}
				value.Sort((int a, int b) => a - b);
			}
		}
		foreach (KeyValuePair<int, List<int>> item5 in dictionary)
		{
			int key = item5.Key;
			List<int> value2 = item5.Value;
			List<int> list4 = new List<int>();
			List<int> list5 = new List<int>();
			foreach (int item6 in value2)
			{
				if (item6 > 0)
				{
					list4.Add(FindTechNodeIdByCoord(new int[2] { key, item6 }, treeType));
				}
				else if (item6 < 0)
				{
					list5.Add(FindTechNodeIdByCoord(new int[2] { key, item6 }, treeType));
				}
			}
			int middleId = FindTechNodeIdByCoord(new int[2] { key, 0 }, treeType);
			MotorTechNodeListData item2 = new MotorTechNodeListData
			{
				TopIds = list4.ToArray(),
				BottomIds = list5.ToArray(),
				MiddleId = middleId
			};
			list.Add(item2);
		}
		return list;
	}

	public void RefreshTechTreeNode(int nodeId, EMotorTechTreeNodeStatus status)
	{
		MotorTechTreeNode techNodeById = GetTechNodeById(nodeId);
		if (techNodeById != null)
		{
			techNodeById.Status = status;
		}
	}

	public bool IsLinkTimeNodeActivated()
	{
		int valueOrDefault = ConfigCommonParamById.GetIntConfig("MotorTechLinkTimeNodeId").GetValueOrDefault();
		MotorTechTreeNode techNodeById = GetTechNodeById(valueOrDefault);
		if (techNodeById != null)
		{
			return techNodeById.Status == EMotorTechTreeNodeStatus.Activated;
		}
		return false;
	}

	public bool IsPreNodeActivated(MotorTechTreeNode node)
	{
		bool result = false;
		if (node.PreNodeIds == null || node.PreNodeIds.Length == 0)
		{
			result = true;
		}
		int[] preNodeIds = node.PreNodeIds;
		foreach (int num in preNodeIds)
		{
			if (num == 0)
			{
				result = true;
				break;
			}
			MotorTechTreeNode techNodeById = GetTechNodeById(num);
			if (techNodeById != null && techNodeById.Status == EMotorTechTreeNodeStatus.Activated)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public bool IsAllNodeMaxLevel(int treeType)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		foreach (MotorTechTreeNode value2 in TechNodeMap.Values)
		{
			if (value2.TreeType == treeType)
			{
				Nullable motorTechConfig = MotorConfig.Instance.GetMotorTechConfig(value2.NodeId);
				if (!motorTechConfig.HasValue)
				{
					return false;
				}
				int nodeLevel = value2.NodeLevel;
				MotorTech value = motorTechConfig.Value;
				if (nodeLevel < value.GetTechLvArray().Length)
				{
					return false;
				}
			}
		}
		return true;
	}

	public Nullable GetnodeEffectConfig(int nodeId, int nodeLevel)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		Nullable motorTechConfig = MotorConfig.Instance.GetMotorTechConfig(nodeId);
		if (!motorTechConfig.HasValue || nodeLevel <= 0)
		{
			return null;
		}
		MotorTech value = motorTechConfig.Value;
		int id = value.GetTechLvArray()[nodeLevel - 1];
		Nullable motorTechLvConfig = MotorConfig.Instance.GetMotorTechLvConfig(id);
		if (!motorTechLvConfig.HasValue)
		{
			return null;
		}
		MotorConfig instance = MotorConfig.Instance;
		MotorTechLv value2 = motorTechLvConfig.Value;
		return instance.GetMotorEffectConfig(value2.Effect);
	}

	public bool CanUpgradeNode(MotorTechTreeNode node)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		Nullable motorTechTreeConfig = MotorConfig.Instance.GetMotorTechTreeConfig(node.TreeType);
		if (!motorTechTreeConfig.HasValue)
		{
			return false;
		}
		Nullable motorTechConfig = MotorConfig.Instance.GetMotorTechConfig(node.NodeId);
		if (!motorTechConfig.HasValue)
		{
			return false;
		}
		int nodeLevel = node.NodeLevel;
		MotorTech value = motorTechConfig.Value;
		int num = ((nodeLevel == value.GetTechLvArray().Length) ? node.NodeLevel : (node.NodeLevel + 1));
		value = motorTechConfig.Value;
		int id = value.GetTechLvArray()[num - 1];
		Nullable motorTechLvConfig = MotorConfig.Instance.GetMotorTechLvConfig(id);
		if (motorTechLvConfig.HasValue)
		{
			MotorTechLv value2 = motorTechLvConfig.Value;
			_ = value2.Consume;
			InventoryModel instance = InventoryModel.Instance;
			MotorTechTree value3 = motorTechTreeConfig.Value;
			int itemCountByConfigId = instance.GetItemCountByConfigId(value3.TpItemId);
			value2 = motorTechLvConfig.Value;
			return itemCountByConfigId - value2.Consume >= 0;
		}
		return false;
	}

	public bool RedDotHasAnyNewTechTree()
	{
		foreach (int unlockTreeType in UnlockTreeTypeList)
		{
			if (RedDotHasNewTechTree(unlockTreeType))
			{
				return true;
			}
		}
		return false;
	}

	public bool RedDotHasNewTechTree(int treeType)
	{
		return (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)25) as ServerStorageSet).Has(treeType);
	}

	public bool RedDotHasUpgradableTechNode(int? treeType)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		foreach (MotorTechTreeNode value2 in TechNodeMap.Values)
		{
			bool num = !treeType.HasValue || value2.TreeType == treeType.Value;
			Nullable motorTechConfig = MotorConfig.Instance.GetMotorTechConfig(value2.NodeId);
			int nodeLevel = value2.NodeLevel;
			MotorTech value = motorTechConfig.Value;
			bool flag = nodeLevel >= value.GetTechLvArray().Length;
			bool flag2 = value2.Status == EMotorTechTreeNodeStatus.Lock;
			if (num && !flag && !flag2 && CanUpgradeNode(value2))
			{
				return true;
			}
		}
		return false;
	}

	public void UpdateOneTask(MotorTaskPb data)
	{
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Expected I4, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if (!TaskNodeMap.TryGetValue(data.Id, out MotorTechTaskNode value))
		{
			Nullable motorTaskConfig = MotorConfig.Instance.GetMotorTaskConfig(data.Id);
			value = new MotorTechTaskNode();
			MotorTechTaskNode motorTechTaskNode = value;
			MotorTask value2 = motorTaskConfig.Value;
			motorTechTaskNode.TaskId = value2.Id;
			MotorTechTaskNode motorTechTaskNode2 = value;
			value2 = motorTaskConfig.Value;
			motorTechTaskNode2.TreeType = value2.TreeType;
			TaskNodeMap[data.Id] = value;
		}
		value.StartTime = MathUtils.Instance.LongToNumber(data.StartTime);
		value.EndTime = MathUtils.Instance.LongToNumber(data.EndTime);
		value.ProcessInfo.Current = data.Process.Current;
		value.ProcessInfo.Target = data.Process.Target;
		value.RewardInfo.WaitRewardCount = data.Reward.WaitReward;
		value.RewardInfo.RewardedCount = data.Reward.Rewarded;
		value.RewardInfo.MaxRewardCount = data.Reward.MaxReward;
		MotorTaskTypePb type = data.Type;
		switch ((int)type)
		{
		case 0:
			value.Type = EMotorTechTaskType.Unknown;
			break;
		case 1:
			value.Type = EMotorTechTaskType.OnlyOnce;
			break;
		case 3:
			value.Type = EMotorTechTaskType.Loop;
			break;
		case 2:
			value.Type = EMotorTechTaskType.Limited;
			break;
		}
	}

	public void UpdateOneTreeTask(IReadOnlyList<MotorTaskPb> taskList)
	{
		foreach (MotorTaskPb task in taskList)
		{
			UpdateOneTask(task);
		}
	}

	public void UpdateAllTreeTask(IReadOnlyList<MotorTaskTreePb> dataList)
	{
		foreach (MotorTaskTreePb data in dataList)
		{
			TaskRewardMap[data.TreeId] = data.TpRewarded;
			UpdateOneTreeTask((IReadOnlyList<MotorTaskPb>)data.Tasks);
		}
	}

	public MotorTechTaskNode? GetTaskNodeInfo(int taskId)
	{
		if (!TaskNodeMap.TryGetValue(taskId, out MotorTechTaskNode value))
		{
			return null;
		}
		return value;
	}

	public List<MotorTechTaskNode> GetTaskListByTree(int treeType)
	{
		List<MotorTechTaskNode> list = new List<MotorTechTaskNode>();
		double serverTime = TimeUtil.Instance.GetServerTime();
		foreach (KeyValuePair<int, MotorTechTaskNode> item in TaskNodeMap)
		{
			MotorTechTaskNode value = item.Value;
			if (value.TreeType != treeType)
			{
				continue;
			}
			if (value.Type == EMotorTechTaskType.Limited)
			{
				if ((double)value.StartTime < serverTime && (double)value.EndTime > serverTime)
				{
					list.Add(value);
				}
			}
			else if (value.Type == EMotorTechTaskType.Loop)
			{
				if (value.RewardInfo.MaxRewardCount != 0 && value.RewardInfo.MaxRewardCount != -1)
				{
					list.Add(value);
				}
			}
			else
			{
				list.Add(value);
			}
		}
		list.Sort((MotorTechTaskNode a, MotorTechTaskNode b) =>
		{
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			int waitRewardCount = a.RewardInfo.WaitRewardCount;
			int waitRewardCount2 = b.RewardInfo.WaitRewardCount;
			if (waitRewardCount != waitRewardCount2)
			{
				return waitRewardCount2 - waitRewardCount;
			}
			int maxRewardCount = a.RewardInfo.MaxRewardCount;
			int maxRewardCount2 = b.RewardInfo.MaxRewardCount;
			int rewardedCount = a.RewardInfo.RewardedCount;
			int rewardedCount2 = b.RewardInfo.RewardedCount;
			int num = ((maxRewardCount <= 0 || rewardedCount < maxRewardCount) ? 1 : 0);
			int num2 = ((maxRewardCount2 <= 0 || rewardedCount2 < maxRewardCount2) ? 1 : 0);
			if (num != num2)
			{
				return num2 - num;
			}
			Nullable motorTaskConfig = MotorConfig.Instance.GetMotorTaskConfig(a.TaskId);
			Nullable motorTaskConfig2 = MotorConfig.Instance.GetMotorTaskConfig(b.TaskId);
			int num3;
			MotorTask value2;
			if (!motorTaskConfig.HasValue)
			{
				num3 = 0;
			}
			else
			{
				value2 = motorTaskConfig.Value;
				num3 = value2.SortOrder;
			}
			int num4;
			if (!motorTaskConfig2.HasValue)
			{
				num4 = 0;
			}
			else
			{
				value2 = motorTaskConfig2.Value;
				num4 = value2.SortOrder;
			}
			int num5 = num4;
			return num3 - num5;
		});
		return list;
	}

	public int[] GetWaitRewardTaskIds(int treeType)
	{
		List<int> list = new List<int>();
		foreach (MotorTechTaskNode item in GetTaskListByTree(treeType))
		{
			if (item.RewardInfo.WaitRewardCount > 0)
			{
				list.Add(item.TaskId);
			}
		}
		return list.ToArray();
	}

	public int GetCostPointByTree(int treeType)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		foreach (MotorTech motorTechConfig in MotorConfig.Instance.GetMotorTechConfigList(treeType))
		{
			MotorTech current = motorTechConfig;
			MotorTechTreeNode techNodeById = GetTechNodeById(current.Id);
			if (techNodeById == null)
			{
				continue;
			}
			for (int i = 0; i < current.GetTechLvArray().Length; i++)
			{
				int id = current.GetTechLvArray()[i];
				Nullable motorTechLvConfig = MotorConfig.Instance.GetMotorTechLvConfig(id);
				if (motorTechLvConfig.HasValue && techNodeById.NodeLevel >= i + 1)
				{
					int num2 = num;
					MotorTechLv value = motorTechLvConfig.Value;
					num = num2 + value.Consume;
				}
			}
		}
		return num;
	}

	public int GetFreePointByTree(int treeType)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable motorTechTreeConfig = MotorConfig.Instance.GetMotorTechTreeConfig(treeType);
		if (!motorTechTreeConfig.HasValue)
		{
			return 0;
		}
		InventoryModel instance = InventoryModel.Instance;
		MotorTechTree value = motorTechTreeConfig.Value;
		return instance.GetItemCountByConfigId(value.TpItemId);
	}

	public int GetTotalPointByTree(int treeType)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		Nullable motorTechTreeConfig = MotorConfig.Instance.GetMotorTechTreeConfig(treeType);
		if (motorTechTreeConfig.HasValue)
		{
			MotorTechTree value = motorTechTreeConfig.Value;
			result = value.TaskLimitPointNum;
		}
		return result;
	}

	public bool IsOverLimitPointNum(int treeType)
	{
		int costPointByTree = GetCostPointByTree(treeType);
		int freePointByTree = GetFreePointByTree(treeType);
		int totalPointByTree = GetTotalPointByTree(treeType);
		return costPointByTree + freePointByTree >= totalPointByTree;
	}

	public bool RedDotCanGetAnyTaskReward()
	{
		foreach (int activatedTreeType in GetActivatedTreeTypeList())
		{
			if (RedDotCanGetTaskReward(activatedTreeType))
			{
				return true;
			}
		}
		return false;
	}

	public bool RedDotCanGetTaskReward(int? treeType)
	{
		if (treeType.HasValue && IsOverLimitPointNum(treeType.Value))
		{
			return false;
		}
		foreach (MotorTechTaskNode value in TaskNodeMap.Values)
		{
			if ((!treeType.HasValue || value.TreeType == treeType.Value) && value.RewardInfo.WaitRewardCount > 0)
			{
				return true;
			}
		}
		return false;
	}

	public void StartSwitchTechTreeLockTimer(int duration)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		RemoveSwitchTechTreeLockTimer();
		SwitchTechTreeLockTimerId = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			RemoveSwitchTechTreeLockTimer();
		}), (float)(duration * 1000), (Stat)null, (string)null, true, 1f);
	}

	public void RemoveSwitchTechTreeLockTimer()
	{
		if (SwitchTechTreeLockTimerId != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(SwitchTechTreeLockTimerId);
			SwitchTechTreeLockTimerId = null;
		}
	}

	public bool IsSwitchTechTreeTimeLocked()
	{
		return SwitchTechTreeLockTimerId != null;
	}

	public bool IsSwitchTechTreePlayerLocked()
	{
		BaseTagComponent component = ((Entity)SceneTeamModel.Instance.GetCurrentEntity.Entity).GetComponent<BaseTagComponent>();
		if (component.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中"]) || component.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"]))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Text_ForbiddenActionInFight_Text");
			return true;
		}
		if (component.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.空中"]) || component.HasTag(GameplayTagDefine.EGameplayTagId["载具.摩托.状态.空中"]) || component.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.状态.空中状态"]))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Text_ForbiddenActionMidair_Text");
			return true;
		}
		return false;
	}

	public bool HasMotorcycleDevelopRedDot()
	{
		if (FunctionModel.Instance.IsOpen(EFunctionType.MotorDevelop))
		{
			if (!RedDotHasLevelUpReward() && !RedDotHasAnyNewTechTree() && !RedDotHasUpgradableTechNode(null) && !RedDotCanGetAnyTaskReward())
			{
				return MotorcycleDiyModel.Instance.RedDotForDiyTab();
			}
			return true;
		}
		return false;
	}

	public static MotorcycleDevelopModel GetOrCreateInstance()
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
		_Instance = new MotorcycleDevelopModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MotorcycleDevelopModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
