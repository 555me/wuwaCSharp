using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.Personal;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;

[Model(0)]
public class SolarSpeedModel : ModelBase
{
	private SolarSpeedConfigContext ConfigContext;

	private SolarSpeedProtocolContext ProtocolContext;

	private SolarSpeedUiContext UiContext;

	private static SolarSpeedModel? _Instance;

	public int CurrentActivityId => ProtocolContext.Id;

	public ActivityBaseData ActivityData => ProtocolContext;

	public string ActivityTitleTextId
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			ref Nullable localConfig = ref ProtocolContext.LocalConfig;
			object obj;
			if (!localConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				Activity valueOrDefault = localConfig.GetValueOrDefault();
				obj = valueOrDefault.Title;
			}
			if (obj == null)
			{
				obj = "";
			}
			return (string)obj;
		}
	}

	public string ActivityIconPath
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			ref Nullable localConfig = ref ProtocolContext.LocalConfig;
			object obj;
			if (!localConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				Activity valueOrDefault = localConfig.GetValueOrDefault();
				obj = valueOrDefault.TabResource;
			}
			if (obj == null)
			{
				obj = "";
			}
			return (string)obj;
		}
	}

	public string InstanceEntranceIconPath
	{
		get
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = InstanceDungeonEntranceConfig.Instance.GetConfig(9000);
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				InstanceDungeonEntrance valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.TitleSprite;
			}
			if (obj == null)
			{
				obj = "";
			}
			return (string)obj;
		}
	}

	public int? CurrentChosenTabInRewardView => UiContext.CurrentChosenTabInRewardView;

	public bool HasLevelRedDot
	{
		get
		{
			foreach (var (id, _) in ConfigContext.CurrentCfgCache)
			{
				if (HasRedDotById(id))
				{
					return true;
				}
			}
			return false;
		}
	}

	public bool HasRewardRedDot
	{
		get
		{
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Invalid comparison between Unknown and I4
			foreach (var (id, _) in ConfigContext.CurrentRewardCache)
			{
				if ((int)ProtocolContext.GetTaskStateById(id).GetValueOrDefault() == 1)
				{
					return true;
				}
			}
			return false;
		}
	}

	public int TotalRewardCount => ConfigContext.CurrentRewardCache.Count;

	public int CurrentCompletedCount
	{
		get
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = 0;
			foreach (var (id, _) in ConfigContext.CurrentRewardCache)
			{
				Nullable taskStateById = ProtocolContext.GetTaskStateById(id);
				if (taskStateById.HasValue && taskStateById > 0)
				{
					num++;
				}
			}
			return num;
		}
	}

	public int DefaultLevelIdInRewardView
	{
		get
		{
			UiContext.CurrentChosenTabInRewardView = 1;
			return UiContext.CurrentChosenTabInRewardView.Value;
		}
	}

	public static SolarSpeedModel Instance => _Instance;

	protected override bool OnInit()
	{
		ConfigContext = new SolarSpeedConfigContext(this);
		ProtocolContext = new SolarSpeedProtocolContext(this);
		UiContext = new SolarSpeedUiContext();
		return true;
	}

	protected override bool OnClear()
	{
		ConfigContext.Dispose();
		ProtocolContext.Dispose();
		UiContext.Dispose();
		return true;
	}

	public string? GetInfoPicturePathByInstanceId(int instanceId)
	{
		return ConfigContext.GetInfoPicturePathByInstanceId(instanceId);
	}

	public string? GetIconPathInInstanceSeriesItemByInstanceId(int instanceId)
	{
		int? levelIdByInstanceId = ConfigContext.GetLevelIdByInstanceId(instanceId);
		if (!levelIdByInstanceId.HasValue)
		{
			return null;
		}
		int rankingById = ProtocolContext.GetRankingById(levelIdByInstanceId.Value);
		return GetMedalPathByRank(rankingById);
	}

	public int GetHistoryHighScoreInSettleView()
	{
		int instanceId = CreatureModel.Instance.GetInstanceId();
		return GetHistoryHighScoreByInstanceId(instanceId).GetValueOrDefault();
	}

	public int? GetHistoryRankByInstanceId(int instanceId)
	{
		int? levelIdByInstanceId = ConfigContext.GetLevelIdByInstanceId(instanceId);
		if (!levelIdByInstanceId.HasValue)
		{
			Log.Instance.Error((ELogModule)240, (ELogAuthor)65, "不能通过instanceId找到levelId，策划检查配置", new ReadOnlySpan<(string, object)>(("instanceId", (object)instanceId)));
			return null;
		}
		return ProtocolContext.GetRankingById(levelIdByInstanceId.Value);
	}

	public int? GetHistoryHighScoreByInstanceId(int instanceId)
	{
		int? levelIdByInstanceId = ConfigContext.GetLevelIdByInstanceId(instanceId);
		if (!levelIdByInstanceId.HasValue)
		{
			Log.Instance.Error((ELogModule)240, (ELogAuthor)65, "不能通过instanceId找到levelId，策划检查配置", new ReadOnlySpan<(string, object)>(("instanceId", (object)instanceId)));
			return null;
		}
		return ProtocolContext.GetScoreById(levelIdByInstanceId.Value);
	}

	public int? GetHistoryLapRecordByInstanceId(int instanceId)
	{
		int? levelIdByInstanceId = ConfigContext.GetLevelIdByInstanceId(instanceId);
		if (!levelIdByInstanceId.HasValue)
		{
			Log.Instance.Error((ELogModule)240, (ELogAuthor)65, "不能通过instanceId找到levelId，策划检查配置", new ReadOnlySpan<(string, object)>(("instanceId", (object)instanceId)));
			return null;
		}
		return ProtocolContext.GetLapRecord(levelIdByInstanceId.Value);
	}

	public string? GetMedalPathByRank(int rank)
	{
		if (rank < 1 || rank > SolarSpeedDefine.medalTexPathMap.Count)
		{
			Log.Instance.Warn((ELogModule)240, (ELogAuthor)65, "rank值超出奖牌资源索引范围", new ReadOnlySpan<(string, object)>(("rank", (object)rank)));
			return null;
		}
		return SolarSpeedDefine.medalTexPathMap[rank - 1];
	}

	public string? GetInstanceSubtitleTextIdByInstanceId(int instanceId)
	{
		int? levelIdByInstanceId = ConfigContext.GetLevelIdByInstanceId(instanceId);
		if (!levelIdByInstanceId.HasValue)
		{
			return null;
		}
		if (IsUnlockById(levelIdByInstanceId.Value))
		{
			if (ProtocolContext.GetRankingById(levelIdByInstanceId.Value) == 0)
			{
				return "LianjiPaokuReward_Level_NoRecords";
			}
			return "LianjiPaokuReward_Level_TopScore";
		}
		return "LianjiPaokuReward_Level_UnLock";
	}

	public string[]? GetInstanceSubtitleArgsByInstanceId(int instanceId)
	{
		int? levelIdByInstanceId = ConfigContext.GetLevelIdByInstanceId(instanceId);
		if (!levelIdByInstanceId.HasValue)
		{
			return null;
		}
		if (IsUnlockById(levelIdByInstanceId.Value))
		{
			if (ProtocolContext.GetRankingById(levelIdByInstanceId.Value) == 0)
			{
				return null;
			}
			return new string[1] { ProtocolContext.GetScoreById(levelIdByInstanceId.Value).ToString() };
		}
		string countDownText = TimeUtil.Instance.GetRemainTimeDataFormat3((double)ProtocolContext.GetStartTime(levelIdByInstanceId.Value) - TimeUtil.Instance.GetServerTime()).CountDownText;
		if (countDownText != null)
		{
			return new string[1] { countDownText };
		}
		return null;
	}

	public string? GetInstanceUnlockTextIdByInstanceId(int instanceId)
	{
		int? levelIdByInstanceId = ConfigContext.GetLevelIdByInstanceId(instanceId);
		if (!levelIdByInstanceId.HasValue)
		{
			return null;
		}
		if (IsUnlockById(levelIdByInstanceId.Value))
		{
			return InstanceDungeonConfig.Instance.GetUnlockConditionGroupHintText(instanceId);
		}
		return "LianjiPaokuReward_Level_UnLock";
	}

	public string[]? GetInstanceUnlockArgsByInstanceId(int instanceId)
	{
		int? levelIdByInstanceId = ConfigContext.GetLevelIdByInstanceId(instanceId);
		if (!levelIdByInstanceId.HasValue)
		{
			return null;
		}
		if (IsUnlockById(levelIdByInstanceId.Value))
		{
			return null;
		}
		string countDownText = TimeUtil.Instance.GetRemainTimeDataFormat3((double)ProtocolContext.GetStartTime(levelIdByInstanceId.Value) - TimeUtil.Instance.GetServerTime()).CountDownText;
		if (countDownText != null)
		{
			return new string[1] { countDownText };
		}
		return null;
	}

	public bool IsUnlockByInstanceId(int instanceId)
	{
		int? levelIdByInstanceId = ConfigContext.GetLevelIdByInstanceId(instanceId);
		if (!levelIdByInstanceId.HasValue)
		{
			return false;
		}
		return IsUnlockById(levelIdByInstanceId.Value);
	}

	public bool IsClickedById(int instanceId)
	{
		Dictionary<int, bool> player = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.SolarSpeedInstanceClicked);
		if (player == null)
		{
			return false;
		}
		bool value;
		return player.TryGetValue(instanceId, out value) & value;
	}

	public bool IsUnlockById(int id)
	{
		return (double)ProtocolContext.GetStartTime(id) < TimeUtil.Instance.GetServerTime();
	}

	public bool HasRedDotById(int id)
	{
		if (!IsClickedById(id))
		{
			return IsUnlockById(id);
		}
		return false;
	}

	public bool HasRedDotByInstanceId(int instanceId)
	{
		int? levelIdByInstanceId = ConfigContext.GetLevelIdByInstanceId(instanceId);
		if (!levelIdByInstanceId.HasValue)
		{
			return false;
		}
		return HasRedDotById(levelIdByInstanceId.Value);
	}

	public void SetCurrentChosenTabInRewardView(int id)
	{
		UiContext.CurrentChosenTabInRewardView = id;
	}

	public void SyncTeamParkourTaskNotify(TeamParkourTaskNotify msg)
	{
		ProtocolContext.ParseTeamParkourTaskNotify(msg);
	}

	public void SyncTeamParkourSettleNotify(TeamParkourSettleNotify msg)
	{
		ProtocolContext.ParseTeamParkourSettleNotify(msg);
	}

	public void SyncInstanceClicked(int instanceId)
	{
		int? levelIdByInstanceId = ConfigContext.GetLevelIdByInstanceId(instanceId);
		if (levelIdByInstanceId.HasValue && IsUnlockById(levelIdByInstanceId.Value))
		{
			Dictionary<int, bool> dictionary = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.SolarSpeedInstanceClicked);
			if (dictionary == null)
			{
				dictionary = new Dictionary<int, bool>();
			}
			if (!dictionary.ContainsKey(levelIdByInstanceId.Value))
			{
				dictionary.Add(levelIdByInstanceId.Value, value: true);
				LocalStorage.SetPlayer(ELocalStoragePlayerKey.SolarSpeedInstanceClicked, dictionary);
			}
		}
	}

	public void SyncAfterRewardedById(int id)
	{
		ProtocolContext.SetTaskStateRewardedById(id);
	}

	public ISolarSpeedRewardViewData BuildSolarSpeedRewardViewDataById(int id)
	{
		return new SolarSpeedRewardViewData
		{
			TitleTextId = ActivityTitleTextId,
			TitleIconPath = InstanceEntranceIconPath,
			Score = ProtocolContext.GetScoreById(id).ToString(),
			RewardPanelData = new SolarSpeedRewardPanelData
			{
				TabDataList = BuildTabCellPanelDataListInRewardView(id),
				RewardDataList = BuildRewardCellPanelDataListInRewardViewById(id)
			}
		};
	}

	private Nullable GetSettleFlagCfgByPlayerSettleInfo(PlayerSettleInfo msg)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		foreach (SettleFlag item in ConfigContext.SortedSettleCfgCache)
		{
			SettleFlag current = item;
			switch (current.Id)
			{
			case 1:
				if (msg.Finish && msg.ConsumeTime < current.Args)
				{
					return current;
				}
				break;
			case 2:
				if (msg.Ranking == current.Args)
				{
					return current;
				}
				break;
			case 4:
				if (msg.Ranking != 1 && msg.Finish)
				{
					return current;
				}
				break;
			case 6:
				if (msg.DistancePoints > current.Args && !msg.Finish)
				{
					return current;
				}
				break;
			case 7:
				return current;
			}
		}
		return null;
	}

	private bool GetRedDotStateInRewardViewById(int id)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Invalid comparison between Unknown and I4
		int[] array = (ConfigContext.CurrentCfgCache.TryGetValue(id, out var value) ? value.GetTaskListArray() : null);
		if (array == null)
		{
			return false;
		}
		int[] array2 = array;
		foreach (int id2 in array2)
		{
			if ((int)ProtocolContext.GetTaskStateById(id2).GetValueOrDefault() == 1)
			{
				return true;
			}
		}
		return false;
	}

	private bool GetRedDotStateInRewardViewBonus()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		foreach (int bonusReward in SolarSpeedDefine.bonusRewardList)
		{
			if ((int)ProtocolContext.GetTaskStateById(bonusReward).GetValueOrDefault() == 1)
			{
				return true;
			}
		}
		return false;
	}

	public ISolarSpeedResultViewData BuildSolarSpeedResultViewData()
	{
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, PlayerSettleInfo> playerSettleMsgCache = ProtocolContext.PlayerSettleMsgCache;
		List<ISolarSpeedRolePanelData> list = new List<ISolarSpeedRolePanelData>();
		foreach (var (_, val2) in playerSettleMsgCache)
		{
			int playerId = val2.PlayerId;
			int ranking = val2.Ranking;
			int index = ranking - 1;
			OnlineTeamData currentTeamListById = OnlineModel.Instance.GetCurrentTeamListById(playerId);
			bool flag = currentTeamListById?.IsSelf ?? false;
			int index2 = ((currentTeamListById != null) ? (currentTeamListById.PlayerNumber - 1) : 0);
			Nullable settleFlagCfgByPlayerSettleInfo = GetSettleFlagCfgByPlayerSettleInfo(val2);
			SolarSpeedRolePanelData solarSpeedRolePanelData = new SolarSpeedRolePanelData
			{
				Rank = ranking,
				PlayerId = playerId,
				IsAddButtonAvailable = (!flag && !FriendModel.Instance.IsMyFriend(playerId)),
				IsSelf = flag,
				BgPath = SolarSpeedDefine.rankBgPathMap[index],
				MedalTexturePath = SolarSpeedDefine.medalTexPathMap[index],
				MedalColorHex = SolarSpeedDefine.medalColorHex[index],
				FxColorHex = SolarSpeedDefine.fxColorHex[index],
				PlayerIndexIconPath = (flag ? SolarSpeedDefine.playerIndexSelfIconMap[index2] : SolarSpeedDefine.playerIndexIconMap[index2]),
				NameText = (currentTeamListById?.PlayerName ?? "")
			};
			object obj;
			SettleFlag valueOrDefault;
			if (!settleFlagCfgByPlayerSettleInfo.HasValue)
			{
				obj = null;
			}
			else
			{
				valueOrDefault = settleFlagCfgByPlayerSettleInfo.GetValueOrDefault();
				obj = valueOrDefault.Content;
			}
			if (obj == null)
			{
				obj = "";
			}
			solarSpeedRolePanelData.DescTextId = (string?)obj;
			object obj2;
			if (!settleFlagCfgByPlayerSettleInfo.HasValue)
			{
				obj2 = null;
			}
			else
			{
				valueOrDefault = settleFlagCfgByPlayerSettleInfo.GetValueOrDefault();
				obj2 = valueOrDefault.Title;
			}
			if (obj2 == null)
			{
				obj2 = "";
			}
			solarSpeedRolePanelData.TitleTextId = (string?)obj2;
			solarSpeedRolePanelData.IconData = new SolarSpeedRoleIconPanelData
			{
				IconPath = ((currentTeamListById == null) ? "" : PersonalModel.Instance.GetPlayerHeadData(currentTeamListById.HeadId, needLog: false).GetRoleHeadIconCircle())
			};
			SolarSpeedRolePanelData item = solarSpeedRolePanelData;
			list.Add(item);
		}
		list.Sort((ISolarSpeedRolePanelData a, ISolarSpeedRolePanelData b) => a.Rank - b.Rank);
		if (list.Count > 1)
		{
			ISolarSpeedRolePanelData value = list[0];
			list[0] = list[1];
			list[1] = value;
		}
		return new SolarSpeedResultViewData
		{
			RoleDataList = list,
			PanelType = () => new SolarSpeedRolePanel(),
			ConfirmClick = () =>
			{
				ActivitySolarSpeedController.Instance.HandleClickNextInResultView();
			}
		};
	}

	private List<ISolarSpeedTabCellPanelData> BuildTabCellPanelDataListInRewardView(int chosenLevelId)
	{
		List<ISolarSpeedTabCellPanelData> list = new List<ISolarSpeedTabCellPanelData>();
		SolarSpeedConfigContext configContext = ConfigContext;
		foreach (var (num2, _) in ConfigContext.CurrentCfgCache)
		{
			SolarSpeedTabCellPanelData item = new SolarSpeedTabCellPanelData
			{
				LevelId = num2,
				RomeNumberPath = (configContext.GetRomePathById(num2) ?? ""),
				TitleTextId = configContext.GetTitleTextIdById(num2),
				IsChosen = (num2 == chosenLevelId),
				IsRedDot = GetRedDotStateInRewardViewById(num2)
			};
			list.Add(item);
		}
		SolarSpeedTabCellPanelData item2 = new SolarSpeedTabCellPanelData
		{
			LevelId = 99,
			RomeNumberPath = "/Game/Aki/UI/UIResources/Common/Image/ComImg/T_ComRomeText_07.T_ComRomeText_07",
			TitleTextId = "LianjiPaoku_Bonus_Level_Title",
			IsChosen = (99 == chosenLevelId),
			IsRedDot = GetRedDotStateInRewardViewBonus()
		};
		list.Add(item2);
		return list;
	}

	private List<ISolarSpeedRewardCellPanelData> BuildRewardCellPanelDataListInRewardViewById(int id)
	{
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Invalid comparison between Unknown and I4
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Invalid comparison between Unknown and I4
		List<ISolarSpeedRewardCellPanelData> list = new List<ISolarSpeedRewardCellPanelData>();
		SolarSpeedConfigContext configContext = ConfigContext;
		foreach (int item2 in configContext.GetTaskListById(id))
		{
			SolarSpeedRewardCellPanelData solarSpeedRewardCellPanelData = new SolarSpeedRewardCellPanelData();
			solarSpeedRewardCellPanelData.RewardId = item2;
			solarSpeedRewardCellPanelData.TitleTextId = configContext.GetRewardTitleTextId(item2) ?? "";
			solarSpeedRewardCellPanelData.ProgressTextId = "LianjiPaoku_Reward_Desc";
			solarSpeedRewardCellPanelData.ProgressTextArgs = new string[2]
			{
				ProtocolContext.GetCurrentProgressById(item2).ToString(),
				ProtocolContext.GetCurrentProgressTargetById(item2).ToString()
			};
			solarSpeedRewardCellPanelData.ItemsData = configContext.GetRewardItemDataListById(item2).ToArray();
			solarSpeedRewardCellPanelData.ButtonTextId = "LianjiPaoku_Button_Receive";
			solarSpeedRewardCellPanelData.ButtonActive = (int)ProtocolContext.GetTaskStateById(item2).GetValueOrDefault() == 1;
			solarSpeedRewardCellPanelData.RightActive = ProtocolContext.GetTaskStateById(item2) == (Nullable)0;
			solarSpeedRewardCellPanelData.DoneSpriteActive = (int)ProtocolContext.GetTaskStateById(item2).GetValueOrDefault() == 2;
			SolarSpeedRewardCellPanelData item = solarSpeedRewardCellPanelData;
			list.Add(item);
		}
		list.Sort((ISolarSpeedRewardCellPanelData a, ISolarSpeedRewardCellPanelData b) => a.RewardId - b.RewardId);
		return list;
	}

	public ISolarSpeedActivitySubViewData BuildActivitySubViewData()
	{
		return new SolarSpeedActivitySubViewData
		{
			RewardTextId = "LianjiPaokuReward_9000_Preview",
			ButtonTextId = "PrefabTextItem_3950726357_Text",
			RewardRedDotStateGetter = () => HasRewardRedDot,
			ConfirmRedDotStateGetter = () => HasLevelRedDot,
			RewardProgressCurrentGetter = () => CurrentCompletedCount.ToString(),
			RewardProgressTextId = "parkour_award_2_1",
			RewardProgressTotal = TotalRewardCount.ToString()
		};
	}

	public ReachTargetData BuildSettleReachTargetData()
	{
		int currentRankPointsCache = ProtocolContext.CurrentRankPointsCache;
		int currentDistancePointsCache = ProtocolContext.CurrentDistancePointsCache;
		int num = currentRankPointsCache + currentDistancePointsCache;
		ReachTargetData reachTargetData = new ReachTargetData();
		int num2 = 2;
		List<IRewardExploreTargetReached> list = new List<IRewardExploreTargetReached>(num2);
		CollectionsMarshal.SetCount(list, num2);
		Span<IRewardExploreTargetReached> span = CollectionsMarshal.AsSpan(list);
		int num3 = 0;
		ref IRewardExploreTargetReached reference = ref span[num3];
		RewardExploreTargetReachedData rewardExploreTargetReachedData = new RewardExploreTargetReachedData();
		int num4 = 1;
		List<string> list2 = new List<string>(num4);
		CollectionsMarshal.SetCount(list2, num4);
		Span<string> span2 = CollectionsMarshal.AsSpan(list2);
		int index = 0;
		span2[index] = currentRankPointsCache.ToString();
		rewardExploreTargetReachedData.Target = list2;
		rewardExploreTargetReachedData.DescriptionTextId = "LianjiPaoku_End_RankScore";
		rewardExploreTargetReachedData.IsReached = true;
		reference = rewardExploreTargetReachedData;
		num3++;
		ref IRewardExploreTargetReached reference2 = ref span[num3];
		RewardExploreTargetReachedData rewardExploreTargetReachedData2 = new RewardExploreTargetReachedData();
		index = 1;
		List<string> list3 = new List<string>(index);
		CollectionsMarshal.SetCount(list3, index);
		span2 = CollectionsMarshal.AsSpan(list3);
		num4 = 0;
		span2[num4] = currentDistancePointsCache.ToString();
		rewardExploreTargetReachedData2.Target = list3;
		rewardExploreTargetReachedData2.DescriptionTextId = "LianjiPaoku_End_CompleteRank";
		rewardExploreTargetReachedData2.IsReached = true;
		reference2 = rewardExploreTargetReachedData2;
		reachTargetData.TargetReached = list;
		reachTargetData.IfNewRecord = num > GetHistoryHighScoreInSettleView();
		reachTargetData.FullScore = num;
		reachTargetData.RecordTextId = "LianjiPaoku_End_HistoryRank";
		return reachTargetData;
	}

	public static SolarSpeedModel GetOrCreateInstance()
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
		_Instance = new SolarSpeedModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SolarSpeedModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
