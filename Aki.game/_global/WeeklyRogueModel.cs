using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Roguelike;

[Model(0)]
public class WeeklyRogueModel : ModelBase
{
	public List<int> BuffList = new List<int>();

	private readonly Dictionary<EWeeklyRogueBuffType, List<int>> BuffTypeMap = new Dictionary<EWeeklyRogueBuffType, List<int>>();

	public int ModifierIdInForce;

	public Dictionary<int, RogueWeeklyOption> OptionMap = new Dictionary<int, RogueWeeklyOption>();

	private readonly Dictionary<int, int> CurrencyDict = new Dictionary<int, int>();

	public int CurrentLayer;

	public int MaxLayer;

	public int CurrentBindId;

	public string CurrentRoomTypeId = "";

	public int CurrentRoomId;

	public int CurrentRoomType;

	public int CurrentScore;

	public EDescModel DescMode;

	public List<int> SelectRoleIdList = new List<int>();

	public RogueWeeklyEntry? SelectEntry;

	public int CurrentActivityId;

	public bool IsOpenedViewByWorld;

	private readonly StateRef CurrentRoomMusicStateInternal = new StateRef("game_rogue_room_type", "none");

	private static WeeklyRogueModel? _Instance;

	public Dictionary<int, int> CurrencyDictMap => CurrencyDict;

	public int CycleId => ActivityDataNew?.CycleId ?? 0;

	public string CurrentRoomMusicState
	{
		get
		{
			return CurrentRoomMusicStateInternal.State;
		}
		set
		{
			CurrentRoomMusicStateInternal.State = value ?? "none";
		}
	}

	public WeeklyRogueData? ActivityDataNew
	{
		get
		{
			if (CurrentActivityId == 0)
			{
				return null;
			}
			WeeklyRogueData weeklyRogueData = ActivityModel.Instance.GetActivityById(CurrentActivityId) as WeeklyRogueData;
			if (weeklyRogueData != null && !weeklyRogueData.CheckIfInShowTime())
			{
				return null;
			}
			return weeklyRogueData;
		}
	}

	public WeeklyRogueData ActivityData
	{
		get
		{
			if (!(ActivityModel.Instance.GetActivityById(CurrentActivityId) is WeeklyRogueData result))
			{
				Log.Instance.Error((ELogModule)262, (ELogAuthor)38, "周常肉鸽数据未创建,请检查调用时机", new ReadOnlySpan<(string, object)>(("Id", (object)CurrentActivityId)));
				return new WeeklyRogueData();
			}
			return result;
		}
	}

	public static WeeklyRogueModel Instance => _Instance;

	public void SetCurrency(int id, int count)
	{
		CurrencyDict[id] = count;
	}

	public int GetCurrency(int currencyId)
	{
		if (!CurrencyDict.TryGetValue(currencyId, out var value))
		{
			return 0;
		}
		return value;
	}

	public bool HasLastInfo()
	{
		RogueWeeklyLastInfo val = ActivityDataNew?.LastInstInfo;
		if (val != null && val.InstId != 0)
		{
			return true;
		}
		return false;
	}

	public void ChangeDescMode()
	{
		DescMode = ((DescMode == EDescModel.SIMPLE) ? EDescModel.DETAIL : EDescModel.SIMPLE);
		EventSystem.Instance.Emit(EEventName.WeeklyRogueDescModeChange);
	}

	public RogueWeeklyOption? GetCurrentOption()
	{
		return GetOptionByBindId(CurrentBindId);
	}

	public RogueWeeklyOption? GetOptionByBindId(int bindId)
	{
		if (OptionMap.TryGetValue(bindId, out RogueWeeklyOption value))
		{
			return value;
		}
		return null;
	}

	public void UpdateInstInfo(RogueWeeklyInstInfoNotify data)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		BuffTypeMap.Clear();
		BuffList.Clear();
		BuffList.AddRange((IEnumerable<int>)data.RogueWeeklyBuffs);
		ModifierIdInForce = data.ConfigId;
		foreach (int rogueWeeklyBuff in data.RogueWeeklyBuffs)
		{
			Nullable rogueWeeklyBuffPool = WeeklyRogueConfig.Instance.GetRogueWeeklyBuffPool(rogueWeeklyBuff);
			if (rogueWeeklyBuffPool.HasValue)
			{
				Dictionary<EWeeklyRogueBuffType, List<int>> buffTypeMap = BuffTypeMap;
				RogueWeeklyBuffPool value = rogueWeeklyBuffPool.Value;
				if (!buffTypeMap.TryGetValue((EWeeklyRogueBuffType)value.BuffType, out List<int> value2))
				{
					value2 = new List<int>();
					Dictionary<EWeeklyRogueBuffType, List<int>> buffTypeMap2 = BuffTypeMap;
					value = rogueWeeklyBuffPool.Value;
					buffTypeMap2.Add((EWeeklyRogueBuffType)value.BuffType, value2);
				}
				value2.Add(rogueWeeklyBuff);
			}
		}
		OptionMap.Clear();
		foreach (KeyValuePair<int, RogueWeeklyOption> rogueWeeklyOption in data.RogueWeeklyOptions)
		{
			OptionMap.Add(rogueWeeklyOption.Key, rogueWeeklyOption.Value);
		}
	}

	public List<int> GetBuffIdListByType(EWeeklyRogueBuffType type)
	{
		if (!BuffTypeMap.TryGetValue(type, out List<int> value))
		{
			return new List<int>();
		}
		return new List<int>(value);
	}

	public int GetArtifactBuffId()
	{
		if (!BuffTypeMap.TryGetValue(EWeeklyRogueBuffType.Artifact, out List<int> value))
		{
			return 0;
		}
		return value[0];
	}

	public List<int> GetCoreTokenIdListByArtifactId(int artifactId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<RogueWeeklyBuffPool> rogueWeeklyBuffPoolByRelatedArtifactId = WeeklyRogueConfig.Instance.GetRogueWeeklyBuffPoolByRelatedArtifactId(artifactId);
		List<int> list = new List<int>();
		if (rogueWeeklyBuffPoolByRelatedArtifactId != null)
		{
			foreach (RogueWeeklyBuffPool item in rogueWeeklyBuffPoolByRelatedArtifactId)
			{
				RogueWeeklyBuffPool current = item;
				list.Add(current.Id);
			}
		}
		return list;
	}

	public List<int> GetRogueWeeklyBuffTagIdList(int id)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		Nullable rogueWeeklyBuffPool = WeeklyRogueConfig.Instance.GetRogueWeeklyBuffPool(id);
		if (!rogueWeeklyBuffPool.HasValue)
		{
			return list;
		}
		RogueWeeklyBuffPool value = rogueWeeklyBuffPool.Value;
		if (value.BuffType == 1 && ModifierIdInForce != 0)
		{
			Nullable rogueWeeklyBuffPool2 = WeeklyRogueConfig.Instance.GetRogueWeeklyBuffPool(ModifierIdInForce);
			if (rogueWeeklyBuffPool2.HasValue)
			{
				value = rogueWeeklyBuffPool2.Value;
				if (value.BuffTriggerTagId != 0)
				{
					value = rogueWeeklyBuffPool2.Value;
					list.Add(value.BuffTriggerTagId);
				}
			}
		}
		else
		{
			value = rogueWeeklyBuffPool.Value;
			if (value.BuffTriggerTagId != 0)
			{
				value = rogueWeeklyBuffPool.Value;
				list.Add(value.BuffTriggerTagId);
			}
		}
		value = rogueWeeklyBuffPool.Value;
		list.AddRange(value.BuffTagId());
		return list;
	}

	public List<string> GetRogueWeeklyBuffDescParam(int id)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		List<string> list = new List<string>();
		Nullable rogueWeeklyBuffPool = WeeklyRogueConfig.Instance.GetRogueWeeklyBuffPool(id);
		if (!rogueWeeklyBuffPool.HasValue)
		{
			return list;
		}
		RogueWeeklyBuffPool value;
		if (id == GetArtifactBuffId())
		{
			value = rogueWeeklyBuffPool.Value;
			int buffTriggerTagId = value.BuffTriggerTagId;
			if (ModifierIdInForce != 0)
			{
				Nullable rogueWeeklyBuffPool2 = WeeklyRogueConfig.Instance.GetRogueWeeklyBuffPool(ModifierIdInForce);
				if (rogueWeeklyBuffPool2.HasValue)
				{
					value = rogueWeeklyBuffPool2.Value;
					buffTriggerTagId = value.BuffTriggerTagId;
				}
			}
			Nullable rogueWeekTagConfig = WeeklyRogueConfig.Instance.GetRogueWeekTagConfig(buffTriggerTagId);
			if (rogueWeekTagConfig.HasValue)
			{
				RogueWeekTag value2 = rogueWeekTagConfig.Value;
				list.Add(value2.Name);
			}
		}
		else
		{
			value = rogueWeeklyBuffPool.Value;
			list.AddRange(value.BuffDescParam());
		}
		return list;
	}

	public bool CheckIsInWeeklyRogue()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(CreatureModel.Instance.GetInstanceId());
		if (config.HasValue)
		{
			InstanceDungeon valueOrDefault = config.GetValueOrDefault();
			if (valueOrDefault.InstSubType == 29)
			{
				return GameModeController.Instance.IsInInstance();
			}
		}
		return false;
	}

	public bool IsWeeklyRogueOpen()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		int? instanceDungeonId = BattleTeamModel.Instance.Context.InstanceDungeonId;
		if (!instanceDungeonId.HasValue)
		{
			return false;
		}
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceDungeonId.Value);
		if (!config.HasValue)
		{
			return false;
		}
		InstanceDungeon value = config.Value;
		return value.InstSubType == 29;
	}

	public bool CheckIsRecommendRole(int roleId)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ActivityDataNew?.GetCycleConfig();
		if (!val.HasValue)
		{
			return false;
		}
		RogueWeeklyCycle value = val.Value;
		return Array.IndexOf(value.RecommendedRole(), roleId) >= 0;
	}

	public IReadOnlyList<int> GetAllRecommendRole()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ActivityDataNew?.GetCycleConfig();
		if (!val.HasValue)
		{
			return new List<int>();
		}
		RogueWeeklyCycle value = val.Value;
		return value.RecommendedRole();
	}

	public IActivityRewardViewData GetScoreRewardData()
	{
		List<IActivityRewardData> scoreDataList = new List<IActivityRewardData>();
		ActivityRewardDataPage item = new ActivityRewardDataPage
		{
			TabName = ConfigMultiTextLang.GetLocalTextNew("Text_WeeklyRogue_ScoreReward_Title", (string)null),
			DataList = scoreDataList
		};
		ActivityDataNew?.AwardsInfoList?.ForEach((RogueWeeklyAward awardInfo) =>
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			Nullable rogueWeeklyRewardConfig = WeeklyRogueConfig.Instance.GetRogueWeeklyRewardConfig(awardInfo.ConfigId);
			if (rogueWeeklyRewardConfig.HasValue)
			{
				ExchangeRewardConfig instance = ExchangeRewardConfig.Instance;
				RogueWeeklyReward value = rogueWeeklyRewardConfig.Value;
				List<TItem> exchangeRewardPreviewRewardList = instance.GetExchangeRewardPreviewRewardList(value.TargetReward, ActivityData.WorldLevel);
				EActivityRewardState scoreRewardStateById = ActivityData.GetScoreRewardStateById(awardInfo.ConfigId);
				int configId = awardInfo.ConfigId;
				ActivityRewardData activityRewardData = new ActivityRewardData
				{
					Id = configId,
					NameText = "",
					NameTextId = "Text_WeeklyRogue_ScoreReward_ItemName"
				};
				string[] array = new string[1];
				value = rogueWeeklyRewardConfig.Value;
				array[0] = value.Score.ToString();
				activityRewardData.NameTextArgs = array;
				activityRewardData.RewardList = exchangeRewardPreviewRewardList.ToArray();
				activityRewardData.RewardState = ActivityData.GetScoreRewardStateById(configId);
				activityRewardData.RewardButtonText = GetPreviewButtonTextByState(scoreRewardStateById);
				activityRewardData.RewardButtonRedDot = scoreRewardStateById == EActivityRewardState.Enable;
				activityRewardData.ClickFunction = () =>
				{
					WeeklyRogueController.Instance?.MultiRogueWeeklyRewardRequest();
				};
				ActivityRewardData item2 = activityRewardData;
				scoreDataList.Add(item2);
			}
		});
		return new ActivityRewardViewData
		{
			DataPageList = new List<IActivityRewardDataPage> { item },
			Source = EActivityRewardSource.WeeklyRogue
		};
	}

	private string GetPreviewButtonTextByState(EActivityRewardState state)
	{
		return state switch
		{
			EActivityRewardState.Claimed => ConfigMultiTextLang.GetLocalTextNew("TowerDefence_Getbt1", (string)null) ?? "", 
			EActivityRewardState.Enable => ConfigMultiTextLang.GetLocalTextNew("TowerDefence_Getbt1", (string)null) ?? "", 
			EActivityRewardState.Disabled => ConfigMultiTextLang.GetLocalTextNew("TowerDefence_Getbt3", (string)null) ?? "", 
			_ => "", 
		};
	}

	public bool GetMapNoteShowState()
	{
		WeeklyRogueData activityDataNew = ActivityDataNew;
		if (activityDataNew == null)
		{
			return false;
		}
		if (!activityDataNew.IsUnLock())
		{
			return false;
		}
		if (activityDataNew.IsScoreRewardAllDone())
		{
			return false;
		}
		return true;
	}

	public List<int>? GetRewardIdsByDifficulties(bool isCanReceive)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between Unknown and I4
		if (ActivityDataNew?.AwardsInfoList == null)
		{
			return null;
		}
		List<int> list = new List<int>();
		foreach (RogueWeeklyAward awardsInfo in ActivityDataNew.AwardsInfoList)
		{
			if ((int)awardsInfo.SignState == (isCanReceive ? 1 : 2))
			{
				list.Add(awardsInfo.ConfigId);
			}
		}
		return list;
	}

	public static WeeklyRogueModel GetOrCreateInstance()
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
		_Instance = new WeeklyRogueModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static WeeklyRogueModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public WeeklyRogueModel()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected Obj, but got Unknown
	}
}
