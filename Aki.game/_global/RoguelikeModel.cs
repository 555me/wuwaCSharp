using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.RougeActivity;
using CSharpScript.Game.Module.DreamLink;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.Roguelike;

[Model(0)]
public class RoguelikeModel : ModelBase
{
	private RoguelikeInfo? RogueInfoInternal;

	public Nullable RogueModeType;

	private int CurIndexInternal;

	private RogueGainEntry? CurrentRogueGainEntryInternal;

	private int CurRoomCountInternal;

	private int TotalRoomCountInternal;

	private Nullable CurRoomTypeInternal;

	private readonly StateRef CurRoomMusicStateInternal = new StateRef("game_rogue_room_type", "none");

	private List<int>? EditFormationRoleListInternal;

	private readonly Dictionary<int, RoguelikeChooseData> RoguelikeChooseDataMap = new Dictionary<int, RoguelikeChooseData>();

	private readonly Dictionary<int, int> RoguelikeSkillData = new Dictionary<int, int>();

	private readonly Dictionary<int, int> RoguelikeCurrencyDict = new Dictionary<int, int>();

	public long? TempCountdown;

	public List<RewardItemData>? ShowRewardList;

	public int? CurDungeonId;

	private EDescModel DescMode;

	public List<int> SelectRoleViewShowRoleList = new List<int>();

	public List<int> SelectRoleViewRecommendRoleList = new List<int>();

	public int? CurRoomId;

	public string? CurRoomTypeId;

	private RoguelikeEntranceViewModel? EntranceViewModel;

	private RoguelikeTalentTreeViewModel? TalentTreeViewModel;

	private static RoguelikeModel? _Instance;

	public List<int>? EditFormationRoleList
	{
		get
		{
			return EditFormationRoleListInternal;
		}
		set
		{
			EditFormationRoleListInternal = value;
		}
	}

	public int CurIndex
	{
		get
		{
			return CurIndexInternal;
		}
		set
		{
			CurIndexInternal = value;
		}
	}

	public RogueGainEntry? CurrentRogueGainEntry
	{
		get
		{
			return CurrentRogueGainEntryInternal;
		}
		set
		{
			CurrentRogueGainEntryInternal = value;
		}
	}

	public RoguelikeInfo? RogueInfo
	{
		get
		{
			return RogueInfoInternal;
		}
		set
		{
			RogueInfoInternal = value;
		}
	}

	public int CurRoomCount
	{
		get
		{
			return CurRoomCountInternal;
		}
		set
		{
			CurRoomCountInternal = value;
		}
	}

	public int TotalRoomCount
	{
		get
		{
			return TotalRoomCountInternal;
		}
		set
		{
			TotalRoomCountInternal = value;
		}
	}

	public Nullable CurRoomType
	{
		get
		{
			return CurRoomTypeInternal;
		}
		set
		{
			CurRoomTypeInternal = value;
		}
	}

	public string CurRoomMusicState
	{
		get
		{
			return CurRoomMusicStateInternal.State;
		}
		set
		{
			CurRoomMusicStateInternal.State = value ?? "none";
		}
	}

	public Dictionary<int, int> RoguelikeCurrencyDictMap => RoguelikeCurrencyDict;

	public Dictionary<int, int> RoguelikeSkillDataMap => RoguelikeSkillData;

	public static RoguelikeModel Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		RoguelikeChooseDataMap.Clear();
		RogueInfoInternal = null;
		return true;
	}

	public RoleDataBase? GetRoguelikeRoleData(int rogueRoleId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		Nullable rogueCharacterConfig = RoguelikeConfig.Instance.GetRogueCharacterConfig(rogueRoleId);
		if (!rogueCharacterConfig.HasValue)
		{
			return null;
		}
		RogueCharacter value = rogueCharacterConfig.Value;
		int roleId = value.RoleId;
		value = rogueCharacterConfig.Value;
		int trialRoleId = value.TrialRoleId;
		RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(roleId);
		if (roleInstanceById != null)
		{
			return roleInstanceById;
		}
		if (trialRoleId == 0)
		{
			return null;
		}
		RoleRobotData roleRobotData = RoleModel.Instance.GetRoleRobotData(trialRoleId);
		if (roleRobotData != null)
		{
			return roleRobotData;
		}
		return null;
	}

	public void SetRoguelikeCurrency(int id, int count)
	{
		RoguelikeCurrencyDict[id] = count;
	}

	public void UpdateRoguelikeCurrency(int id, int addCount)
	{
		int roguelikeCurrency = GetRoguelikeCurrency(id);
		RoguelikeCurrencyDict[id] = roguelikeCurrency + addCount;
		EventSystem.Instance.Emit(EEventName.OnPlayerCurrencyChange, id);
	}

	public int GetRoguelikeCurrency(int currencyId)
	{
		if (!RoguelikeCurrencyDict.TryGetValue(currencyId, out var value))
		{
			return 0;
		}
		return value;
	}

	public int GetRoguelikeInventoryCurrency(int currencyId)
	{
		if (currencyId == 80100000 && WeeklyRogueModel.Instance.CheckIsInWeeklyRogue())
		{
			return WeeklyRogueModel.Instance.GetCurrency(currencyId);
		}
		if (!RoguelikeCurrencyDict.TryGetValue(currencyId, out var value))
		{
			return 0;
		}
		return value;
	}

	public void UpdateDescModel(bool isSimple)
	{
		EDescModel descMode = ((!isSimple) ? EDescModel.DETAIL : EDescModel.SIMPLE);
		DescMode = descMode;
		EventSystem.Instance.Emit(EEventName.RoguelikeDataUpdate);
	}

	public EDescModel GetDescModel()
	{
		return DescMode;
	}

	public RoguelikeEntranceViewModel? GetEntranceViewModel()
	{
		if (EntranceViewModel == null)
		{
			EntranceViewModel = new RoguelikeEntranceViewModel();
		}
		return EntranceViewModel;
	}

	public void ClearEntranceViewModel()
	{
		EntranceViewModel = null;
	}

	public void SetRoguelikeChooseData(IReadOnlyList<RoguelikeChooseData> roguelikeChooseData)
	{
		foreach (RoguelikeChooseData roguelikeChooseDatum in roguelikeChooseData)
		{
			RoguelikeChooseDataMap[roguelikeChooseDatum.Index] = new RoguelikeChooseData(roguelikeChooseDatum);
		}
	}

	public RoguelikeChooseData? GetRoguelikeChooseDataById(int bindId)
	{
		RoguelikeChooseDataMap.TryGetValue(bindId, out RoguelikeChooseData value);
		return value;
	}

	public (List<ElementInfo>, Dictionary<EElementType, ElementInfo>) GetSortElementInfoArrayMap(Dictionary<int, int>? addElementDict = null)
	{
		int num = 9;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		int value;
		int key;
		foreach (KeyValuePair<int, int> item in RogueInfo.ElementDict)
		{
			item.Deconstruct(out value, out key);
			int num2 = value;
			int value2 = key;
			if (num2 != num)
			{
				dictionary[num2] = value2;
			}
		}
		if (addElementDict != null)
		{
			foreach (KeyValuePair<int, int> item2 in addElementDict)
			{
				item2.Deconstruct(out key, out value);
				int num3 = key;
				int num4 = value;
				if (num3 != num)
				{
					int num5 = (dictionary.TryGetValue(num3, out var value3) ? value3 : 0);
					dictionary[num3] = num5 + num4;
				}
			}
		}
		List<ElementInfo> list = new List<ElementInfo>();
		Dictionary<EElementType, ElementInfo> dictionary2 = new Dictionary<EElementType, ElementInfo>();
		foreach (KeyValuePair<int, int> item3 in dictionary)
		{
			item3.Deconstruct(out value, out key);
			int num6 = value;
			int count = key;
			ElementInfo elementInfo = new ElementInfo(num6, count);
			if (addElementDict != null)
			{
				elementInfo.IsPreview = ((addElementDict.TryGetValue(num6, out var value4) && value4 != 0) ? 1 : 0) > (false ? 1 : 0);
			}
			list.Add(elementInfo);
			dictionary2[(EElementType)elementInfo.ElementId] = elementInfo;
		}
		list.Sort((ElementInfo a, ElementInfo b) => b.Count - a.Count);
		return (list, dictionary2);
	}

	public bool CheckInRoguelike()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		DreamLinkData currentActivityData = DreamLinkController.Instance.GetCurrentActivityData();
		if (currentActivityData != null && currentActivityData.IsDreamLinkInst(CreatureModel.Instance.GetInstanceId()))
		{
			return false;
		}
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(CreatureModel.Instance.GetInstanceId());
		if (config.HasValue)
		{
			InstanceDungeon valueOrDefault = config.GetValueOrDefault();
			if (valueOrDefault.InstSubType == 15)
			{
				return GameModeController.Instance.IsInInstance();
			}
		}
		return false;
	}

	public bool CheckInRoguelikeOnly()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(CreatureModel.Instance.GetInstanceId());
		if (config.HasValue)
		{
			InstanceDungeon valueOrDefault = config.GetValueOrDefault();
			if (valueOrDefault.InstSubType == 15)
			{
				return GameModeController.Instance.IsInInstance();
			}
		}
		return false;
	}

	public bool CheckIsGuideDungeon()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		Nullable instanceDungeon = GameModeModel.Instance.InstanceDungeon;
		Nullable paramConfigBySeasonId = GetParamConfigBySeasonId();
		if (!paramConfigBySeasonId.HasValue || !instanceDungeon.HasValue)
		{
			return false;
		}
		RogueParam value = paramConfigBySeasonId.Value;
		if (value.GuideInstArrayLength > 0)
		{
			value = paramConfigBySeasonId.Value;
			int[] array = value.GuideInstArray();
			InstanceDungeon value2 = instanceDungeon.Value;
			return Array.IndexOf(array, value2.Id) >= 0;
		}
		return false;
	}

	public RoguelikeTalentTreeViewModel? GetTalentTreeViewModel()
	{
		if (TalentTreeViewModel == null)
		{
			TalentTreeViewModel = new RoguelikeTalentTreeViewModel();
		}
		return TalentTreeViewModel;
	}

	public void ClearTalentTreeViewModel()
	{
		TalentTreeViewModel = null;
	}

	public void SetRoguelikeSkillData(int skillId, int skillLevel)
	{
		RoguelikeSkillData[skillId] = skillLevel;
		TalentTreeViewModel?.RefreshLineTypeMap();
	}

	public bool CheckHasCanUnlockSkill()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		Nullable paramConfigBySeasonId = GetParamConfigBySeasonId();
		if (!paramConfigBySeasonId.HasValue)
		{
			return false;
		}
		RogueParam value = paramConfigBySeasonId.Value;
		int roguelikeCurrency = GetRoguelikeCurrency(value.SkillPoint);
		foreach (var (id, num3) in RoguelikeSkillDataMap)
		{
			if (num3 != 0)
			{
				continue;
			}
			Nullable rogueTalentTreeById = RoguelikeConfig.Instance.GetRogueTalentTreeById(id);
			RogueTalentTree value2 = rogueTalentTreeById.Value;
			if (value2.ConsuleLength > 0)
			{
				value2 = rogueTalentTreeById.Value;
				if (value2.Consule(0) <= roguelikeCurrency)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CheckRoguelikeShopRedDot()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		RogueSeasonData val = ActivityRogueController.Instance.GetCurrentActivityData()?.SeasonData;
		if (val == null)
		{
			return false;
		}
		ActivityRogueData currentActivityData = ActivityRogueController.Instance.GetCurrentActivityData();
		if (currentActivityData == null)
		{
			return false;
		}
		Nullable rogueSeasonConfigById = RoguelikeConfig.Instance.GetRogueSeasonConfigById(val.SeasonId);
		if (!rogueSeasonConfigById.HasValue)
		{
			return false;
		}
		if (currentActivityData.GetRogueActivityState() != ERogueActivityState.Open)
		{
			return false;
		}
		RogueSeason value = rogueSeasonConfigById.Value;
		foreach (PayShopGoods payShopFirstTabGood in GetPayShopFirstTabGoods(value.ShopId))
		{
			if (!payShopFirstTabGood.IsSoldOut() && !payShopFirstTabGood.IsLocked() && payShopFirstTabGood.IfCanBuy() && !NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.RoguelikeShopItemChecked, payShopFirstTabGood.GetGoodsId()))
			{
				return true;
			}
		}
		return false;
	}

	public bool HasBlackFlowerExchanged(int dungeonId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable paramConfigBySeasonId = GetParamConfigBySeasonId();
		if (!paramConfigBySeasonId.HasValue)
		{
			return false;
		}
		RogueParam value = paramConfigBySeasonId.Value;
		return Array.IndexOf(value.BlackFlowerInstList(), dungeonId) >= 0;
	}

	public bool HasBlackFlowerDrop()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable paramConfigBySeasonId = GetParamConfigBySeasonId();
		if (!paramConfigBySeasonId.HasValue)
		{
			return false;
		}
		RogueParam value = paramConfigBySeasonId.Value;
		return value.BlackFlowerDropId != 0;
	}

	public bool HasBossChallengeMode()
	{
		return GetBossChallengeInstId() != 0;
	}

	public int GetBossChallengeInstId()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		RogueSeasonData val = ActivityRogueController.Instance.GetCurrentActivityData()?.SeasonData;
		if (val == null)
		{
			return 0;
		}
		Nullable rogueSeasonConfigById = RoguelikeConfig.Instance.GetRogueSeasonConfigById(val.SeasonId);
		if (!rogueSeasonConfigById.HasValue)
		{
			return 0;
		}
		RogueSeason valueOrDefault = rogueSeasonConfigById.GetValueOrDefault();
		return valueOrDefault.ChallengeInstanceId;
	}

	private List<PayShopGoods> GetPayShopFirstTabGoods(int shopId)
	{
		int payShopFirstTabId = PayShopModel.Instance.GetPayShopFirstTabId((PayShopDefine.EPayShopTabType)shopId);
		return PayShopModel.Instance.GetPayShopTabData((PayShopDefine.EPayShopTabType)shopId, payShopFirstTabId, isSort: false);
	}

	public bool GetMapNoteShowState()
	{
		return false;
	}

	public void RecordRoguelikeShopRedDot()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		RogueSeasonData val = ActivityRogueController.Instance.GetCurrentActivityData()?.SeasonData;
		if (val == null)
		{
			return;
		}
		Nullable rogueSeasonConfigById = RoguelikeConfig.Instance.GetRogueSeasonConfigById(val.SeasonId);
		if (!rogueSeasonConfigById.HasValue)
		{
			return;
		}
		RogueSeason value = rogueSeasonConfigById.Value;
		List<PayShopGoods> payShopFirstTabGoods = GetPayShopFirstTabGoods(value.ShopId);
		bool flag = false;
		foreach (PayShopGoods item in payShopFirstTabGoods)
		{
			if (!item.IsSoldOut() && !item.IsLocked() && item.IfCanBuy() && !NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.RoguelikeShopItemChecked, item.GetGoodsId()))
			{
				NewFlagModel.Instance.AddNewFlag(ELocalStoragePlayerKey.RoguelikeShopItemChecked, item.GetGoodsId());
				flag = true;
			}
		}
		if (flag)
		{
			NewFlagModel.Instance.SaveNewFlagConfig(ELocalStoragePlayerKey.RoguelikeShopItemChecked);
			EventSystem.Instance.Emit(EEventName.RoguelikeDataUpdate);
		}
	}

	public bool GetRoguelikeAchievementRedDot()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		RogueSeasonData val = ActivityRogueController.Instance.GetCurrentActivityData()?.SeasonData;
		if (val == null)
		{
			return false;
		}
		Nullable rogueSeasonConfigById = RoguelikeConfig.Instance.GetRogueSeasonConfigById(val.SeasonId);
		AchievementModel instance = AchievementModel.Instance;
		RogueSeason value = rogueSeasonConfigById.Value;
		if (!instance.GetCategoryRedPointState(value.Achievement))
		{
			return false;
		}
		return true;
	}

	public bool CheckRogueIsOpen()
	{
		if (FunctionModel.Instance.IsOpen(EFunctionType.Roguelike) && ActivityRogueController.Instance.GetCurrentActivityData() != null)
		{
			return ActivityRogueController.Instance.GetCurrentActivityData().GetRogueActivityState() != ERogueActivityState.Close;
		}
		return false;
	}

	public Nullable GetParamConfigBySeasonId(int? seasonId = null)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		RogueSeason value;
		if (seasonId.HasValue && seasonId.GetValueOrDefault() != 0)
		{
			Nullable rogueSeasonConfigById = RoguelikeConfig.Instance.GetRogueSeasonConfigById(seasonId.Value);
			RoguelikeConfig instance = RoguelikeConfig.Instance;
			value = rogueSeasonConfigById.Value;
			return instance.GetRogueParamConfig(value.ParamId);
		}
		RogueSeasonData val = ActivityRogueController.Instance.GetCurrentActivityData()?.SeasonData;
		if (val != null)
		{
			Nullable rogueSeasonConfigById2 = RoguelikeConfig.Instance.GetRogueSeasonConfigById(val.SeasonId);
			RoguelikeConfig instance2 = RoguelikeConfig.Instance;
			value = rogueSeasonConfigById2.Value;
			return instance2.GetRogueParamConfig(value.ParamId);
		}
		return RoguelikeConfig.Instance.GetRogueParamConfig();
	}

	public static RoguelikeModel GetOrCreateInstance()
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
		_Instance = new RoguelikeModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RoguelikeModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public RoguelikeModel()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
	}
}
