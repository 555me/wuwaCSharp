using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.RacingBets.Data;

public class RacingBetsSeasonData : ActivityBaseData
{
	private const int OPEN_TIP_KEY = 1;

	private int AccumulateBetsCashCount;

	private TItem BetItemData;

	private RacingBetsSeason SeasonConfig;

	private int HitNum;

	private readonly Dictionary<int, RacingBetsGroupMatchData> GroupMatchMap = new Dictionary<int, RacingBetsGroupMatchData>();

	private readonly Dictionary<int, RacingBetsLegMatchData> LegMatchMap = new Dictionary<int, RacingBetsLegMatchData>();

	private List<RacingBetsLegMatchData> LegMatchList = new List<RacingBetsLegMatchData>();

	private readonly Dictionary<ERacingBetsRewardType, RacingBetsGroupRewardData> RewardGroupDataMap = new Dictionary<ERacingBetsRewardType, RacingBetsGroupRewardData>();

	private readonly Dictionary<int, RacingBetsRewardData> RewardDataMap = new Dictionary<int, RacingBetsRewardData>();

	private List<int> RankListUpdateTime = new List<int>();

	private List<int> CloseSettleLegMatchIdList = new List<int>();

	private bool IsInit;

	protected override void PhraseEx(ActivityData data)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		RacingBetsActivityData racingBetsData = data.RacingBetsData;
		if (racingBetsData == null)
		{
			Log.Instance.Error((ELogModule)239, (ELogAuthor)79, "RacingBetsSeasonData初始化 无效activityInfo", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (IsInit)
		{
			Refresh(racingBetsData);
			return;
		}
		SeasonConfig = RacingBetsConfig.Instance.GetRacingBetsSeasonConfig(Id).Value;
		InitMatchData(new List<RacingBetsGroupMatchesInfo>((IEnumerable<RacingBetsGroupMatchesInfo>)racingBetsData.MatchInfos));
		RefreshPlayerData(racingBetsData.PlayerInfo);
		InitRewardData(new List<ConditionTaskData>((IEnumerable<ConditionTaskData>)racingBetsData.TaskDatas));
		InitRankUpdateTime(racingBetsData.RankListUpdateTime);
		InitCloseSettleLegMatchIdList(new List<int>((IEnumerable<int>)racingBetsData.CloseSettleMenuLegMatchList));
		RacingBetsModel.Instance.CheckMatchRedDot();
		RacingBetsModel.Instance.CheckRankRedDot();
		IsInit = true;
		EventSystem.Instance.Emit(EEventName.OnRacingBetsDataRefresh, this);
	}

	private void Refresh(RacingBetsActivityData activityInfo)
	{
		RefreshMatchData(new List<RacingBetsGroupMatchesInfo>((IEnumerable<RacingBetsGroupMatchesInfo>)activityInfo.MatchInfos));
		RefreshPlayerData(activityInfo.PlayerInfo);
		RefreshRewardData(new List<ConditionTaskData>((IEnumerable<ConditionTaskData>)activityInfo.TaskDatas));
		InitRankUpdateTime(activityInfo.RankListUpdateTime);
		RacingBetsModel.Instance.CheckMatchRedDot();
		RacingBetsModel.Instance.CheckRankRedDot();
		EventSystem.Instance.Emit(EEventName.OnRacingBetsDataRefresh, this);
	}

	public void RefreshMatchInfo(RacingBetsMatchInfoResponse message)
	{
		RefreshMatchData(new List<RacingBetsGroupMatchesInfo>((IEnumerable<RacingBetsGroupMatchesInfo>)message.MatchInfos));
	}

	protected override void OnActivityClose()
	{
		RacingBetsController.Instance.TryLeaveRacingBetsDungeon();
	}

	public override bool GetExDataRedPointShowState()
	{
		foreach (RacingBetsRewardData value in RewardDataMap.Values)
		{
			if (value.CanReceiveReward())
			{
				return true;
			}
		}
		RacingBetsLegMatchData curLegMatchData = GetCurLegMatchData();
		if (curLegMatchData == null)
		{
			return false;
		}
		ERacingBetsLegMatchState legMatchState = curLegMatchData.GetLegMatchState();
		if (legMatchState == ERacingBetsLegMatchState.BettingPeriod && curLegMatchData.BetDangoId == 0)
		{
			return true;
		}
		int player = LocalStorage.GetPlayer(ELocalStoragePlayerKey.RacingBetsWatchGameRecord, 0);
		if (legMatchState == ERacingBetsLegMatchState.MatchPeriod && curLegMatchData.Id > player)
		{
			return true;
		}
		int player2 = LocalStorage.GetPlayer(ELocalStoragePlayerKey.RacingBetsReplayGameRecord, 0);
		if (legMatchState == ERacingBetsLegMatchState.EndOfMatch && curLegMatchData.Id > player2)
		{
			return true;
		}
		return false;
	}

	private void InitMatchData(List<RacingBetsGroupMatchesInfo> matchInfos)
	{
		if (matchInfos == null || matchInfos.Count <= 0)
		{
			Log.Instance.Error((ELogModule)239, (ELogAuthor)79, "RacingBetsSeasonData初始化 无效matchInfos", default(ReadOnlySpan<(string, object)>));
			return;
		}
		GroupMatchMap.Clear();
		LegMatchMap.Clear();
		LegMatchList = new List<RacingBetsLegMatchData>();
		foreach (RacingBetsGroupMatchesInfo matchInfo in matchInfos)
		{
			RacingBetsGroupMatchData racingBetsGroupMatchData = new RacingBetsGroupMatchData();
			racingBetsGroupMatchData.Init(matchInfo);
			List<RacingBetsLegMatchData> legMatchList = racingBetsGroupMatchData.GetLegMatchList();
			GroupMatchMap.Add(racingBetsGroupMatchData.Id, racingBetsGroupMatchData);
			if (legMatchList == null || legMatchList.Count <= 0)
			{
				Log.Instance.Error((ELogModule)239, (ELogAuthor)79, "RacingBetsSeasonData初始化 无效legMatchList", default(ReadOnlySpan<(string, object)>));
				continue;
			}
			foreach (RacingBetsLegMatchData item in legMatchList)
			{
				LegMatchMap.Add(item.Id, item);
				LegMatchList.Add(item);
			}
		}
		UpdateGroupMatchDangoSource();
		LegMatchList.Sort((RacingBetsLegMatchData a, RacingBetsLegMatchData b) => (!(a.BetsStartTime < b.BetsStartTime)) ? ((a.BetsStartTime > b.BetsStartTime) ? 1 : 0) : (-1));
	}

	private void UpdateGroupMatchDangoSource()
	{
		foreach (RacingBetsGroupMatchData value in GroupMatchMap.Values)
		{
			int advancedNextGroupMatchId = value.AdvancedNextGroupMatchId;
			if (advancedNextGroupMatchId != 0)
			{
				GetGroupMatchData(advancedNextGroupMatchId)?.PushSourceAdvancedGroupMatchId(value.Id);
			}
			int loserNextGroupMatchId = value.LoserNextGroupMatchId;
			if (loserNextGroupMatchId != 0)
			{
				GetGroupMatchData(loserNextGroupMatchId)?.PushSourceLossGroupMatchId(value.Id);
			}
		}
	}

	private void RefreshMatchData(List<RacingBetsGroupMatchesInfo> matchInfos)
	{
		if (matchInfos == null || matchInfos.Count <= 0)
		{
			Log.Instance.Error((ELogModule)239, (ELogAuthor)79, "RacingBetsSeasonData刷新 无效matchInfos", default(ReadOnlySpan<(string, object)>));
			return;
		}
		foreach (RacingBetsGroupMatchesInfo matchInfo in matchInfos)
		{
			GetGroupMatchData(matchInfo.GroupMatchId).Refresh(matchInfo);
			foreach (RacingBetsLegMatchesInfo item in matchInfo.LegMatchesInfo)
			{
				GetLegMatchData(item.Id).Refresh(item);
			}
		}
	}

	public void RefreshPlayerData(RacingBetPlayerInfo playerInfo)
	{
		BetItemData = new TItem(new InventoryDefine.GetItemData(SeasonConfig.Id, 0), playerInfo.CurCash);
		AccumulateBetsCashCount = playerInfo.TotalCash;
		HitNum = playerInfo.HitNum;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("AccumulateBetsCashCount", AccumulateBetsCashCount);
		buffer[1] = ("HitNum", HitNum);
		instance.Info((ELogModule)239, (ELogAuthor)59, "RacingBetsSeasonData刷新玩家数据", (ReadOnlySpan<(string, object)>)buffer);
		RefreshBetsInfo(new List<RacingBetsGearInfo>((IEnumerable<RacingBetsGearInfo>)playerInfo.GearInfo));
	}

	private void RefreshBetsInfo(List<RacingBetsGearInfo> betsInfo)
	{
		foreach (RacingBetsGearInfo item in betsInfo)
		{
			GetLegMatchData(item.LegMatchesId).RefreshBetInfo(item);
		}
	}

	private void InitRewardData(List<ConditionTaskData> taskDataList)
	{
		RewardDataMap.Clear();
		RewardGroupDataMap.Clear();
		foreach (ConditionTaskData taskData in taskDataList)
		{
			RacingBetsRewardData racingBetsRewardData = new RacingBetsRewardData(taskData.Id);
			racingBetsRewardData.Refresh(taskData);
			RewardDataMap.Add(taskData.Id, racingBetsRewardData);
			GetGroupRewardData(racingBetsRewardData.GetRewardType()).AddRewardData(racingBetsRewardData);
		}
	}

	public void RefreshRewardData(IEnumerable<ConditionTaskData> taskDataList)
	{
		foreach (ConditionTaskData taskData in taskDataList)
		{
			GetRewardData(taskData.Id).Refresh(taskData);
		}
	}

	private void InitRankUpdateTime(RepeatedField<long> rankTimeList)
	{
		int count = rankTimeList.Count;
		RankListUpdateTime = new List<int>(count);
		for (int i = 0; i < count; i++)
		{
			RankListUpdateTime.Add((int)MathUtils.Instance.LongToNumber(rankTimeList[i]));
		}
	}

	private void InitCloseSettleLegMatchIdList(List<int> closeSettleLegMatchIdList)
	{
		CloseSettleLegMatchIdList = closeSettleLegMatchIdList;
	}

	public void AddCloseSettleLegMatchId(int legMatchId)
	{
		if (!CloseSettleLegMatchIdList.Contains(legMatchId))
		{
			CloseSettleLegMatchIdList.Add(legMatchId);
		}
	}

	public TItem GetBetItemData()
	{
		return BetItemData;
	}

	public RacingBetsSeason GetSeasonConfig()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return SeasonConfig;
	}

	public int GetTotalBetCount()
	{
		return AccumulateBetsCashCount;
	}

	public RacingBetsGroupMatchData? GetGroupMatchData(int matchId)
	{
		if (!GroupMatchMap.TryGetValue(matchId, out RacingBetsGroupMatchData value))
		{
			Log.Instance.Error((ELogModule)239, (ELogAuthor)59, "RacingBetsSeasonData 无效matchId", new ReadOnlySpan<(string, object)>(("matchId", (object)matchId)));
		}
		return value;
	}

	public RacingBetsLegMatchData? GetLegMatchData(int legMatchId)
	{
		if (!LegMatchMap.TryGetValue(legMatchId, out RacingBetsLegMatchData value))
		{
			Log.Instance.Error((ELogModule)239, (ELogAuthor)59, "RacingBetsSeasonData 无效legMatchId", new ReadOnlySpan<(string, object)>(("legMatchId", (object)legMatchId)));
		}
		return value;
	}

	public RacingBetsLegMatchData? GetCurLegMatchData()
	{
		int curLegMatchDataIndex = GetCurLegMatchDataIndex();
		return GetLegMatchDataByIndex(curLegMatchDataIndex);
	}

	public int GetCurLegMatchDataIndex()
	{
		for (int num = LegMatchList.Count - 1; num >= 0; num--)
		{
			ERacingBetsLegMatchState legMatchState = LegMatchList[num].GetLegMatchState();
			if (legMatchState != ERacingBetsLegMatchState.NotOpen && legMatchState != ERacingBetsLegMatchState.EndOfMatch && legMatchState != ERacingBetsLegMatchState.End)
			{
				return num;
			}
		}
		return LegMatchList.Count - 1;
	}

	public RacingBetsLegMatchData? GetLegMatchDataByIndex(int index)
	{
		if (index < 0 || index > LegMatchList.Count)
		{
			return null;
		}
		return LegMatchList[index];
	}

	public (int, int) GetCurLegMatchRankOpenTime()
	{
		int curLegMatchDataIndex = GetCurLegMatchDataIndex();
		if (curLegMatchDataIndex >= RankListUpdateTime.Count)
		{
			return (0, 0);
		}
		int item = RankListUpdateTime[curLegMatchDataIndex];
		int item2 = ((curLegMatchDataIndex + 1 < RankListUpdateTime.Count) ? RankListUpdateTime[curLegMatchDataIndex + 1] : 0);
		return (item, item2);
	}

	public int GetNextRankUpdateTime()
	{
		double serverTime = TimeUtil.Instance.GetServerTime();
		foreach (int item in RankListUpdateTime)
		{
			if (serverTime < (double)item)
			{
				return item;
			}
		}
		return -1;
	}

	public bool CheckRankOpen()
	{
		double serverTime = TimeUtil.Instance.GetServerTime();
		if (RankListUpdateTime.Count <= 0)
		{
			return false;
		}
		int num = RankListUpdateTime[0];
		return serverTime >= (double)num;
	}

	public List<RacingBetsLegMatchData>? GetReverseLegMatchList()
	{
		if (LegMatchList == null || LegMatchList.Count <= 0)
		{
			return null;
		}
		List<RacingBetsLegMatchData> list = new List<RacingBetsLegMatchData>();
		for (int num = LegMatchList.Count - 1; num >= 0; num--)
		{
			list.Add(LegMatchList[num]);
		}
		return list;
	}

	public bool IsFinalLegMatch(int legMatchId)
	{
		RacingBetsLegMatchData legMatchData = GetLegMatchData(legMatchId);
		if (legMatchData == null)
		{
			return false;
		}
		int count = LegMatchList.Count;
		for (int i = 0; i < count; i++)
		{
			if (legMatchData == LegMatchList[i])
			{
				return i == count - 1;
			}
		}
		return false;
	}

	public int GetNextLegMatchIndex(int legMatchId)
	{
		for (int i = 0; i < LegMatchList.Count; i++)
		{
			if (LegMatchList[i].Id == legMatchId)
			{
				return i + 1;
			}
		}
		return -1;
	}

	public RacingBetsLegMatchData? GetNextLegMatchData(int legMatchId)
	{
		int nextLegMatchIndex = GetNextLegMatchIndex(legMatchId);
		return GetLegMatchDataByIndex(nextLegMatchIndex);
	}

	public RacingBetsLegMatchData? GetEndOfMatchLegMatchData()
	{
		foreach (RacingBetsLegMatchData legMatch in LegMatchList)
		{
			if (legMatch.GetLegMatchState() == ERacingBetsLegMatchState.EndOfMatch)
			{
				return legMatch;
			}
		}
		return null;
	}

	public RacingBetsRewardData? GetRewardData(int rewardId)
	{
		if (!RewardDataMap.TryGetValue(rewardId, out RacingBetsRewardData value))
		{
			Log.Instance.Error((ELogModule)239, (ELogAuthor)59, "RacingBetsSeasonData 无效rewardId", new ReadOnlySpan<(string, object)>(("rewardId", (object)rewardId)));
		}
		return value;
	}

	public RacingBetsGroupRewardData GetGroupRewardData(ERacingBetsRewardType rewardType)
	{
		if (!RewardGroupDataMap.TryGetValue(rewardType, out RacingBetsGroupRewardData value))
		{
			value = new RacingBetsGroupRewardData((int)rewardType);
			RewardGroupDataMap.Add(rewardType, value);
			return value;
		}
		return value;
	}

	public int GetHitNum()
	{
		return HitNum;
	}

	public int GetCurrencyItemId()
	{
		return SeasonConfig.MoneyId;
	}

	public int GetCurrencyCount()
	{
		return InventoryModel.Instance.GetCommonItemCount(SeasonConfig.MoneyId);
	}

	public int GetBetCostCount(RacingBettingGear gearConfig)
	{
		return (int)Math.Ceiling((double)(GetCurrencyCount() * gearConfig.Odds) / 100.0);
	}

	public bool GetActivityTipNeedShowState()
	{
		if (CheckIfInOpenTime() && CheckIfInShowTime())
		{
			return ActivityModel.Instance.GetActivityCacheData(Id, 0, 1, 0, 0) == 0;
		}
		return false;
	}

	public bool CheckLegMatchIsCloseSettle(int legMatchId)
	{
		return CloseSettleLegMatchIdList.Contains(legMatchId);
	}

	public RacingBetsLegMatchData? GetLegMatchDataForMatchStateText()
	{
		RacingBetsLegMatchData curLegMatchData = GetCurLegMatchData();
		if (curLegMatchData == null)
		{
			return null;
		}
		ERacingBetsLegMatchState legMatchState = curLegMatchData.GetLegMatchState();
		if (IsFinalLegMatch(curLegMatchData.Id) && legMatchState == ERacingBetsLegMatchState.EndOfMatch)
		{
			return curLegMatchData;
		}
		RacingBetsLegMatchData endOfMatchLegMatchData = GetEndOfMatchLegMatchData();
		RacingBetsLegMatchData racingBetsLegMatchData = ((legMatchState == ERacingBetsLegMatchState.BettingPeriod) ? curLegMatchData : null);
		if (endOfMatchLegMatchData != null && racingBetsLegMatchData != null && endOfMatchLegMatchData.Id != racingBetsLegMatchData.Id)
		{
			if (CheckLegMatchIsCloseSettle(endOfMatchLegMatchData.Id))
			{
				return racingBetsLegMatchData;
			}
			return endOfMatchLegMatchData;
		}
		return curLegMatchData;
	}

	public string GetMatchStateDisplayText()
	{
		RacingBetsLegMatchData legMatchDataForMatchStateText = GetLegMatchDataForMatchStateText();
		if (legMatchDataForMatchStateText == null)
		{
			return "";
		}
		return GetMatchStateDisplayTextForLeg(legMatchDataForMatchStateText);
	}

	public static string GetMatchStateDisplayTextForEntranceActivityId(int activityId)
	{
		if (!(ActivityModel.Instance.GetActivityById(activityId) is RacingBetsSeasonData racingBetsSeasonData))
		{
			return RacingBetsModel.Instance.GetRacingBetsSeasonData()?.GetMatchStateDisplayText() ?? "";
		}
		return racingBetsSeasonData.GetMatchStateDisplayText();
	}

	public string GetMatchStateDisplayTextForLeg(RacingBetsLegMatchData legMatchData)
	{
		ERacingBetsLegMatchState legMatchState = legMatchData.GetLegMatchState();
		bool isFinalMatch = IsFinalLegMatch(legMatchData.Id);
		string matchStateTimeTextKey = GetMatchStateTimeTextKey(legMatchState, isFinalMatch);
		if (string.IsNullOrEmpty(matchStateTimeTextKey))
		{
			return "";
		}
		double legRemindTime = legMatchData.GetLegRemindTime();
		if ((legMatchState == ERacingBetsLegMatchState.BettingPeriod || legMatchState == ERacingBetsLegMatchState.EndOfBetting) && legRemindTime > 0.0)
		{
			string multiTextByKey = TextConfig.Instance.GetMultiTextByKey(matchStateTimeTextKey);
			if (multiTextByKey == null)
			{
				return "";
			}
			string text = TimeUtil.Instance.GetRemainTimeDataFormat3(legRemindTime).CountDownText ?? "";
			return StringUtils.Format(multiTextByKey, new string[1] { text });
		}
		return TextConfig.Instance.GetMultiTextByKey(matchStateTimeTextKey) ?? "";
	}

	private static string GetMatchStateTimeTextKey(ERacingBetsLegMatchState state, bool isFinalMatch)
	{
		switch (state)
		{
		case ERacingBetsLegMatchState.BettingPeriod:
			return "Dango_ActivityPage_StatusTime_Bet";
		case ERacingBetsLegMatchState.EndOfBetting:
			return "Dango_ActivityPage_StatusTime_Wait";
		case ERacingBetsLegMatchState.MatchPeriod:
			return "Dango_ActivityPage_StatusTime_Race";
		case ERacingBetsLegMatchState.EndOfMatch:
			if (!isFinalMatch)
			{
				return "Dango_ActivityPage_StatusTime_RaceEnd";
			}
			return "Dango_ActivityPage_StatusTime_FinalRaceEnd";
		default:
			Log.Instance.Error((ELogModule)239, (ELogAuthor)79, "当前比赛处于notOpen|end状态", new ReadOnlySpan<(string, object)>(("state", (object)state)));
			return "";
		}
	}
}
