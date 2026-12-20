using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Game.Module.Roulette.Data;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.TrapDefense;
using CSharpScript.Game.NewWorld.Character.Common.Component.Explore;

[Model(0)]
public class RouletteModel : ModelBase
{
	private List<int>? MechaRouletteBanActivateTagIds;

	public Dictionary<ERouletteType, RouletteListDataBase> RouletteListDataMap = new Dictionary<ERouletteType, RouletteListDataBase>();

	private int EquipExploreSkillId;

	public List<int> OnSettingExploreSkillIdList = new List<int>();

	public Dictionary<int, ExploreTools> UnlockExploreSkillDataMap = new Dictionary<int, ExploreTools>();

	private readonly Dictionary<int, int> FuncOpenIdMap = new Dictionary<int, int>();

	public Dictionary<int, FuncMenuWheel> UnlockFunctionDataMap = new Dictionary<int, FuncMenuWheel>();

	private readonly Action<EFunctionType, bool> UnlockFunction1 = (EFunctionType funcOpenId, bool isOpen) =>
	{
		if (Instance.FuncOpenIdMap.TryGetValue((int)funcOpenId, out var value))
		{
			if (isOpen)
			{
				Instance.OpenFunction(value);
			}
			else
			{
				Instance.CloseFunction(value);
			}
		}
	};

	private readonly Action<EFunctionType, bool> UnlockFunction2 = (EFunctionType funcOpenId, bool isOpen) =>
	{
		if (Instance.FuncOpenIdMap.TryGetValue((int)funcOpenId, out var value))
		{
			if (isOpen)
			{
				Instance.OpenFunction(value);
			}
			else
			{
				Instance.CloseFunction(value);
			}
		}
	};

	private readonly InputKeyDisplayData InputKeyDisplayDataRef = new InputKeyDisplayData();

	public readonly Dictionary<ERouletteActionType, string> GetRouletteActionName = new Dictionary<ERouletteActionType, string>
	{
		{
			ERouletteActionType.Action1,
			"幻象探索选择界面"
		},
		{
			ERouletteActionType.Action2,
			"轮盘2"
		},
		{
			ERouletteActionType.Action3,
			"机甲特技"
		}
	};

	public HashSet<int> AllRouletteVehicleIds = new HashSet<int>();

	public List<int> OwnedVehicleIds = new List<int>();

	public List<VehicleIntegration> OwnedVehicleIntegrations = new List<VehicleIntegration>();

	private PlayerTagComponent? VehicleTagComponent;

	private readonly List<ITagTask> VehicleTagTasks = new List<ITagTask>();

	private Dictionary<int, int> PermittedTagIdToVehicleId = new Dictionary<int, int>();

	private readonly List<int> CurrentPermittedTags = new List<int>();

	private static RouletteModel? _Instance;

	public int CurrentExploreSkillId
	{
		get
		{
			return EquipExploreSkillId;
		}
		set
		{
			if (EquipExploreSkillId != value)
			{
				EquipExploreSkillId = value;
				SendExploreToolSwitchLogData(EquipExploreSkillId);
				Log.Instance.Info((ELogModule)61, (ELogAuthor)38, "设置新探索技能Id成功", new ReadOnlySpan<(string, object)>(("Id", (object)EquipExploreSkillId)));
				EventSystem.Instance.Emit(EEventName.OnChangeSelectedExploreId);
			}
		}
	}

	public string? CurrentExploreSkillIcon
	{
		get
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			if (EquipExploreSkillId == 0)
			{
				return null;
			}
			if (IsEquipItemSelectOn)
			{
				if (CurrentEquipItemId == 0)
				{
					return null;
				}
				Nullable itemConfig = InventoryConfig.Instance.GetItemConfig(CurrentEquipItemId);
				if (!itemConfig.HasValue)
				{
					return null;
				}
				ItemInfo valueOrDefault = itemConfig.GetValueOrDefault();
				return valueOrDefault.Icon;
			}
			ExploreTools val;
			if (EquipExploreSkillId == 7013)
			{
				Nullable config = ConfigExploreToolsByPhantomSkillId.GetConfig(GetCurrentAreaVehicleId(), true);
				if (config.HasValue)
				{
					val = config.Value;
					return val.BattleViewIcon;
				}
			}
			if (UnlockExploreSkillDataMap.TryGetValue(EquipExploreSkillId, out var value))
			{
				return value.BattleViewIcon;
			}
			Nullable exploreConfigById = RouletteConfig.Instance.GetExploreConfigById(EquipExploreSkillId);
			if (!exploreConfigById.HasValue)
			{
				return null;
			}
			val = exploreConfigById.GetValueOrDefault();
			return val.BattleViewIcon;
		}
	}

	public int CurrentEquipItemId => GetCurrentExploreRouletteListData().GetExtraItemId();

	public bool IsEquipItemSelectOn => CurrentExploreSkillId == 3001;

	public InventoryDefine.EItemType? EquipItemType
	{
		get
		{
			if (CurrentEquipItemId == 0)
			{
				return null;
			}
			if (SpecialItemConfig.Instance.GetConfig(CurrentEquipItemId).HasValue)
			{
				return InventoryDefine.EItemType.SpecialItem;
			}
			return InventoryDefine.EItemType.Common;
		}
	}

	public int CurrentAreaPermittedVehicleTag { get; set; }

	public int CurrentAreaPermittedVehicleId { get; set; }

	public int LastUsableVehicleId { get; set; }

	public bool LastUsableVehicleIsCurrentAreaPermittedVehicle => LastUsableVehicleId == CurrentAreaPermittedVehicleId;

	public static RouletteModel Instance => _Instance;

	public bool IsExploreRouletteOpen(bool checkTips = false)
	{
		EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		object obj;
		if (getCurrentEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
		}
		if (obj != null && ((BaseTagComponent)obj).HasAnyTag((IEnumerable<int>)GetExploreRouletteBanTagIds()))
		{
			if (checkTips)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("ExploreToolCantOpen");
			}
			return false;
		}
		if (!LevelFuncFlagModel.Instance.GetFuncFlagEnable(ELevelFuncFlagId.ExploreSkillRoulette))
		{
			if (checkTips)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("ExploreToolCantOpen");
			}
			return false;
		}
		return FunctionModel.Instance.IsOpen(10026);
	}

	public bool IsFunctionRouletteOpen()
	{
		return FunctionModel.Instance.IsOpen(10056);
	}

	protected override bool OnInit()
	{
		InitAllRouletteListData();
		InitFunctionData();
		AddEvents();
		OnSettingExploreSkillIdList.Clear();
		GenerateAllRouletteVehicleIds();
		return true;
	}

	protected override bool OnClear()
	{
		ClearAllRouletteListData();
		RemoveEvents();
		ClearVehicleTagTasks();
		LastUsableVehicleId = 0;
		MechaRouletteBanActivateTagIds = null;
		return true;
	}

	public List<int> GetExploreRouletteBanTagIds()
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<ExploreRoulette> exploreRouletteConfig = RouletteConfig.Instance.GetExploreRouletteConfig();
		List<int> list = new List<int>();
		if (exploreRouletteConfig.Count == 0)
		{
			return list;
		}
		int num = 0;
		while (true)
		{
			int num2 = num;
			ExploreRoulette val = exploreRouletteConfig[0];
			if (num2 >= val.BanTagsLength)
			{
				break;
			}
			val = exploreRouletteConfig[0];
			string text = val.BanTags(num);
			int? num3 = GameplayTagUtils.GetTagIdByName(text);
			if (!num3.HasValue)
			{
				Log.Instance.Error((ELogModule)61, (ELogAuthor)38, "探索工具轮盘禁用Tag不存在,请检查配置", new ReadOnlySpan<(string, object)>(("tagName", (object)text)));
			}
			else
			{
				list.Add(num3.Value);
			}
			num++;
		}
		return list;
	}

	public bool IsMechaRouletteActivateBanned()
	{
		EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		object obj;
		if (getCurrentEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
		}
		return ((BaseTagComponent)obj)?.HasAnyTag((IEnumerable<int>)GetMechaRouletteBanActivateTagIds()) ?? false;
	}

	public List<int> GetMechaRouletteBanActivateTagIds()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (MechaRouletteBanActivateTagIds != null)
		{
			return MechaRouletteBanActivateTagIds;
		}
		List<int> list = new List<int>();
		IReadOnlyList<ExploreRoulette> exploreRouletteConfig = RouletteConfig.Instance.GetExploreRouletteConfig();
		if (exploreRouletteConfig.Count > 0)
		{
			ExploreRoulette val = exploreRouletteConfig[0];
			for (int i = 0; i < val.MechaRouletteBanActivateTagsLength; i++)
			{
				list.Add(GameplayTagUtils.GetTagIdByName(val.MechaRouletteBanActivateTags(i)));
			}
		}
		MechaRouletteBanActivateTagIds = list;
		return list;
	}

	protected void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnFunctionOpenSet, UnlockFunction1);
		EventSystem.Instance.Add(EEventName.OnFunctionOpenUpdate, UnlockFunction2);
		EventSystem.Instance.Add<int, Entity>(EEventName.PlayerEntityStarted, OnPlayerEntityStarted);
		EventSystem.Instance.Add<int, Entity>(EEventName.PlayerEntityEnded, OnPlayerEntityEnded);
	}

	protected void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnFunctionOpenSet, UnlockFunction1);
		EventSystem.Instance.Remove(EEventName.OnFunctionOpenUpdate, UnlockFunction2);
		EventSystem.Instance.Remove<int, Entity>(EEventName.PlayerEntityStarted, OnPlayerEntityStarted);
		EventSystem.Instance.Remove<int, Entity>(EEventName.PlayerEntityEnded, OnPlayerEntityEnded);
	}

	public List<RouletteListDataBase> GetActivatedRouletteList()
	{
		List<RouletteListDataBase> list = new List<RouletteListDataBase>();
		foreach (RouletteListDataBase value in RouletteListDataMap.Values)
		{
			if (value.IsActivate())
			{
				list.Add(value);
			}
		}
		list.Sort((RouletteListDataBase a, RouletteListDataBase b) => a.Priority - b.Priority);
		return list;
	}

	public RouletteListDataBase GetCurrentExploreRouletteListData()
	{
		return GetActivatedRouletteList()[0];
	}

	public RouletteListDataBase GetCurrentFunctionRouletteListData()
	{
		return RouletteListDataMap[ERouletteType.Function];
	}

	private void InitAllRouletteListData()
	{
		RouletteListDataMap.Clear();
		RouletteListDataExplore value = new RouletteListDataExplore();
		RouletteListDataMap[ERouletteType.Explore] = value;
		RouletteListDataFunc value2 = new RouletteListDataFunc();
		RouletteListDataMap[ERouletteType.Function] = value2;
		RouletteListDataMotor value3 = new RouletteListDataMotor();
		RouletteListDataMap[ERouletteType.Motor] = value3;
		RouletteListDataMecha value4 = new RouletteListDataMecha();
		RouletteListDataMap[ERouletteType.Mecha] = value4;
		RouletteListDataStunt value5 = new RouletteListDataStunt();
		RouletteListDataMap[ERouletteType.Stunt] = value5;
		foreach (RouletteListDataBase value6 in RouletteListDataMap.Values)
		{
			value6.Init();
		}
	}

	private void ClearAllRouletteListData()
	{
		foreach (RouletteListDataBase value in RouletteListDataMap.Values)
		{
			value.Clear();
		}
		RouletteListDataMap.Clear();
	}

	public void RecoverEquipExploreSkillId()
	{
		foreach (RouletteListDataBase activatedRoulette in GetActivatedRouletteList())
		{
			int equipExploreSkillId = activatedRoulette.GetEquipExploreSkillId();
			if (equipExploreSkillId != 0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("启用轮盘类型", activatedRoulette.RouletteType);
				buffer[1] = ("SkillId", equipExploreSkillId);
				instance.Info((ELogModule)61, (ELogAuthor)38, "还原当前状态装备探索技能Id", (ReadOnlySpan<(string, object)>)buffer);
				CharacterExploreModel.Instance.SetExploreSkillId(equipExploreSkillId, EExploreSkillLayer.Roulette, "RecoverEquipExploreSkillId");
				RouletteController.Instance.ExploreSkillSetRequest(equipExploreSkillId);
				break;
			}
		}
	}

	public Nullable GetExploreDataBySkillId(int skillId)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (UnlockExploreSkillDataMap.TryGetValue(skillId, out var value))
		{
			return value;
		}
		return null;
	}

	public void UnlockExploreSkill(int id, bool isNew = true)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable exploreConfigById = RouletteConfig.Instance.GetExploreConfigById(id);
		if (exploreConfigById.HasValue)
		{
			UnlockExploreSkillDataMap[id] = exploreConfigById.Value;
		}
		if (isNew)
		{
			if (IsVehicle(id))
			{
				NewFlagModel.Instance.AddNewFlag(ELocalStoragePlayerKey.RouletteVehicleIntegrationNew, id);
				NewFlagModel.Instance.SaveNewFlagConfig(ELocalStoragePlayerKey.RouletteVehicleIntegrationNew);
			}
			TryAddNewItem(id);
			EventSystem.Instance.Emit(EEventName.AddExploreVisionSkill, id);
		}
	}

	public void CreateAllUnlockExploreSkill(IEnumerable<int> idList)
	{
		UnlockExploreSkillDataMap.Clear();
		foreach (int id in idList)
		{
			UnlockExploreSkill(id, isNew: false);
		}
		Log.Instance.Info((ELogModule)61, (ELogAuthor)38, "设置当前解锁的探索技能", new ReadOnlySpan<(string, object)>(("技能列表", (object)idList)));
	}

	public Nullable GetFuncDataByFuncId(int id)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (UnlockFunctionDataMap.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	private void InitFunctionData()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<FuncMenuWheel> allFuncConfig = RouletteConfig.Instance.GetAllFuncConfig();
		if (allFuncConfig == null)
		{
			return;
		}
		foreach (FuncMenuWheel item in allFuncConfig)
		{
			FuncMenuWheel current = item;
			if (current.UnlockCondition > 0)
			{
				FuncOpenIdMap[current.UnlockCondition] = current.FuncId;
			}
			else
			{
				UnlockFunctionDataMap[current.FuncId] = current;
			}
		}
	}

	private void OpenFunction(int funcId)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		Nullable funcConfigById = RouletteConfig.Instance.GetFuncConfigById(funcId);
		if (funcConfigById.HasValue && !UnlockFunctionDataMap.ContainsKey(funcId))
		{
			UnlockFunctionDataMap[funcId] = funcConfigById.Value;
		}
	}

	private void CloseFunction(int funcId)
	{
		UnlockFunctionDataMap.Remove(funcId);
	}

	public bool IsExploreSkillHasNumBySkillData(ExploreTools skillData)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (skillData.SkillType != 5)
		{
			Dictionary<int, int> dictionary = skillData.Cost();
			if (dictionary != null && dictionary.Count > 0)
			{
				return true;
			}
			return false;
		}
		Nullable trapDefenseItemByExploreToolId = TrapDefenseConfig.Instance.GetTrapDefenseItemByExploreToolId(skillData.PhantomSkillId);
		if (!trapDefenseItemByExploreToolId.HasValue)
		{
			return false;
		}
		TrapDefenseModel instance = TrapDefenseModel.Instance;
		object obj;
		if (instance == null)
		{
			obj = null;
		}
		else
		{
			TrapDefenseBattleInventoryData battleInventoryData = instance.BattleInventoryData;
			TrapDefenseItem value = trapDefenseItemByExploreToolId.Value;
			obj = battleInventoryData.GetItemData(value.Id);
		}
		if (obj == null)
		{
			return false;
		}
		return true;
	}

	public int GetExploreSkillShowNumBySkillData(ExploreTools skillData)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		if (skillData.SkillType != 5)
		{
			Dictionary<int, int> dictionary = skillData.Cost();
			if (dictionary != null && dictionary.Count > 0 && dictionary.Count > 0)
			{
				int itemConfigId = 0;
				using (Dictionary<int, int>.KeyCollection.Enumerator enumerator = dictionary.Keys.GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						itemConfigId = enumerator.Current;
					}
				}
				return InventoryModel.Instance.GetItemCountByConfigId(itemConfigId);
			}
			return 0;
		}
		Nullable trapDefenseItemByExploreToolId = TrapDefenseConfig.Instance.GetTrapDefenseItemByExploreToolId(skillData.PhantomSkillId);
		if (!trapDefenseItemByExploreToolId.HasValue)
		{
			return 0;
		}
		TrapDefenseModel instance = TrapDefenseModel.Instance;
		object obj;
		if (instance == null)
		{
			obj = null;
		}
		else
		{
			TrapDefenseBattleInventoryData battleInventoryData = instance.BattleInventoryData;
			TrapDefenseItem value = trapDefenseItemByExploreToolId.Value;
			obj = battleInventoryData.GetItemData(value.Id);
		}
		return ((TrapDefenseBattleItemData)obj)?.InventoryCount ?? 0;
	}

	public bool IsExploreSkillHasNum()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (IsEquipItemSelectOn)
		{
			if (CurrentEquipItemId == 0)
			{
				return false;
			}
			if (EquipItemType == InventoryDefine.EItemType.Common)
			{
				return true;
			}
			Nullable config = SpecialItemConfig.Instance.GetConfig(CurrentEquipItemId);
			if (!config.HasValue)
			{
				return false;
			}
			SpecialItem valueOrDefault = config.GetValueOrDefault();
			return valueOrDefault.NeedShowNum;
		}
		if (!UnlockExploreSkillDataMap.TryGetValue(CurrentExploreSkillId, out var value))
		{
			return false;
		}
		return GetExploreSkillShowNumBySkillData(value) > 0;
	}

	public int GetExploreSkillShowNum()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (IsEquipItemSelectOn)
		{
			return InventoryModel.Instance.GetCommonItemCount(CurrentEquipItemId);
		}
		if (!UnlockExploreSkillDataMap.TryGetValue(CurrentExploreSkillId, out var value))
		{
			return 0;
		}
		return GetExploreSkillShowNumBySkillData(value);
	}

	public bool IsExploreSkillHasSetNum(int exploreSkillId)
	{
		if ((uint)(exploreSkillId - 1010) <= 2u || exploreSkillId == 1018)
		{
			return true;
		}
		return false;
	}

	public (int, int) GetExploreSkillShowSetNumById(ERouletteExploreId exploreSkillId)
	{
		switch (exploreSkillId)
		{
		case ERouletteExploreId.临时传送:
		{
			int? toolPlaceLimit3 = MapExploreToolModel.Instance.GetToolPlaceLimit(exploreSkillId);
			return (MapExploreToolModel.Instance.GetToolPlaceNum(exploreSkillId).GetValueOrDefault(), toolPlaceLimit3.GetValueOrDefault());
		}
		case ERouletteExploreId.物资探测:
		{
			int? toolPlaceLimit2 = MapExploreToolModel.Instance.GetToolPlaceLimit(exploreSkillId);
			return (MapExploreToolModel.Instance.GetToolPlaceNum(exploreSkillId).GetValueOrDefault(), toolPlaceLimit2.GetValueOrDefault());
		}
		case ERouletteExploreId.声匣探测:
		{
			int? toolPlaceLimit = MapExploreToolModel.Instance.GetToolPlaceLimit(exploreSkillId);
			return (MapExploreToolModel.Instance.GetToolPlaceNum(exploreSkillId).GetValueOrDefault(), toolPlaceLimit.GetValueOrDefault());
		}
		case ERouletteExploreId.捕鱼诱饵:
		{
			int? num = FishingModel.Instance.GetTempFishingPointLimit();
			return (new int?(FishingModel.Instance.GetTempFishingPointNum()).GetValueOrDefault(), num.GetValueOrDefault());
		}
		default:
			return (0, 0);
		}
	}

	public bool IsEquipItemInBuffCd()
	{
		if (!IsEquipItemSelectOn)
		{
			return false;
		}
		if (CurrentEquipItemId == 0)
		{
			return false;
		}
		if (!BuffItemConfig.Instance.IsBuffItem(CurrentEquipItemId))
		{
			return false;
		}
		return BuffItemModel.Instance.GetBuffItemRemainCdTime(CurrentEquipItemId) - TimeUtil.Instance.TimeDeviation > 0.0;
	}

	public bool IsEquippedItemBanReqUse()
	{
		if (!IsEquipItemSelectOn)
		{
			return false;
		}
		if (SpecialItemController.Instance.IsSpecialItem(CurrentEquipItemId))
		{
			return !SpecialItemController.Instance.AllowReqUseSpecialItem(CurrentEquipItemId);
		}
		return false;
	}

	public void SaveNewItemList()
	{
		NewFlagModel.Instance.SaveNewFlagConfig(ELocalStoragePlayerKey.RouletteAssemblyItemRedDot);
		EventSystem.Instance.Emit(EEventName.RouletteRefreshNew);
	}

	public bool TryAddNewItem(int id)
	{
		if (id == 0)
		{
			return false;
		}
		NewFlagModel.Instance.AddNewFlag(ELocalStoragePlayerKey.RouletteAssemblyItemRedDot, id);
		EventSystem.Instance.Emit(EEventName.RouletteRefreshNew);
		return true;
	}

	public bool TryRemoveNewItem(int id)
	{
		if (id == 0)
		{
			return false;
		}
		return NewFlagModel.Instance.RemoveNewFlag(ELocalStoragePlayerKey.RouletteAssemblyItemRedDot, id);
	}

	public bool CheckHasAnyNewItem()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<int, ExploreTools> item in UnlockExploreSkillDataMap)
		{
			int key = item.Key;
			ExploreTools value = item.Value;
			if (!value.CanAssemblyShow)
			{
				continue;
			}
			bool flag = false;
			int[] rouletteTypeArray = value.GetRouletteTypeArray();
			foreach (int key2 in rouletteTypeArray)
			{
				if (RouletteListDataMap.TryGetValue((ERouletteType)key2, out RouletteListDataBase value2) && value2.IsRouletteOpen())
				{
					flag = true;
					break;
				}
			}
			if (flag && NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.RouletteAssemblyItemRedDot, key))
			{
				return true;
			}
		}
		return false;
	}

	public void UpdateRouletteData(IReadOnlyList<ExploreSkillRoulette> exploreList)
	{
		if (exploreList.Count == 0)
		{
			Log.Instance.Info((ELogModule)61, (ELogAuthor)38, "当前不存在保存的轮盘数据", default(ReadOnlySpan<(string, object)>));
			return;
		}
		for (int i = 0; i < exploreList.Count; i++)
		{
			if (RouletteListDataMap.TryGetValue((ERouletteType)i, out RouletteListDataBase value))
			{
				value.UpdateData(exploreList[i]);
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("Type", i);
				buffer[1] = ("List", value.RouletteIdListServer);
				buffer[2] = ("ItemId", value.ExtraItemIdServer);
				buffer[3] = ("EquipId", value.EquipExploreSkillIdServer);
				instance.Info((ELogModule)61, (ELogAuthor)38, "轮盘列表数据", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		EventSystem.Instance.Emit(EEventName.OnRouletteSaveDataChange);
		TryEquipActivateRouletteExploreSkillId();
	}

	public void UpdateRouletteDataByType(int type, ExploreSkillRoulette rouletteDataList)
	{
		if (RouletteListDataMap.TryGetValue((ERouletteType)type, out RouletteListDataBase value))
		{
			value.UpdateData(rouletteDataList);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("Type", type);
			buffer[1] = ("List", value.RouletteIdListServer);
			buffer[2] = ("ItemId", value.ExtraItemIdServer);
			buffer[3] = ("EquipId", value.EquipExploreSkillIdServer);
			instance.Info((ELogModule)61, (ELogAuthor)38, "轮盘列表数据", (ReadOnlySpan<(string, object)>)buffer);
			if (GetCurrentExploreRouletteListData().RouletteType == (ERouletteType)type)
			{
				RouletteController.RefreshExploreSkillButton();
			}
		}
		EventSystem.Instance.Emit(EEventName.OnRouletteSaveDataChange);
		TryEquipActivateRouletteExploreSkillId();
	}

	private void TryEquipActivateRouletteExploreSkillId()
	{
		RouletteListDataBase currentExploreRouletteListData = GetCurrentExploreRouletteListData();
		int equipExploreSkillId = currentExploreRouletteListData.GetEquipExploreSkillId();
		if (equipExploreSkillId != 0 && equipExploreSkillId != CurrentExploreSkillId)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Type", currentExploreRouletteListData.RouletteType);
			buffer[1] = ("EquipId", equipExploreSkillId);
			instance.Info((ELogModule)61, (ELogAuthor)38, "TryEquipActivateRoulette", (ReadOnlySpan<(string, object)>)buffer);
			CharacterExploreModel.Instance.SetExploreSkillId(equipExploreSkillId, EExploreSkillLayer.Roulette, "TryEquipActivateRouletteExploreSkillId");
			RouletteController.Instance.ExploreSkillSetRequest(equipExploreSkillId, null, autoChange: true);
		}
	}

	public string GetRouletteKeyRichText(string actionName)
	{
		string result = "";
		InputKeyDisplayDataRef.Reset();
		if (!InputSettingsManager.Instance.GetActionKeyDisplayData(InputKeyDisplayDataRef, actionName))
		{
			return result;
		}
		string[] displayKeyIconPathList = InputKeyDisplayDataRef.GetDisplayKeyIconPathList();
		if (displayKeyIconPathList == null || displayKeyIconPathList.Length == 0)
		{
			return result;
		}
		return "<texture=" + displayKeyIconPathList[0] + ">";
	}

	public string GetRouletteMainAction(string actionName)
	{
		if (!InputSettingsManager.Instance.GetActionKeyDisplayData(InputKeyDisplayDataRef, actionName))
		{
			return actionName;
		}
		if (InputKeyDisplayDataRef.IsCombination)
		{
			return "组合主键";
		}
		return actionName;
	}

	public int GetRouletteSelectConfig()
	{
		return LocalStorage.GetGlobal<int?>(ELocalStorageGlobalKey.GamepadRouletteSelectConfig) ?? 1;
	}

	public void SaveRouletteSelectConfig(int config)
	{
		LocalStorage.SetGlobal(ELocalStorageGlobalKey.GamepadRouletteSelectConfig, config);
	}

	public ERouletteType GetRouletteActionOpenConfig(ERouletteActionType actionType)
	{
		ERouletteType eRouletteType = actionType switch
		{
			ERouletteActionType.Action1 => ERouletteType.Explore, 
			ERouletteActionType.Action2 => ERouletteType.Function, 
			ERouletteActionType.Action3 => ERouletteType.Stunt, 
			_ => ERouletteType.Explore, 
		};
		if (!Info.Instance.IsInGamepad())
		{
			return eRouletteType;
		}
		return LocalStorage.GetPlayer<ERouletteType?>(GetActionOpenConfigKey(actionType)) ?? eRouletteType;
	}

	public void SaveRouletteActionOpenConfig(ERouletteActionType actionType, ERouletteType type)
	{
		LocalStorage.SetPlayer(GetActionOpenConfigKey(actionType), type);
	}

	private static ELocalStoragePlayerKey GetActionOpenConfigKey(ERouletteActionType actionType)
	{
		return actionType switch
		{
			ERouletteActionType.Action1 => ELocalStoragePlayerKey.RouletteAction01OpenConfig, 
			ERouletteActionType.Action2 => ELocalStoragePlayerKey.RouletteAction02OpenConfig, 
			ERouletteActionType.Action3 => ELocalStoragePlayerKey.RouletteAction03OpenConfig, 
			_ => ELocalStoragePlayerKey.RouletteAction01OpenConfig, 
		};
	}

	private void SendExploreToolSwitchLogData(int id)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		ExploreToolSwitchLogData exploreToolSwitchLogData = new ExploreToolSwitchLogData();
		Nullable exploreConfigById = RouletteConfig.Instance.GetExploreConfigById(id);
		if (!exploreConfigById.HasValue)
		{
			return;
		}
		List<ExploreToolAuthorizationLogData> list = new List<ExploreToolAuthorizationLogData>();
		ExploreTools value = exploreConfigById.Value;
		foreach (KeyValuePair<int, int> item2 in value.Authorization())
		{
			int key = item2.Key;
			int value2 = item2.Value;
			if (InventoryModel.Instance.GetItemCountByConfigId(value2) > 0)
			{
				ExploreToolAuthorizationLogData item = new ExploreToolAuthorizationLogData(key, value2);
				list.Add(item);
			}
		}
		exploreToolSwitchLogData.o_new_authorization = list;
		exploreToolSwitchLogData.i_explore_tool_id = id;
		LogReportController.Instance.LogReport(exploreToolSwitchLogData);
	}

	public void SendExploreToolEquipLogData(int id, int operationType, int rouletteType, int? itemId = null)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		ExploreToolEquipLogData exploreToolEquipLogData = new ExploreToolEquipLogData();
		Nullable exploreConfigById = RouletteConfig.Instance.GetExploreConfigById(id);
		if (!exploreConfigById.HasValue)
		{
			return;
		}
		List<ExploreToolAuthorizationLogData> list = new List<ExploreToolAuthorizationLogData>();
		ExploreTools value = exploreConfigById.Value;
		foreach (KeyValuePair<int, int> item2 in value.Authorization())
		{
			int key = item2.Key;
			int value2 = item2.Value;
			if (InventoryModel.Instance.GetItemCountByConfigId(value2) > 0)
			{
				ExploreToolAuthorizationLogData item = new ExploreToolAuthorizationLogData(key, value2);
				list.Add(item);
			}
		}
		exploreToolEquipLogData.o_new_authorization = list;
		exploreToolEquipLogData.i_explore_tool_id = id;
		exploreToolEquipLogData.i_operation = operationType;
		exploreToolEquipLogData.i_roulette_id = rouletteType;
		if (itemId.HasValue)
		{
			exploreToolEquipLogData.i_item_id = itemId.Value;
		}
		LogReportController.Instance.LogReport(exploreToolEquipLogData);
	}

	public void SendExploreToolItemUseLogData(int id)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		ExploreToolItemUseLogData exploreToolItemUseLogData = new ExploreToolItemUseLogData();
		Vector actorLocationProxy = Global.BaseCharacter.CharacterActorComponent.ActorLocationProxy;
		Area value = AreaModel.Instance.AreaInfo.Value;
		exploreToolItemUseLogData.i_area_id = value.AreaId;
		value = AreaModel.Instance.AreaInfo.Value;
		exploreToolItemUseLogData.i_father_area_id = value.Father;
		exploreToolItemUseLogData.f_pos_x = (float)actorLocationProxy.X;
		exploreToolItemUseLogData.f_pos_y = (float)actorLocationProxy.Y;
		exploreToolItemUseLogData.f_pos_z = (float)actorLocationProxy.Z;
		exploreToolItemUseLogData.i_item_id = id;
		LogReportController.Instance.LogReport(exploreToolItemUseLogData);
	}

	public void TrySendExploreToolGeneralUseLogData(int exploreSkillId, int skillId = 0, int entityConfigId = 0)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		Nullable exploreConfigById = RouletteConfig.Instance.GetExploreConfigById(exploreSkillId);
		if (!exploreConfigById.HasValue)
		{
			return;
		}
		ExploreTools value = exploreConfigById.Value;
		if (value.InputLogReport)
		{
			string text = "1026_" + exploreSkillId;
			ExploreToolGeneralUseLogData exploreToolGeneralUseLogData = new ExploreToolGeneralUseLogData();
			Vector actorLocationProxy = Global.BaseCharacter.CharacterActorComponent.ActorLocationProxy;
			exploreToolGeneralUseLogData.event_id = text;
			Area value2 = AreaModel.Instance.AreaInfo.Value;
			exploreToolGeneralUseLogData.i_area_id = value2.AreaId;
			value2 = AreaModel.Instance.AreaInfo.Value;
			exploreToolGeneralUseLogData.i_father_area_id = value2.Father;
			exploreToolGeneralUseLogData.f_pos_x = (float)actorLocationProxy.X;
			exploreToolGeneralUseLogData.f_pos_y = (float)actorLocationProxy.Y;
			exploreToolGeneralUseLogData.f_pos_z = (float)actorLocationProxy.Z;
			exploreToolGeneralUseLogData.i_skill_id = skillId;
			exploreToolGeneralUseLogData.i_entity_configId = entityConfigId;
			if (LogReportModel.Instance.GetTimerAssemblyLogData(text) == null)
			{
				LogReportModel.Instance.SetTimerAssemblyLogData(text, new ExploreToolAssemblyLogData(exploreSkillId.ToString()));
			}
			LogReportController.Instance.UnitLogReport(exploreToolGeneralUseLogData);
		}
	}

	public void AddRouletteVehicleId(int id)
	{
		AllRouletteVehicleIds.Add(id);
	}

	public void ClearRouletteVehicleId()
	{
		AllRouletteVehicleIds.Clear();
	}

	private void GenerateAllRouletteVehicleIds()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		ClearRouletteVehicleId();
		foreach (VehicleIntegration config in ConfigVehicleIntegrationAll.GetConfigList(true))
		{
			VehicleIntegration current = config;
			AddRouletteVehicleId(current.Id);
		}
	}

	public bool IsVehicle(int id)
	{
		return AllRouletteVehicleIds.Contains(id);
	}

	private void AddOwnedVehicle(int id)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		OwnedVehicleIntegrations.Add(ConfigVehicleIntegrationById.GetConfig(id, true).Value);
	}

	private void ClearOwnedVehicle()
	{
		OwnedVehicleIntegrations.Clear();
	}

	private void SortOwnedVehicles()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		OwnedVehicleIntegrations.Sort((VehicleIntegration a, VehicleIntegration b) => a.SortId - b.SortId);
		OwnedVehicleIds.Clear();
		foreach (VehicleIntegration ownedVehicleIntegration in OwnedVehicleIntegrations)
		{
			VehicleIntegration current = ownedVehicleIntegration;
			OwnedVehicleIds.Add(current.Id);
		}
	}

	public void GenerateOwnedVehicles()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		ClearOwnedVehicle();
		foreach (ExploreTools value in UnlockExploreSkillDataMap.Values)
		{
			ExploreTools current = value;
			if (IsVehicle(current.PhantomSkillId))
			{
				AddOwnedVehicle(current.PhantomSkillId);
			}
		}
		SortOwnedVehicles();
		EventSystem.Instance.Emit(EEventName.OnRouletteOwnedVehiclesChanged);
		if (HasOwnedVehicle(CurrentAreaPermittedVehicleId))
		{
			LastUsableVehicleId = CurrentAreaPermittedVehicleId;
		}
		RefreshVehicleIntegration();
	}

	public bool HasOwnedVehicle(int id)
	{
		if (IsVehicle(id))
		{
			return UnlockExploreSkillDataMap.ContainsKey(id);
		}
		return false;
	}

	private int GetFallbackLastUsableVehicleId()
	{
		if (OwnedVehicleIds.Count == 0)
		{
			Log.Instance.Error((ELogModule)246, (ELogAuthor)121, "当前未拥有载具", default(ReadOnlySpan<(string, object)>));
			return 0;
		}
		return OwnedVehicleIds[OwnedVehicleIds.Count - 1];
	}

	public int GetCurrentAreaVehicleId()
	{
		int result = ((LastUsableVehicleId == 0) ? GetFallbackLastUsableVehicleId() : LastUsableVehicleId);
		if (CurrentAreaPermittedVehicleTag == 0)
		{
			return result;
		}
		if (HasOwnedVehicle(CurrentAreaPermittedVehicleId))
		{
			return CurrentAreaPermittedVehicleId;
		}
		return result;
	}

	public int ResolveExploreSkillId(int id)
	{
		if (id != 7013)
		{
			return id;
		}
		return GetCurrentAreaVehicleId();
	}

	public ERouletteComponentType GetRouletteComponentType(ERouletteType rouletteType)
	{
		if (rouletteType == ERouletteType.Stunt)
		{
			return ERouletteComponentType.FourDirections;
		}
		return ERouletteComponentType.EightDirections;
	}

	public List<string> GetVehicleUsableArea(int vehicleId)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		if (vehicleId == 0)
		{
			Log.Instance.Error((ELogModule)246, (ELogAuthor)121, "载具id为0，无可用区域", default(ReadOnlySpan<(string, object)>));
			return new List<string>();
		}
		VehicleIntegration value = ConfigVehicleIntegrationById.GetConfig(vehicleId, true).Value;
		List<string> list = new List<string>(value.UsableCountryIdsLength + value.UsableStateIdsLength);
		foreach (int item in value.UsableCountryIdsIter())
		{
			string countryTitle = InfluenceConfig.Instance.GetCountryTitle(item);
			list.Add(countryTitle);
		}
		foreach (int item2 in value.UsableStateIdsIter())
		{
			State value2 = ConfigStateByStateId.GetConfig(item2, true).Value;
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value2.StateName, (string)null);
			list.Add(localTextNew);
		}
		return list;
	}

	public bool IsVehicleNew(int vehicleId)
	{
		return NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.RouletteVehicleIntegrationNew, vehicleId);
	}

	public bool HasAnyVehicleIsNew()
	{
		foreach (int ownedVehicleId in OwnedVehicleIds)
		{
			if (IsVehicleNew(ownedVehicleId))
			{
				return true;
			}
		}
		return false;
	}

	public void RemoveVehicleNew(int vehicleId)
	{
		if (NewFlagModel.Instance.RemoveNewFlag(ELocalStoragePlayerKey.RouletteVehicleIntegrationNew, vehicleId))
		{
			NewFlagModel.Instance.SaveNewFlagConfig(ELocalStoragePlayerKey.RouletteVehicleIntegrationNew);
			EventSystem.Instance.Emit(EEventName.RouletteRefreshNew);
		}
	}

	private void BindVehicleTags()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		WorldEntity? playerEntity = FormationDataController.Instance.GetPlayerEntity(CreatureModel.Instance.GetPlayerId());
		PlayerTagComponent playerTagComponent = ((playerEntity != null) ? ((Entity)playerEntity).GetComponent<PlayerTagComponent>() : null);
		if (VehicleTagComponent != playerTagComponent)
		{
			ClearVehicleTagTasks();
			VehicleTagComponent = playerTagComponent;
			PermittedTagIdToVehicleId.Clear();
			if (playerTagComponent != null)
			{
				List<int> list = new List<int>();
				foreach (VehicleIntegration config in ConfigVehicleIntegrationAll.GetConfigList(true))
				{
					VehicleIntegration current = config;
					foreach (string item in current.PermittedTagsIter())
					{
						int tagIdByName = GameplayTagUtils.GetTagIdByName(item);
						if (tagIdByName != 0)
						{
							list.Add(tagIdByName);
							PermittedTagIdToVehicleId.Add(tagIdByName, current.Id);
						}
					}
				}
				foreach (int item2 in list)
				{
					ITagTask tagTask = playerTagComponent.ListenForTagAddOrRemove(item2, OnPermittedVehicleTagChanged);
					if (tagTask != null)
					{
						VehicleTagTasks.Add(tagTask);
					}
					if (playerTagComponent.TagContainerHasTag(item2) && !CurrentPermittedTags.Contains(item2))
					{
						CurrentPermittedTags.Add(item2);
					}
				}
			}
		}
		if (playerTagComponent != null)
		{
			RefreshCurrentPermittedVehicle();
			RefreshVehicleIntegration();
		}
	}

	private void OnPermittedVehicleTagChanged(int tagId, bool tagExist)
	{
		if (tagExist)
		{
			if (!CurrentPermittedTags.Contains(tagId))
			{
				CurrentPermittedTags.Add(tagId);
			}
		}
		else
		{
			CurrentPermittedTags.Remove(tagId);
		}
		RefreshCurrentPermittedVehicle();
		RefreshVehicleIntegration();
	}

	private void RefreshCurrentPermittedVehicle()
	{
		CurrentAreaPermittedVehicleTag = ((CurrentPermittedTags.Count > 0) ? CurrentPermittedTags[CurrentPermittedTags.Count - 1] : 0);
		CurrentAreaPermittedVehicleId = (PermittedTagIdToVehicleId.TryGetValue(CurrentAreaPermittedVehicleTag, out var value) ? value : 0);
		if (HasOwnedVehicle(CurrentAreaPermittedVehicleId))
		{
			LastUsableVehicleId = CurrentAreaPermittedVehicleId;
		}
	}

	private void RefreshVehicleIntegration()
	{
		EventSystem.Instance.Emit(EEventName.OnRouletteVehicleIntegrationChanged);
	}

	private void ClearVehicleTagTasks()
	{
		foreach (ITagTask vehicleTagTask in VehicleTagTasks)
		{
			vehicleTagTask.EndTask();
		}
		VehicleTagTasks.Clear();
		VehicleTagComponent = null;
		CurrentPermittedTags.Clear();
		CurrentAreaPermittedVehicleTag = 0;
		CurrentAreaPermittedVehicleId = 0;
	}

	private void OnPlayerEntityStarted(int playerId, Entity playerEntity)
	{
		if (playerId == CreatureModel.Instance.GetPlayerId())
		{
			BindVehicleTags();
		}
	}

	private void OnPlayerEntityEnded(int playerId, Entity playerEntity)
	{
		if (playerId == CreatureModel.Instance.GetPlayerId() && playerEntity.GetComponent<PlayerTagComponent>() == VehicleTagComponent)
		{
			ClearVehicleTagTasks();
		}
	}

	public static RouletteModel GetOrCreateInstance()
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
		_Instance = new RouletteModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RouletteModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
