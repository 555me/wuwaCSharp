using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Dango.DangoLogic;
using CSharpScript.Game.Module.RacingBets;

public class RacingBetsGroupMatchData
{
	public int Id;

	private Nullable MatchConfig;

	private List<RacingBetsLegMatchData> LegMatchList = new List<RacingBetsLegMatchData>();

	private ERacingBetsGroupMatchType MatchTypeInternal = ERacingBetsGroupMatchType.GroupStage;

	private List<int> InGameDangoIdList = new List<int>();

	private List<int> PromoteDangoList = new List<int>();

	private List<int> LossDangoList = new List<int>();

	private readonly List<int> SourceAdvanceGroupMatchIdList = new List<int>();

	private readonly List<int> SourceLossGroupMatchIdList = new List<int>();

	public ERacingBetsGroupMatchType MatchType => MatchTypeInternal;

	public string Name
	{
		get
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			ref Nullable matchConfig = ref MatchConfig;
			object obj;
			if (!matchConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				RacingBetsGroupMatch valueOrDefault = matchConfig.GetValueOrDefault();
				obj = valueOrDefault.Name;
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
			return (string)obj;
		}
	}

	public string ShortName
	{
		get
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			ref Nullable matchConfig = ref MatchConfig;
			object obj;
			if (!matchConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				RacingBetsGroupMatch valueOrDefault = matchConfig.GetValueOrDefault();
				obj = valueOrDefault.ShortName;
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
			return (string)obj;
		}
	}

	public ERacingBetsLegMatchResultType ResultShowType
	{
		get
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			ref Nullable matchConfig = ref MatchConfig;
			if (!matchConfig.HasValue)
			{
				return ERacingBetsLegMatchResultType.Hidden;
			}
			RacingBetsGroupMatch valueOrDefault = matchConfig.GetValueOrDefault();
			return (ERacingBetsLegMatchResultType)valueOrDefault.ResultShowType;
		}
	}

	public int AdvancedNextGroupMatchId
	{
		get
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			ref Nullable matchConfig = ref MatchConfig;
			if (!matchConfig.HasValue)
			{
				return 0;
			}
			RacingBetsGroupMatch valueOrDefault = matchConfig.GetValueOrDefault();
			return valueOrDefault.AdvancedGroupId;
		}
	}

	public int LoserNextGroupMatchId
	{
		get
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			ref Nullable matchConfig = ref MatchConfig;
			if (!matchConfig.HasValue)
			{
				return 0;
			}
			RacingBetsGroupMatch valueOrDefault = matchConfig.GetValueOrDefault();
			return valueOrDefault.LoseGroupId;
		}
	}

	public void Init(RacingBetsGroupMatchesInfo matchInfo)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		Id = matchInfo.GroupMatchId;
		MatchConfig = RacingBetsConfig.Instance.GetRacingBetsGroupMatch(Id);
		RacingBetsGroupMatch value = MatchConfig.Value;
		MatchTypeInternal = (ERacingBetsGroupMatchType)value.Type;
		InitLegMatchList(new List<RacingBetsLegMatchesInfo>((IEnumerable<RacingBetsLegMatchesInfo>)matchInfo.LegMatchesInfo));
		PromoteDangoList = new List<int>((IEnumerable<int>)matchInfo.PromoteDangos);
		UpdateDangoIdList(new List<int>((IEnumerable<int>)matchInfo.Dangos));
	}

	public void Refresh(RacingBetsGroupMatchesInfo matchInfo)
	{
		PromoteDangoList = new List<int>((IEnumerable<int>)matchInfo.PromoteDangos);
		UpdateDangoIdList(new List<int>((IEnumerable<int>)matchInfo.Dangos));
	}

	private void UpdateDangoIdList(List<int> idList)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		InGameDangoIdList = new List<int>();
		foreach (int id in idList)
		{
			Nullable val = DangoConfig.Instance?.GetDangoById(id);
			if (val.HasValue)
			{
				Dango valueOrDefault = val.GetValueOrDefault();
				if (valueOrDefault.Type == 1)
				{
					continue;
				}
			}
			InGameDangoIdList.Add(id);
		}
		if (PromoteDangoList.Count <= 0)
		{
			return;
		}
		HashSet<int> hashSet = new HashSet<int>(PromoteDangoList);
		LossDangoList = new List<int>();
		foreach (int inGameDangoId in InGameDangoIdList)
		{
			if (!hashSet.Contains(inGameDangoId))
			{
				LossDangoList.Add(inGameDangoId);
			}
		}
	}

	private void InitLegMatchList(List<RacingBetsLegMatchesInfo> legMatchInfo)
	{
		LegMatchList = new List<RacingBetsLegMatchData>();
		foreach (RacingBetsLegMatchesInfo item in legMatchInfo)
		{
			RacingBetsLegMatchData racingBetsLegMatchData = new RacingBetsLegMatchData();
			racingBetsLegMatchData.Init(item, this);
			LegMatchList.Add(racingBetsLegMatchData);
		}
	}

	public void RefreshGroupMatchResult(MatchResult matchResult)
	{
		PromoteDangoList = new List<int>();
		for (int i = 0; i < matchResult.PromoteNum && i < matchResult.DangoRank.Count; i++)
		{
			PromoteDangoList.Add(matchResult.DangoRank[i]);
		}
	}

	public List<RacingBetsLegMatchData> GetLegMatchList()
	{
		return LegMatchList;
	}

	public List<int> GetPromoteDangoList()
	{
		return PromoteDangoList;
	}

	public List<int> GetLossDangoList()
	{
		return LossDangoList;
	}

	public bool IsGroupMatchFinished()
	{
		foreach (RacingBetsLegMatchData legMatch in LegMatchList)
		{
			if (!legMatch.IsLegMatchFinished())
			{
				return false;
			}
		}
		return true;
	}

	public List<int> GetInGameDangoList()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		if (InGameDangoIdList.Count == 0)
		{
			ref Nullable matchConfig = ref MatchConfig;
			RacingBetsGroupMatch val;
			if (matchConfig.HasValue)
			{
				val = matchConfig.GetValueOrDefault();
				if (val.DangoIsOnlyReadServerData)
				{
					goto IL_002e;
				}
			}
			ref Nullable matchConfig2 = ref MatchConfig;
			if (matchConfig2.HasValue)
			{
				val = matchConfig2.GetValueOrDefault();
				if (val.DangoList().Length != 0)
				{
					val = MatchConfig.Value;
					return new List<int>(val.DangoList());
				}
			}
			ref Nullable matchConfig3 = ref MatchConfig;
			if (matchConfig3.HasValue)
			{
				val = matchConfig3.GetValueOrDefault();
				if (val.DangoSourceMatchScheduleId == 0)
				{
					List<int> list = new List<int>();
					foreach (int sourceAdvanceGroupMatchId in SourceAdvanceGroupMatchIdList)
					{
						RacingBetsGroupMatchData racingBetsGroupMatchData = RacingBetsModel.Instance.GetRacingBetsGroupMatchData(sourceAdvanceGroupMatchId);
						if (racingBetsGroupMatchData != null)
						{
							list.AddRange(racingBetsGroupMatchData.GetPromoteDangoList());
						}
					}
					{
						foreach (int sourceLossGroupMatchId in SourceLossGroupMatchIdList)
						{
							RacingBetsGroupMatchData racingBetsGroupMatchData2 = RacingBetsModel.Instance.GetRacingBetsGroupMatchData(sourceLossGroupMatchId);
							if (racingBetsGroupMatchData2 != null)
							{
								list.AddRange(racingBetsGroupMatchData2.GetLossDangoList());
							}
						}
						return list;
					}
				}
			}
			return GetMatchDangoListByLastScheduleAdvanced();
		}
		goto IL_002e;
		IL_002e:
		return InGameDangoIdList;
	}

	public List<int> GetMatchDangoListByLastScheduleAdvanced()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		if (!MatchConfig.HasValue)
		{
			return new List<int>();
		}
		RacingBetsConfig instance = RacingBetsConfig.Instance;
		RacingBetsGroupMatch value = MatchConfig.Value;
		Nullable matchTableConfigById = instance.GetMatchTableConfigById(value.DangoSourceMatchScheduleId);
		if (!matchTableConfigById.HasValue)
		{
			return new List<int>();
		}
		int num = 0;
		RacingBetsMatch value2 = matchTableConfigById.Value;
		int[] array = value2.AdvancedDangoIdTargetGroupMatchList();
		foreach (int num2 in array)
		{
			if (num2 != Id)
			{
				num = num2;
				break;
			}
		}
		if (num == 0)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("groupMatchId", Id);
			ref(string, object) reference = ref buffer[1];
			value2 = matchTableConfigById.Value;
			reference = ("scheduleId", value2.Id);
			instance2.Error((ELogModule)239, (ELogAuthor)72, "Advanced dango destination config error for previous schedule", (ReadOnlySpan<(string, object)>)buffer);
			return new List<int>();
		}
		RacingBetsGroupMatchData racingBetsGroupMatchData = RacingBetsModel.Instance.GetRacingBetsGroupMatchData(num);
		if (racingBetsGroupMatchData == null)
		{
			return new List<int>();
		}
		List<int> inGameDangoList = racingBetsGroupMatchData.GetInGameDangoList();
		if (inGameDangoList.Count == 0)
		{
			return new List<int>();
		}
		RacingBetsModel instance3 = RacingBetsModel.Instance;
		value = MatchConfig.Value;
		List<int> advanceMatchDangoList = instance3.GetAdvanceMatchDangoList((ERacingBetsMatchTableType)value.DangoSourceMatchScheduleId);
		HashSet<int> hashSet = new HashSet<int>(inGameDangoList);
		List<int> list = new List<int>();
		foreach (int item in advanceMatchDangoList)
		{
			if (!hashSet.Contains(item))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public (long startTime, long endTime) GetTimeRange()
	{
		long num = 0L;
		long num2 = 0L;
		foreach (RacingBetsLegMatchData legMatch in LegMatchList)
		{
			long num3 = (long)legMatch.MatchStartTime;
			if (num == 0L || num3 < num)
			{
				num = num3;
			}
			if (num2 == 0L || num3 > num2)
			{
				num2 = num3;
			}
		}
		return (startTime: num, endTime: num2);
	}

	public void PushSourceAdvancedGroupMatchId(int groupMatchId)
	{
		SourceAdvanceGroupMatchIdList.Add(groupMatchId);
	}

	public void PushSourceLossGroupMatchId(int groupMatchId)
	{
		SourceLossGroupMatchIdList.Add(groupMatchId);
	}
}
