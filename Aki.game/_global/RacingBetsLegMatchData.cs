using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Dango.DangoLogic;
using CSharpScript.Game.Module.RacingBets;
using CSharpScript.Game.Module.RacingBets.Data;

public class RacingBetsLegMatchData
{
	private int IdInternal;

	private bool HasBettingInternal;

	private int BetDangoIdInternal;

	private int BetGearIdInternal;

	private int BetGearCashInternal;

	private double NextOddsRateRefreshTimeInternal;

	private bool IsFinalOddsRefreshInternal;

	private int OddsInternal;

	private string OddsVersionInternal = "";

	private int LeaveCancelNumInternal;

	private int OddsRewardInternal;

	private double MatchWholeStartTimeInternal;

	private double MatchWholeEndTimeInternal;

	private double BetsStartTimeInternal;

	private double BetsEndTimeInternal;

	private double MatchStartTimeInternal;

	private double MatchEndTimeInternal;

	private RacingBetsLegMatches LegMatchConfig;

	private List<int> DangoRank = new List<int>();

	private RacingBetsGroupMatchData ParentMatchData;

	private readonly List<IRacingBetsDangoActorData> DangoActorDataList = new List<IRacingBetsDangoActorData>();

	private readonly List<IRacingBetsDangoActorData> AllDangoActorDataList = new List<IRacingBetsDangoActorData>();

	private IRacingBetsDangoActorData? AbuDangoData;

	public int Id => IdInternal;

	public string Name => LegMatchConfig.Name;

	public string ShortName => LegMatchConfig.ShortName;

	public string SimpleName => LegMatchConfig.SimpleName;

	public int Type => LegMatchConfig.Type;

	public ERacingBetsGroupMatchType GroupMatchType => ParentMatchData.MatchType;

	public RacingBetsGroupMatchData ParentGroupMatchData => ParentMatchData;

	public double BetsStartTime => BetsStartTimeInternal;

	public double BetsEndTime => BetsEndTimeInternal;

	public double MatchStartTime => MatchStartTimeInternal;

	public double MatchEndTime => MatchEndTimeInternal;

	public bool HasBetting => HasBettingInternal;

	public int BetDangoId => BetDangoIdInternal;

	public string MatchBtnBgPath => LegMatchConfig.BtnBgPath;

	public int BetGearId => BetGearIdInternal;

	public int BetGearCash => BetGearCashInternal;

	public double NextOddsRateRefreshTime => NextOddsRateRefreshTimeInternal;

	public bool IsFinalOddsRefresh => IsFinalOddsRefreshInternal;

	public int Odds => OddsInternal;

	public string OddsVersion => OddsVersionInternal;

	public int LeaveCancelNum => LeaveCancelNumInternal;

	public int OddsReward => OddsRewardInternal;

	public int GetBetDangoRank()
	{
		if (DangoRank.Count < 0)
		{
			return 0;
		}
		int result = 0;
		for (int i = 0; i < DangoRank.Count; i++)
		{
			if (BetDangoId == DangoRank[i])
			{
				result = i + 1;
				break;
			}
		}
		return result;
	}

	public void Init(RacingBetsLegMatchesInfo legMatchInfo, RacingBetsGroupMatchData matchData)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		IdInternal = legMatchInfo.Id;
		LegMatchConfig = RacingBetsConfig.Instance.GetRacingBetsLegMatches(IdInternal).Value;
		ParentMatchData = matchData;
		MatchWholeStartTimeInternal = MathUtils.Instance.LongToBigInt(legMatchInfo.LegMatchWholeTime.BeginTime);
		MatchWholeEndTimeInternal = MathUtils.Instance.LongToBigInt(legMatchInfo.LegMatchWholeTime.EndTime);
		BetsStartTimeInternal = MathUtils.Instance.LongToBigInt(legMatchInfo.GearStartEndTime.BeginTime);
		BetsEndTimeInternal = MathUtils.Instance.LongToBigInt(legMatchInfo.GearStartEndTime.EndTime);
		MatchStartTimeInternal = MathUtils.Instance.LongToBigInt(legMatchInfo.MatchStartEndTime.BeginTime);
		MatchEndTimeInternal = MathUtils.Instance.LongToBigInt(legMatchInfo.MatchStartEndTime.EndTime);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray7<(string, object)> buffer = default;
		buffer[0] = ("Id", Id);
		buffer[1] = ("MatchWholeStartTimeInternal", MatchWholeStartTimeInternal);
		buffer[2] = ("MatchWholeEndTimeInternal", MatchWholeEndTimeInternal);
		buffer[3] = ("BetsStartTimeInternal", BetsStartTimeInternal);
		buffer[4] = ("BetsEndTimeInternal", BetsEndTimeInternal);
		buffer[5] = ("MatchStartTimeInternal", MatchStartTimeInternal);
		buffer[6] = ("MatchEndTimeInternal", MatchEndTimeInternal);
		instance.Info((ELogModule)239, (ELogAuthor)79, "RacingBetsLegMatchData Init", (ReadOnlySpan<(string, object)>)buffer);
		Refresh(legMatchInfo);
	}

	public void RefreshBetInfo(RacingBetsGearInfo info)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray8<(string, object)> buffer = default;
		buffer[0] = ("Id", Id);
		buffer[1] = ("BetDangoId", info.DangoId);
		buffer[2] = ("BetGearId", info.BettingGearId);
		buffer[3] = ("BetGearCash", info.BettingGearCash);
		buffer[4] = ("Odds", info.Odds);
		buffer[5] = ("OddsVersion", info.OddsVersion);
		buffer[6] = ("LeaveCancelNum", info.LeaveCancelNum);
		buffer[7] = ("OddsReward", info.OddsReward);
		instance.Info((ELogModule)239, (ELogAuthor)59, "RacingBetsLegMatchData刷新下注信息", (ReadOnlySpan<(string, object)>)buffer);
		HasBettingInternal = info.DangoId > 0;
		BetDangoIdInternal = info.DangoId;
		BetGearIdInternal = info.BettingGearId;
		BetGearCashInternal = info.BettingGearCash;
		OddsInternal = info.Odds;
		OddsVersionInternal = info.OddsVersion;
		LeaveCancelNumInternal = info.LeaveCancelNum;
		OddsRewardInternal = info.OddsReward;
	}

	public void RefreshLegMatchResultNotify(RacingBetLegMatchResultNotify data)
	{
		BetDangoIdInternal = data.BetDangoId;
		BetGearCashInternal = data.BetCount;
		OddsRewardInternal = data.Reward;
	}

	public void Refresh(RacingBetsLegMatchesInfo legMatchInfo)
	{
		DangoRank = new List<int>((IEnumerable<int>)legMatchInfo.DangoRank);
		long num = MathUtils.Instance.LongToBigInt(legMatchInfo.NextOddsTime);
		double serverTimeStamp = TimeUtil.Instance.GetServerTimeStamp();
		IsFinalOddsRefreshInternal = serverTimeStamp >= (double)num;
		NextOddsRateRefreshTimeInternal = num;
		OddsVersionInternal = legMatchInfo.OddsVersion;
		RefreshDangoActorInfo(new List<RacingBetsDangoInfo>((IEnumerable<RacingBetsDangoInfo>)legMatchInfo.DangoInfo));
	}

	public void RefreshDangoOdds(RacingBetsUpdateOddsResponse info)
	{
		long num = MathUtils.Instance.LongToBigInt(info.NextOddsTime);
		double serverTimeStamp = TimeUtil.Instance.GetServerTimeStamp();
		IsFinalOddsRefreshInternal = serverTimeStamp >= (double)num;
		NextOddsRateRefreshTimeInternal = num;
		OddsVersionInternal = info.OddsVersion;
		RefreshDangoActorInfo(new List<RacingBetsDangoInfo>((IEnumerable<RacingBetsDangoInfo>)info.DangoInfo));
	}

	private void RefreshDangoActorInfo(List<RacingBetsDangoInfo> dangoInfo)
	{
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		Dango valueOrDefault;
		if (DangoActorDataList.Count <= 0 && AbuDangoData == null)
		{
			int num = 0;
			{
				foreach (RacingBetsDangoInfo item2 in dangoInfo)
				{
					Nullable val = DangoConfig.Instance?.GetDangoById(item2.Id);
					if (val.HasValue)
					{
						valueOrDefault = val.GetValueOrDefault();
						if (valueOrDefault.Type == 1)
						{
							AbuDangoData = new RacingBetsDangoActorData
							{
								UiModelUseWay = EUiModelUseWay.OddsDango,
								DangoId = item2.Id,
								Odds = 0,
								DangoPointCase = "DangoCase7",
								DangoCamera = "Camera_DangoFocus_7",
								IsAbuDango = true
							};
							AllDangoActorDataList.Add(AbuDangoData);
							continue;
						}
					}
					string dangoPointCase = $"DangoCase{num + 1}";
					string dangoCamera = $"Camera_DangoFocus_{num + 1}";
					float dangoOffset = RacingBetsDefine.RacingBetsDangoOddsOffsetList[num];
					RacingBetsDangoActorData item = new RacingBetsDangoActorData
					{
						UiModelUseWay = EUiModelUseWay.OddsDango,
						DangoId = item2.Id,
						Odds = item2.Odds,
						DangoPointCase = dangoPointCase,
						DangoCamera = dangoCamera,
						DangoOffset = dangoOffset,
						IsAbuDango = false
					};
					DangoActorDataList.Add(item);
					AllDangoActorDataList.Add(item);
					num++;
				}
				return;
			}
		}
		foreach (RacingBetsDangoInfo item3 in dangoInfo)
		{
			Nullable val2 = DangoConfig.Instance?.GetDangoById(item3.Id);
			if (val2.HasValue)
			{
				valueOrDefault = val2.GetValueOrDefault();
				if (valueOrDefault.Type == 1)
				{
					continue;
				}
			}
			IRacingBetsDangoActorData dangoActorData = GetDangoActorData(item3.Id);
			if (dangoActorData != null)
			{
				dangoActorData.Odds = item3.Odds;
			}
		}
	}

	public void RefreshLegMatchResult(MatchResult matchResult)
	{
		DangoRank = new List<int>((IEnumerable<int>)matchResult.DangoRank);
	}

	public ERacingBetsLegMatchState GetLegMatchState()
	{
		double serverTimeStamp = TimeUtil.Instance.GetServerTimeStamp();
		if (serverTimeStamp < MatchWholeStartTimeInternal)
		{
			return ERacingBetsLegMatchState.NotOpen;
		}
		if (serverTimeStamp < BetsEndTimeInternal)
		{
			return ERacingBetsLegMatchState.BettingPeriod;
		}
		if (serverTimeStamp < MatchStartTimeInternal)
		{
			return ERacingBetsLegMatchState.EndOfBetting;
		}
		if (serverTimeStamp < MatchEndTimeInternal)
		{
			if (DangoRank.Count <= 0)
			{
				return ERacingBetsLegMatchState.MatchPeriod;
			}
			return ERacingBetsLegMatchState.EndOfMatch;
		}
		if (serverTimeStamp < MatchWholeEndTimeInternal)
		{
			if (DangoRank.Count > 0)
			{
				return ERacingBetsLegMatchState.EndOfMatch;
			}
			return ERacingBetsLegMatchState.MatchPeriod;
		}
		return ERacingBetsLegMatchState.End;
	}

	public double GetLegRemindTime()
	{
		RacingBetsSeasonData racingBetsSeasonData = RacingBetsModel.Instance.GetRacingBetsSeasonData();
		if (racingBetsSeasonData == null)
		{
			return 0.0;
		}
		double serverTimeStamp = TimeUtil.Instance.GetServerTimeStamp();
		if (serverTimeStamp < BetsStartTimeInternal || DangoActorDataList.Count <= 0)
		{
			return TimeUtil.Instance.SetTimeSecond(BetsStartTimeInternal - serverTimeStamp);
		}
		if (serverTimeStamp < BetsEndTimeInternal)
		{
			return TimeUtil.Instance.SetTimeSecond(BetsEndTimeInternal - serverTimeStamp);
		}
		if (serverTimeStamp < MatchStartTimeInternal)
		{
			return TimeUtil.Instance.SetTimeSecond(MatchStartTimeInternal - serverTimeStamp);
		}
		if (DangoRank.Count <= 0 && serverTimeStamp < MatchEndTimeInternal)
		{
			return TimeUtil.Instance.SetTimeSecond(MatchEndTimeInternal - serverTimeStamp);
		}
		RacingBetsLegMatchData nextLegMatchData = racingBetsSeasonData.GetNextLegMatchData(IdInternal);
		if (nextLegMatchData != null)
		{
			return TimeUtil.Instance.SetTimeSecond(nextLegMatchData.BetsStartTimeInternal - serverTimeStamp);
		}
		return 0.0;
	}

	public bool IsLegMatchFinished()
	{
		ERacingBetsLegMatchState legMatchState = GetLegMatchState();
		if (legMatchState != ERacingBetsLegMatchState.EndOfMatch)
		{
			return legMatchState == ERacingBetsLegMatchState.End;
		}
		return true;
	}

	private string GetResultShowGroupName(int groupMatchId)
	{
		return RacingBetsModel.Instance.GetRacingBetsGroupMatchData(groupMatchId)?.ShortName ?? "";
	}

	private bool IsLastLegMatchInGroup()
	{
		List<RacingBetsLegMatchData> legMatchList = ParentMatchData.GetLegMatchList();
		if (legMatchList.Count > 0)
		{
			return legMatchList[legMatchList.Count - 1].Id == IdInternal;
		}
		return false;
	}

	public List<IRacingBetsLegMatchResultData> GetLegMatchResultList()
	{
		List<int> promoteDangoList = ParentMatchData.GetPromoteDangoList();
		List<IRacingBetsLegMatchResultData> list = new List<IRacingBetsLegMatchResultData>();
		bool flag = RacingBetsModel.Instance.IsFinalLegMatch(IdInternal);
		bool flag2 = IsLastLegMatchInGroup();
		RacingBetsGroupMatchData parentMatchData = ParentMatchData;
		ERacingBetsLegMatchResultType resultShowType = (flag2 ? parentMatchData.ResultShowType : ERacingBetsLegMatchResultType.Hidden);
		int advancedNextGroupMatchId = parentMatchData.AdvancedNextGroupMatchId;
		int loserNextGroupMatchId = parentMatchData.LoserNextGroupMatchId;
		for (int i = 0; i < DangoRank.Count; i++)
		{
			int num = DangoRank[i];
			bool hasAdvanced = promoteDangoList.Contains(num);
			RacingBetsLegMatchResultData item = new RacingBetsLegMatchResultData
			{
				DangoId = num,
				Rank = i + 1,
				HasAdvanced = hasAdvanced,
				LegMatchType = (ERacingBetsLegMatchType)Type,
				IsChampion = (flag && i == 0),
				ResultShowType = resultShowType,
				AdvancedNextMatchName = ((advancedNextGroupMatchId > 0) ? GetResultShowGroupName(advancedNextGroupMatchId) : ""),
				LoserNextMatchName = ((loserNextGroupMatchId > 0) ? GetResultShowGroupName(loserNextGroupMatchId) : "")
			};
			list.Add(item);
		}
		return list;
	}

	public int GetChampionDangoId()
	{
		if (DangoRank.Count <= 0)
		{
			Log.Instance.Error((ELogModule)239, (ELogAuthor)59, "半场赛没有排名数据", new ReadOnlySpan<(string, object)>(("LegMatchId", (object)Id)));
			return 0;
		}
		return DangoRank[0];
	}

	public IRacingBetsDangoActorData? GetDangoActorData(int dangoId)
	{
		foreach (IRacingBetsDangoActorData dangoActorData in DangoActorDataList)
		{
			if (dangoActorData.DangoId == dangoId)
			{
				return dangoActorData;
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("MatchId", Id);
		buffer[1] = ("DangoId", dangoId);
		instance.Error((ELogModule)239, (ELogAuthor)59, "RacingBetsLegMatchData Invalid DangoId", (ReadOnlySpan<(string, object)>)buffer);
		return null;
	}

	public List<IRacingBetsDangoActorData> GetAllDangoActorDataList()
	{
		return AllDangoActorDataList;
	}

	public int GetOddsRewardCount()
	{
		return (int)Math.Ceiling((double)(BetGearCash * Odds) / 100.0);
	}

	public ERacingBetsMainViewShowType GetRacingBetsMainViewActorShowType(ERacingBetsLegMatchState matchState)
	{
		if (RacingBetsModel.Instance.IsFinalLegMatch(IdInternal) && (matchState == ERacingBetsLegMatchState.EndOfMatch || matchState == ERacingBetsLegMatchState.End))
		{
			return ERacingBetsMainViewShowType.OneDango;
		}
		if (matchState == ERacingBetsLegMatchState.EndOfMatch)
		{
			return ERacingBetsMainViewShowType.OneDango;
		}
		return ERacingBetsMainViewShowType.SixDango;
	}

	public string GetMainViewCameraHandleName(ERacingBetsMainViewShowType showType)
	{
		if (showType == ERacingBetsMainViewShowType.OneDango)
		{
			return "Camera_DangoFocus_RaceEnd";
		}
		return "Camera_DangoPreview_6Player";
	}

	public IRacingBetsDangoActorData? GetChampionDangoActorData()
	{
		if (DangoRank.Count <= 0)
		{
			Log.Instance.Error((ELogModule)239, (ELogAuthor)59, "半场赛没有排名数据", new ReadOnlySpan<(string, object)>(("LegMatchId", (object)Id)));
			return null;
		}
		return new RacingBetsDangoActorData
		{
			UiModelUseWay = EUiModelUseWay.Dango,
			DangoId = DangoRank[0],
			Odds = 0,
			DangoPointCase = "DangoChampionCase",
			DangoCamera = "",
			DangoOffset = 0f
		};
	}

	public (string Text, int DangoId) GetDangoBroadcastText()
	{
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		if (DangoRank.Count > 0)
		{
			num = DangoRank[0];
		}
		else
		{
			int index = new Random().Next(DangoActorDataList.Count);
			num = DangoActorDataList[index].DangoId;
		}
		string item = "";
		Nullable racingBetsDangoBroadcast = RacingBetsConfig.Instance.GetRacingBetsDangoBroadcast(num);
		if (!racingBetsDangoBroadcast.HasValue)
		{
			return (Text: item, DangoId: num);
		}
		ERacingBetsGroupMatchType matchType = ParentMatchData.MatchType;
		int num2 = new Random().Next(2);
		DangoBroadcast value;
		switch (matchType)
		{
		case ERacingBetsGroupMatchType.GroupStage:
		{
			string text4;
			if (!IsLegMatchFinished())
			{
				if (num2 != 0)
				{
					value = racingBetsDangoBroadcast.Value;
					text4 = value.GroupStageCheerText2;
				}
				else
				{
					value = racingBetsDangoBroadcast.Value;
					text4 = value.GroupStageCheerText1;
				}
			}
			else
			{
				value = racingBetsDangoBroadcast.Value;
				text4 = value.GroupStageChampText;
			}
			item = text4;
			break;
		}
		case ERacingBetsGroupMatchType.PromotionRound:
		{
			string text3;
			if (!IsLegMatchFinished())
			{
				if (num2 != 0)
				{
					value = racingBetsDangoBroadcast.Value;
					text3 = value.AdvanceStageCheerText2;
				}
				else
				{
					value = racingBetsDangoBroadcast.Value;
					text3 = value.AdvanceStageCheerText1;
				}
			}
			else
			{
				value = racingBetsDangoBroadcast.Value;
				text3 = value.AdvanceStageChampText;
			}
			item = text3;
			break;
		}
		case ERacingBetsGroupMatchType.ShowMatch:
		{
			string text2;
			if (!IsLegMatchFinished())
			{
				value = racingBetsDangoBroadcast.Value;
				text2 = value.ShowMatchText;
			}
			else
			{
				value = racingBetsDangoBroadcast.Value;
				text2 = value.ShowMatchChampText;
			}
			item = text2;
			break;
		}
		case ERacingBetsGroupMatchType.Final:
		{
			string text;
			if (!IsLegMatchFinished())
			{
				if (num2 != 0)
				{
					value = racingBetsDangoBroadcast.Value;
					text = value.FinalStageCheerText2;
				}
				else
				{
					value = racingBetsDangoBroadcast.Value;
					text = value.FinalStageCheerText1;
				}
			}
			else
			{
				value = racingBetsDangoBroadcast.Value;
				text = value.FinalStageChampText;
			}
			item = text;
			break;
		}
		}
		return (Text: item, DangoId: num);
	}

	public string GetRandomRuleText()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		RacingBetsSeasonData racingBetsSeasonData = RacingBetsModel.Instance.GetRacingBetsSeasonData();
		if (racingBetsSeasonData == null)
		{
			return "";
		}
		int id = racingBetsSeasonData.Id;
		IReadOnlyList<RacingBetsRuleTextPool> randomRuleTextPool = RacingBetsConfig.Instance.GetRandomRuleTextPool(id);
		if (randomRuleTextPool == null)
		{
			return "";
		}
		ERacingBetsLegMatchState legMatchState = GetLegMatchState();
		int num = ((legMatchState != ERacingBetsLegMatchState.NotOpen && legMatchState != ERacingBetsLegMatchState.BettingPeriod && legMatchState != ERacingBetsLegMatchState.EndOfBetting && legMatchState != ERacingBetsLegMatchState.MatchPeriod) ? 1 : 0);
		List<RacingBetsRuleTextPool> list = new List<RacingBetsRuleTextPool>();
		foreach (RacingBetsRuleTextPool item in randomRuleTextPool)
		{
			RacingBetsRuleTextPool current = item;
			if (current.LegMatchId == IdInternal && current.MatchState == num)
			{
				list.Add(current);
			}
		}
		if (list.Count <= 0)
		{
			return "";
		}
		int index = new Random().Next(list.Count);
		RacingBetsRuleTextPool val = list[index];
		return val.RuleText;
	}
}
