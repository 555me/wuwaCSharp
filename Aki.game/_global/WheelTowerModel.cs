using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;

[Model(0)]
public class WheelTowerModel : ModelBase
{
	private int ActivityDataIdInternal = -1;

	private int ConfigCacheCycleId = -1;

	private Dictionary<int, int>? RoleCostMap;

	private int DefaultRoleCost = -1;

	private Dictionary<int, int>? RoleMaxEnergyMap;

	private int DefaultRoleMaxEnergy = -1;

	public bool EndlessMode;

	public int SelectedRound = -1;

	public int SelectedBuff = -1;

	public EWheelTowerBuffTab? SelectedBuffTab;

	public int SelectedBossId = -1;

	public List<int> SelectedRoleList = new List<int>();

	public EnergyInfo? SelectedEnergyInfo;

	private readonly List<int> TmpAssistanceBurnRoleIdList = new List<int>();

	private WheelTowerAssistanceBurnRecord? PendingAssistanceBurn;

	public readonly Dictionary<int, int> TmpSelectedRoleMap = new Dictionary<int, int>();

	private readonly Dictionary<bool, IWheelTowerCoverRecordViewData> LevelRecordPopupDataMap = new Dictionary<bool, IWheelTowerCoverRecordViewData>();

	private readonly Dictionary<int, List<WheelTowerScoreLevelTargetData>> LevelIdToScoreLevelTargetDataList = new Dictionary<int, List<WheelTowerScoreLevelTargetData>>();

	public bool BlockEndlessUnlockTips = true;

	private bool IsEndlessUnlockedInInstance;

	public int CachedRoundInProgress = -1;

	public bool IsTimeStopBanned;

	private readonly Dictionary<int, int> RoleToTemplate = new Dictionary<int, int>();

	private readonly Dictionary<int, int> TemplateToRole = new Dictionary<int, int>();

	private HashSet<int> EnhancedRoleSetInterval = new HashSet<int>();

	public int TmpSelectRoleId;

	private Dictionary<int, int>? SpecialUpRoleMapInternal;

	private static WheelTowerModel? _Instance;

	public WheelTowerData? ActivityData => ActivityModel.Instance.GetActivityById(ActivityDataIdInternal) as WheelTowerData;

	public HashSet<int> EnhancedRoleSet
	{
		get
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			if (EnhancedRoleSetInterval.Count == 0)
			{
				NewTowerParam towerConfig = GetTowerConfig();
				EnhancedRoleSetInterval = new HashSet<int>(towerConfig.GetEnhanceRoleIdsArray());
			}
			return EnhancedRoleSetInterval;
		}
	}

	public Dictionary<int, int> SpecialUpRoleMap
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			ResetConfigCacheIfCycleChanged();
			if (SpecialUpRoleMapInternal == null)
			{
				Dictionary<int, int> dictionary = new Dictionary<int, int>();
				NewTowerParam towerConfig = GetTowerConfig();
				int specialUpRoleIdsLength = towerConfig.SpecialUpRoleIdsLength;
				for (int i = 0; i < specialUpRoleIdsLength; i++)
				{
					Nullable val = towerConfig.SpecialUpRoleIds(i);
					if (val.HasValue)
					{
						DicIntInt value = val.Value;
						int key = value.Key;
						value = val.Value;
						dictionary[key] = value.Value;
					}
				}
				SpecialUpRoleMapInternal = dictionary;
			}
			return SpecialUpRoleMapInternal;
		}
	}

	public static WheelTowerModel Instance => _Instance;

	protected override bool OnInit()
	{
		BuildRoleData();
		return true;
	}

	protected override bool OnClear()
	{
		ClearRoleData();
		return true;
	}

	public void SetActivityId(int id)
	{
		ActivityDataIdInternal = id;
	}

	public NewTowerParam GetTowerConfig()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		return WheelTowerConfig.Instance.GetTowerConfig(ActivityData.CycleId).Value;
	}

	public int GetTeamMaxRoleCount()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		NewTowerParam towerConfig = GetTowerConfig();
		return towerConfig.RoleCount;
	}

	private void ResetConfigCacheIfCycleChanged()
	{
		int num = ActivityData?.CycleId ?? ConfigCacheCycleId;
		if (num != ConfigCacheCycleId)
		{
			ConfigCacheCycleId = num;
			RoleCostMap = null;
			RoleMaxEnergyMap = null;
			SpecialUpRoleMapInternal = null;
		}
	}

	public int GetRoleCost(int roleId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		ResetConfigCacheIfCycleChanged();
		if (RoleCostMap == null)
		{
			RoleCostMap = new Dictionary<int, int>();
			NewTowerParam towerConfig = GetTowerConfig();
			foreach (DicIntInt item in towerConfig.CostEnergyIter())
			{
				DicIntInt current = item;
				RoleCostMap[current.Key] = current.Value;
			}
			towerConfig = GetTowerConfig();
			DefaultRoleCost = towerConfig.DefaultCostEnergy;
		}
		return RoleCostMap.GetValueOrDefault(roleId, DefaultRoleCost);
	}

	public int GetRoleMaxEnergy(int roleId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		ResetConfigCacheIfCycleChanged();
		if (RoleMaxEnergyMap == null)
		{
			RoleMaxEnergyMap = new Dictionary<int, int>();
			NewTowerParam towerConfig = GetTowerConfig();
			foreach (DicIntInt item in towerConfig.MaxEnergyIter())
			{
				DicIntInt current = item;
				RoleMaxEnergyMap[current.Key] = current.Value;
			}
			towerConfig = GetTowerConfig();
			DefaultRoleMaxEnergy = towerConfig.DefaultMaxEnergy;
		}
		return RoleMaxEnergyMap.GetValueOrDefault(roleId, DefaultRoleMaxEnergy) + GetSpecialUpRoleAddEnergy(roleId);
	}

	public ICountDown GetSeasonCountDownData()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		long endOpenTime = ActivityData.EndOpenTime;
		double num = (double)MathUtils.Instance.LongToNumber(endOpenTime) - TimeUtil.Instance.GetServerTime();
		if (num <= 1.0)
		{
			num = 1.0;
		}
		ETimeType value = (ETimeType)((num >= 86400.0) ? 3 : ((!(num >= 3600.0)) ? 1 : 2));
		ETimeType value2 = (ETimeType)((num >= 86400.0) ? 2 : ((num >= 3600.0) ? 1 : 0));
		return TimeUtil.Instance.GetCountDownDataFormat2(num, value, value2);
	}

	public NewTowerClimbingLevelRecord GetCurrentLevelRecord(bool? endless = null)
	{
		if (!endless.HasValue)
		{
			return ActivityData.GetLevelRecord(EndlessMode);
		}
		return ActivityData.GetLevelRecord(endless.Value);
	}

	public int GetTotalScore()
	{
		return ActivityData.GetTotalScore(EndlessMode);
	}

	public int GetBestTotalScore()
	{
		return ActivityData.GetHistoryBestScore(EndlessMode);
	}

	public List<int> GetLevelBuffList()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		int levelId = GetCurrentLevelRecord().LevelId;
		NewTowerLevel value = WheelTowerConfig.Instance.GetLevelConfigById(levelId).Value;
		return new List<int>(value.GetNewTowerBuffsArray());
	}

	public int GetLevelCanSelectBuffCount()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		int levelId = GetCurrentLevelRecord().LevelId;
		NewTowerLevel value = WheelTowerConfig.Instance.GetLevelConfigById(levelId).Value;
		return value.NewTowerBuffCount;
	}

	public bool IsLevelCompleted(bool endless)
	{
		if (endless)
		{
			return false;
		}
		MonsterInfoPreview nextMonsterInfoPreview = ActivityData.GetLevelRecord(isEndless: false).NextMonsterInfoPreview;
		if (nextMonsterInfoPreview == null || GetBossHpPercentage(nextMonsterInfoPreview) > 0.0)
		{
			return false;
		}
		return true;
	}

	public int GetLastChallengeRound(bool? endless = null)
	{
		return GetCurrentLevelRecord(endless).TeamChallengeInfos.Count - 1;
	}

	public bool IsRoundChallenged(int round, bool? endless = null)
	{
		int lastChallengeRound = GetLastChallengeRound(endless);
		if (lastChallengeRound != -1 && round <= lastChallengeRound)
		{
			return true;
		}
		return false;
	}

	public bool IsTeamRoundCanChallenge(int round)
	{
		if (IsRoundChallenged(round))
		{
			return true;
		}
		int maxChallengeRound = GetMaxChallengeRound();
		return round <= maxChallengeRound;
	}

	public bool HasChallengeAnyRound(bool? isEndless = null)
	{
		return GetLastChallengeRound(isEndless) >= 0;
	}

	public int GetMaxChallengeRound(bool? isEndless = null)
	{
		int lastChallengeRound = GetLastChallengeRound(isEndless);
		if (IsLastRound(lastChallengeRound, isEndless))
		{
			return lastChallengeRound;
		}
		return lastChallengeRound + 1;
	}

	public bool IsLastRound(int round, bool? isEndless = null)
	{
		bool flag = isEndless ?? EndlessMode;
		if (flag)
		{
			return false;
		}
		int lastChallengeRound = GetLastChallengeRound(flag);
		if (lastChallengeRound < 0 || round < lastChallengeRound)
		{
			return false;
		}
		NewTowerClimbingLevelRecord currentLevelRecord = GetCurrentLevelRecord();
		int num = -1;
		List<IBossInfo> roundBossInfo = GetRoundBossInfo(round);
		for (int i = 0; i < roundBossInfo.Count; i++)
		{
			if (roundBossInfo[i].HpPercentage > 0.0)
			{
				num = i;
				break;
			}
		}
		if (num < 0)
		{
			return true;
		}
		return IsLastRoundCheckLimit(currentLevelRecord.LevelId, round);
	}

	public bool IsLastRoundCheckLimit(int levelId, int round)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		NewTowerLevel value = WheelTowerConfig.Instance.GetLevelConfigById(levelId).Value;
		int teamLimit = value.TeamLimit;
		if (teamLimit == 0)
		{
			return false;
		}
		return round == teamLimit - 1;
	}

	public int GetRoundBossRound(int round)
	{
		MonsterInfoPreview val = null;
		NewTowerClimbingLevelRecord currentLevelRecord = GetCurrentLevelRecord();
		val = (IsRoundChallenged(round) ? currentLevelRecord.TeamChallengeInfos[round].LastMonsterInfoPreview : currentLevelRecord.NextMonsterInfoPreview);
		return val.Round;
	}

	public MonsterInfoPreview GetBossInfoByRound(int round, bool? isEndless = null)
	{
		MonsterInfoPreview val = null;
		NewTowerClimbingLevelRecord currentLevelRecord = GetCurrentLevelRecord(isEndless);
		if (!IsRoundChallenged(round, isEndless))
		{
			return currentLevelRecord.NextMonsterInfoPreview;
		}
		return currentLevelRecord.TeamChallengeInfos[round].LastMonsterInfoPreview;
	}

	public MonsterInfoPreview GetLastBossInfo(bool isEndless)
	{
		int lastChallengeRound = GetLastChallengeRound(isEndless);
		return GetBossInfoByRound(lastChallengeRound, isEndless);
	}

	public List<IBossInfo> GetRoundBossInfo(int round, bool? isEndless = null)
	{
		MonsterInfoPreview val = null;
		NewTowerClimbingLevelRecord currentLevelRecord = GetCurrentLevelRecord(isEndless);
		val = (IsRoundChallenged(round, isEndless) ? currentLevelRecord.TeamChallengeInfos[round].LastMonsterInfoPreview : currentLevelRecord.NextMonsterInfoPreview);
		int waveConfigId = val.WaveConfigId;
		int round2 = val.Round;
		double bossHpPercentage = GetBossHpPercentage(val);
		List<int> waveBatch = GetWaveBatch(currentLevelRecord.LevelId, waveConfigId);
		int num = -1;
		for (int i = 0; i < waveBatch.Count; i++)
		{
			if (waveBatch[i] == waveConfigId)
			{
				num = i;
				break;
			}
		}
		List<IBossInfo> list = new List<IBossInfo>();
		for (int j = 0; j < waveBatch.Count; j++)
		{
			double hpPercentage = 0.0;
			if (j == num)
			{
				hpPercentage = bossHpPercentage;
			}
			else if (j > num)
			{
				hpPercentage = 100.0;
			}
			int waveConfigId2 = waveBatch[j];
			list.Add(new BossInfo
			{
				WaveConfigId = waveConfigId2,
				Round = round2,
				HpPercentage = hpPercentage
			});
		}
		return list;
	}

	public int GetCurrentWaveId(int? round = null, bool? isEndless = null)
	{
		MonsterInfoPreview val = null;
		NewTowerClimbingLevelRecord currentLevelRecord = GetCurrentLevelRecord(isEndless);
		int num = round ?? SelectedRound;
		val = (IsRoundChallenged(num) ? currentLevelRecord.TeamChallengeInfos[num].LastMonsterInfoPreview : currentLevelRecord.NextMonsterInfoPreview);
		return val.WaveConfigId;
	}

	public (int, int) GetBossProgress(int round, bool? isEndless = null)
	{
		List<IBossInfo> roundBossInfo = GetRoundBossInfo(round, isEndless);
		int num = 0;
		for (int i = 0; i < roundBossInfo.Count; i++)
		{
			if (roundBossInfo[i].HpPercentage <= 0.0)
			{
				num++;
			}
		}
		return ((num == roundBossInfo.Count) ? num : (num + 1), roundBossInfo.Count);
	}

	public List<IBossInfo> GetTeamKillBossInfo(int teamRound, bool? isEndlessMode = null)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		bool flag = isEndlessMode ?? EndlessMode;
		NewTowerClimbingLevelRecord currentLevelRecord = GetCurrentLevelRecord(flag);
		IReadOnlyList<NewTowerWave> waveConfigListByLevelId = WheelTowerConfig.Instance.GetWaveConfigListByLevelId(currentLevelRecord.LevelId);
		MonsterInfoPreview bossInfoByRound = GetBossInfoByRound(teamRound, flag);
		MonsterInfoPreview val = null;
		NewTowerWave val2 = waveConfigListByLevelId[0];
		int num = val2.Id;
		double num2 = 0.0;
		if (teamRound > 0)
		{
			val = GetBossInfoByRound(teamRound - 1, flag);
			num = val.WaveConfigId;
			num2 = MathUtils.Instance.GetRoundToNDecimalPlaces(GetBossHpPercentage(val), 2);
		}
		List<IBossInfo> list = new List<IBossInfo>();
		int num3 = -1;
		int num4 = -1;
		if (flag)
		{
			for (int i = 0; i < waveConfigListByLevelId.Count; i++)
			{
				val2 = waveConfigListByLevelId[i];
				if (val2.Round == 3)
				{
					val2 = waveConfigListByLevelId[i];
					num3 = val2.Id;
					break;
				}
			}
			for (int num5 = waveConfigListByLevelId.Count - 1; num5 >= 0; num5--)
			{
				val2 = waveConfigListByLevelId[num5];
				if (val2.Round == 3)
				{
					val2 = waveConfigListByLevelId[num5];
					num4 = val2.Id;
					break;
				}
			}
		}
		int num6 = num;
		int round;
		if (val == null)
		{
			val2 = waveConfigListByLevelId[0];
			round = val2.Round;
		}
		else
		{
			round = val.Round;
		}
		int num7 = round;
		while (true)
		{
			Nullable waveConfigById = WheelTowerConfig.Instance.GetWaveConfigById(num6);
			int num8;
			if (num7 > 3)
			{
				num8 = num7;
			}
			else
			{
				val2 = waveConfigById.Value;
				num8 = val2.Round;
			}
			num7 = num8;
			double num9 = 0.0;
			double value = 100.0;
			if (num6 == num && val != null && num7 == val.Round)
			{
				value = num2;
			}
			int num10;
			if (num6 == bossInfoByRound.WaveConfigId)
			{
				num10 = ((num7 == bossInfoByRound.Round) ? 1 : 0);
				if (num10 != 0)
				{
					num9 = GetBossHpPercentage(bossInfoByRound);
					value = MathUtils.Instance.GetRoundToNDecimalPlaces(100.0 - num9, 2);
				}
			}
			else
			{
				num10 = 0;
			}
			val2 = waveConfigById.Value;
			if (val2.IsShowInView)
			{
				list.Add(new BossInfo
				{
					WaveConfigId = num6,
					Round = num7,
					HpPercentage = num9,
					LoseHpPercentage = value
				});
			}
			if (num10 != 0)
			{
				break;
			}
			if (num4 != -1 && num6 == num4)
			{
				num6 = num3;
				num7++;
			}
			else
			{
				num6++;
			}
		}
		return list;
	}

	public List<IBossInfo> GetPrevRoundBossInfo(int round)
	{
		List<IBossInfo> roundBossInfo = GetRoundBossInfo(round);
		if (round == 0)
		{
			for (int i = 0; i < roundBossInfo.Count; i++)
			{
				roundBossInfo[i].HpPercentage = 100.0;
			}
			return roundBossInfo;
		}
		List<IBossInfo> roundBossInfo2 = GetRoundBossInfo(round - 1);
		int round2 = roundBossInfo[0].Round;
		int round3 = roundBossInfo2[0].Round;
		if (round2 == round3)
		{
			return roundBossInfo2;
		}
		for (int j = 0; j < roundBossInfo.Count; j++)
		{
			roundBossInfo[j].HpPercentage = 100.0;
		}
		return roundBossInfo;
	}

	public double GetRecordPrevBossHpPercentage(int round, int waveConfigId, int bossRound)
	{
		NewTowerClimbingLevelRecord currentLevelRecord = GetCurrentLevelRecord();
		for (int num = Math.Min(round, currentLevelRecord.TeamChallengeInfos.Count); num >= 0; num--)
		{
			MonsterInfoPreview lastMonsterInfoPreview = currentLevelRecord.TeamChallengeInfos[num].LastMonsterInfoPreview;
			if (lastMonsterInfoPreview != null && lastMonsterInfoPreview.WaveConfigId == waveConfigId && lastMonsterInfoPreview != null && lastMonsterInfoPreview.Round == bossRound)
			{
				return GetBossHpPercentage(lastMonsterInfoPreview);
			}
		}
		return 100.0;
	}

	public double GetBossHpPercentage(MonsterInfoPreview bossPreview)
	{
		if (bossPreview.IsDead)
		{
			return 0.0;
		}
		double num = bossPreview.HpPpb;
		return MathUtils.Instance.Clamp(num / 100.0, 0.01, 100.0);
	}

	public List<int> GetWaveBatch(int levelId, int waveConfigId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		NewTowerWave value = WheelTowerConfig.Instance.GetWaveConfigById(waveConfigId).Value;
		int round = value.Round;
		IReadOnlyList<NewTowerWave>? waveConfigListByLevelId = WheelTowerConfig.Instance.GetWaveConfigListByLevelId(levelId);
		List<int> list = new List<int>();
		foreach (NewTowerWave item in waveConfigListByLevelId)
		{
			NewTowerWave current = item;
			if (current.Round == round && current.IsShowInView)
			{
				list.Add(current.Id);
			}
		}
		return list;
	}

	public List<int> GetRoundSelectBuffList(int round)
	{
		return new List<int>((IEnumerable<int>)GetCurrentLevelRecord().TeamChallengeInfos[round].BuffIds);
	}

	public List<int> GetRoundSelectRoleIdList(int round)
	{
		NewTowerClimbingLevelRecord currentLevelRecord = GetCurrentLevelRecord();
		List<int> list = new List<int>();
		foreach (RoleSaveInfo roleSaveInfo in currentLevelRecord.TeamChallengeInfos[round].RoleSaveInfos)
		{
			list.Add(roleSaveInfo.RoleId);
		}
		return list;
	}

	public List<int> GetRoundBurnRoleIdList(int round)
	{
		NewTowerClimbingLevelRecord currentLevelRecord = GetCurrentLevelRecord();
		if (round < 0 || round >= currentLevelRecord.TeamChallengeInfos.Count)
		{
			return new List<int>();
		}
		return NoLinq.ToList<int>((IEnumerable<int>)currentLevelRecord.TeamChallengeInfos[round].BurnRoleIds);
	}

	public bool IsRoundUsingSpecialBuff(int round)
	{
		NewTowerClimbingLevelRecord currentLevelRecord = GetCurrentLevelRecord();
		if (round < 0 || round >= currentLevelRecord.TeamChallengeInfos.Count)
		{
			return false;
		}
		foreach (int buffId in currentLevelRecord.TeamChallengeInfos[round].BuffIds)
		{
			if (IsSpecialBuff(buffId))
			{
				return true;
			}
		}
		return false;
	}

	public int GetRoundScore(int round)
	{
		return ActivityData.GetRoundScore(EndlessMode, round);
	}

	public int GetRoundTotalScore(int round)
	{
		return ActivityData.GetRoundTotalScore(EndlessMode, round);
	}

	public int GetSelectedRoundTotalScore()
	{
		return GetRoundTotalScore(SelectedRound);
	}

	public void SetEndlessMode(bool endless)
	{
		if (EndlessMode != endless)
		{
			EndlessMode = endless;
			ResetSelectedData();
		}
	}

	public void UpdateSelectRound(int round, bool force = false)
	{
		if (SelectedRound != round || force)
		{
			ResetSelectedData();
			SelectedEnergyInfo = ActivityData.GetRoundEnergyInfo(EndlessMode, round);
			SelectedRound = round;
			if (IsRoundChallenged(round))
			{
				SelectedBuff = GetRoundSelectBuffList(round)[0];
				SelectedRoleList = GetRoundSelectRoleIdList(round);
				SetTmpAssistanceBurnRoles(GetRoundBurnRoleIdList(round));
			}
		}
	}

	public void ResetSelectedData()
	{
		SelectedRound = -1;
		SelectedBuff = -1;
		SelectedBuffTab = null;
		SelectedRoleList.Clear();
		ClearAssistanceBurnCache();
	}

	public EWheelTowerBuffTab GetLastBuffTab()
	{
		if (SelectedBuffTab.HasValue)
		{
			return SelectedBuffTab.Value;
		}
		if (!IsSpecialBuff(SelectedBuff))
		{
			return EWheelTowerBuffTab.Normal;
		}
		return EWheelTowerBuffTab.Assistance;
	}

	public WheelTowerAssistanceBurnRecord? GetPendingAssistanceBurn()
	{
		return PendingAssistanceBurn;
	}

	public List<int> GetAssistanceBurnRoleIdList()
	{
		return new List<int>(TmpAssistanceBurnRoleIdList);
	}

	public void SetTmpAssistanceBurnRoles(IList<int> roleIdList)
	{
		TmpAssistanceBurnRoleIdList.Clear();
		foreach (int roleId in roleIdList)
		{
			if (roleId != 0)
			{
				TmpAssistanceBurnRoleIdList.Add(roleId);
			}
		}
	}

	public bool IsTmpAssistanceBurnFull()
	{
		return TmpAssistanceBurnRoleIdList.Count == 3;
	}

	public List<int> PromoteTmpAssistanceBurnToPending(int buffId)
	{
		PendingAssistanceBurn = null;
		if (!IsSpecialBuff(buffId))
		{
			return new List<int>();
		}
		if (!IsTmpAssistanceBurnFull())
		{
			return new List<int>();
		}
		WheelTowerAssistanceBurnRecord wheelTowerAssistanceBurnRecord = new WheelTowerAssistanceBurnRecord
		{
			BuffId = buffId
		};
		wheelTowerAssistanceBurnRecord.RoleIdList.AddRange(TmpAssistanceBurnRoleIdList);
		PendingAssistanceBurn = wheelTowerAssistanceBurnRecord;
		return new List<int>(wheelTowerAssistanceBurnRecord.RoleIdList);
	}

	public void ClearAssistanceBurnCache()
	{
		TmpAssistanceBurnRoleIdList.Clear();
		PendingAssistanceBurn = null;
	}

	public void ApplyPendingAssistanceBurn()
	{
		WheelTowerAssistanceBurnRecord pendingAssistanceBurn = PendingAssistanceBurn;
		if (pendingAssistanceBurn != null && pendingAssistanceBurn.IsValid)
		{
			ActivityData?.ApplyAssistanceBurnEnergyCost(EndlessMode, pendingAssistanceBurn.RoleIdList);
			ActivityData?.ConsumeSpecialBuffTimes(EndlessMode);
			PendingAssistanceBurn = null;
		}
	}

	public EWheelTowerRoleBurnState GetRoleBurnState(int roleId)
	{
		int num = TryGetRealRoleId(roleId);
		NewTowerClimbingLevelRecord val = ActivityData?.TryGetLevelRecord(EndlessMode);
		if (val != null)
		{
			int num2 = val.TeamChallengeInfos.Count;
			if (SelectedRound >= 0 && SelectedRound < num2)
			{
				num2 = SelectedRound;
			}
			bool flag = false;
			for (int i = 0; i < num2; i++)
			{
				foreach (RoleSaveInfo roleSaveInfo in val.TeamChallengeInfos[i].RoleSaveInfos)
				{
					if (TryGetRealRoleId(roleSaveInfo.RoleId) == num)
					{
						flag = true;
					}
				}
			}
			if (flag)
			{
				if (!IsRoleInSelectedTeam(num))
				{
					return EWheelTowerRoleBurnState.EnergyUsed;
				}
				return EWheelTowerRoleBurnState.InTeam;
			}
		}
		if (!IsRoleInSelectedTeam(num))
		{
			return EWheelTowerRoleBurnState.Burnable;
		}
		return EWheelTowerRoleBurnState.InTeam;
	}

	private bool IsRoleInSelectedTeam(int realRoleId)
	{
		foreach (int selectedRole in SelectedRoleList)
		{
			if (TryGetRealRoleId(selectedRole) == realRoleId)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsRoleInAssistanceBurnDraft(int roleId)
	{
		int num = TryGetRealRoleId(roleId);
		foreach (int tmpAssistanceBurnRoleId in TmpAssistanceBurnRoleIdList)
		{
			if (TryGetRealRoleId(tmpAssistanceBurnRoleId) == num)
			{
				return true;
			}
		}
		return false;
	}

	public List<int> GetBurnedRoleIdList()
	{
		List<int> list = new List<int>();
		int num = GetCurrentLevelRecord().TeamChallengeInfos.Count;
		if (SelectedRound >= 0 && SelectedRound < num)
		{
			num = SelectedRound;
		}
		for (int i = 0; i < num; i++)
		{
			if (!IsRoundUsingSpecialBuff(i))
			{
				continue;
			}
			foreach (int roundBurnRoleId in GetRoundBurnRoleIdList(i))
			{
				int item = TryGetRealRoleId(roundBurnRoleId);
				if (!list.Contains(item))
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	public bool IsRoleBurned(int roleId)
	{
		return GetBurnedRoleIdList().Contains(TryGetRealRoleId(roleId));
	}

	public int GetRoleBurnedRound(int roleId)
	{
		int num = TryGetRealRoleId(roleId);
		int num2 = GetCurrentLevelRecord().TeamChallengeInfos.Count;
		if (SelectedRound >= 0 && SelectedRound < num2)
		{
			num2 = SelectedRound;
		}
		for (int i = 0; i < num2; i++)
		{
			if (!IsRoundUsingSpecialBuff(i))
			{
				continue;
			}
			foreach (int roundBurnRoleId in GetRoundBurnRoleIdList(i))
			{
				if (TryGetRealRoleId(roundBurnRoleId) == num)
				{
					return i;
				}
			}
		}
		return -1;
	}

	public bool IsRoleUsedBySpecialBuff(int roleId)
	{
		if (!IsRoleBurned(roleId))
		{
			return IsRoleInAssistanceBurnDraft(roleId);
		}
		return true;
	}

	public bool CanBurnRole(int roleId)
	{
		if (IsRoleBurned(roleId))
		{
			return false;
		}
		return GetRoleBurnState(roleId) == EWheelTowerRoleBurnState.Burnable;
	}

	public bool IsRoleBurnable(int roleId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		NewTowerParam towerConfig = GetTowerConfig();
		int[] burnableRoleIdsArray = towerConfig.GetBurnableRoleIdsArray();
		if (burnableRoleIdsArray.Length == 0)
		{
			return true;
		}
		int num = TryGetRealRoleId(roleId);
		int[] array = burnableRoleIdsArray;
		foreach (int roleId2 in array)
		{
			if (TryGetRealRoleId(roleId2) == num)
			{
				return true;
			}
		}
		return false;
	}

	public List<int> GetBurnRoleSortedList()
	{
		List<int> burnedRoleIdList = GetBurnedRoleIdList();
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		List<int> list3 = new List<int>();
		foreach (int roleId in RoleModel.Instance.GetRoleIdList())
		{
			if (roleId != 0 && IsRoleBurnable(roleId))
			{
				if (burnedRoleIdList.Contains(TryGetRealRoleId(roleId)))
				{
					list3.Add(roleId);
				}
				else if (GetRoleBurnState(roleId) == EWheelTowerRoleBurnState.Burnable)
				{
					list.Add(roleId);
				}
				else
				{
					list2.Add(roleId);
				}
			}
		}
		list.AddRange(list2);
		list.AddRange(list3);
		return list;
	}

	public List<int> GetLevelSpecialBuffList()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		int levelId = GetCurrentLevelRecord().LevelId;
		Nullable levelConfigById = WheelTowerConfig.Instance.GetLevelConfigById(levelId);
		object obj;
		if (levelConfigById.HasValue)
		{
			NewTowerLevel valueOrDefault = levelConfigById.GetValueOrDefault();
			obj = NoLinq.ToList<int>((IEnumerable<int>)valueOrDefault.GetSpecialBuffsArray());
		}
		else
		{
			obj = null;
		}
		if (obj == null)
		{
			obj = new List<int>();
		}
		return (List<int>)obj;
	}

	public List<int> GetLevelNormalBuffList()
	{
		List<int> list = new List<int>();
		foreach (int levelBuff in GetLevelBuffList())
		{
			if (!IsSpecialBuff(levelBuff))
			{
				list.Add(levelBuff);
			}
		}
		return list;
	}

	public bool IsSpecialBuff(int buffId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (buffId <= 0)
		{
			return false;
		}
		Nullable buffConfigById = WheelTowerConfig.Instance.GetBuffConfigById(buffId);
		if (buffConfigById.HasValue)
		{
			NewTowerBuff value = buffConfigById.Value;
			return value.BuffType == 1;
		}
		return false;
	}

	public int GetAssistanceBuffId()
	{
		List<int> levelSpecialBuffList = GetLevelSpecialBuffList();
		if (levelSpecialBuffList.Count <= 0)
		{
			return 0;
		}
		return levelSpecialBuffList[0];
	}

	public int GetAssistanceRemainActiveNum()
	{
		NewTowerClimbingLevelRecord val = ActivityData?.TryGetLevelRecord(EndlessMode);
		if (val == null)
		{
			return 0;
		}
		int num = val.SpecialBuffRestTimes;
		if (SelectedRound < 0)
		{
			return num;
		}
		for (int i = SelectedRound; i < val.TeamChallengeInfos.Count; i++)
		{
			if (IsRoundUsingSpecialBuff(i))
			{
				num++;
			}
		}
		return num;
	}

	public bool CheckSelectTeamIsFull()
	{
		return SelectedRoleList.Count >= GetTeamMaxRoleCount();
	}

	public bool CheckSelectedRoleEnergyEnough()
	{
		EnergyInfo selectedEnergyInfo = SelectedEnergyInfo;
		for (int i = 0; i < SelectedRoleList.Count; i++)
		{
			int roleId = SelectedRoleList[i];
			if (selectedEnergyInfo.GetRoleEnergy(roleId) <= 0)
			{
				return false;
			}
		}
		return true;
	}

	public bool CheckSelectedRoleUsedBySpecialBuff()
	{
		foreach (int selectedRole in SelectedRoleList)
		{
			if (IsRoleUsedBySpecialBuff(selectedRole))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckBuffIsSelected()
	{
		return SelectedBuff > 0;
	}

	public bool CheckSelectedIsConflict()
	{
		return CheckCurrentSelectConflict().Count != 0;
	}

	public List<IConflictInfo> CheckCurrentSelectConflict()
	{
		return CheckConflictList(SelectedRoleList);
	}

	public List<IConflictInfo> CheckConflictList(List<int> roleIdList)
	{
		List<IConflictInfo> list = new List<IConflictInfo>();
		for (int i = 0; i < roleIdList.Count; i++)
		{
			int roleId = roleIdList[i];
			IConflictInfo conflictInfo = CheckConflict(roleId);
			if (conflictInfo != null)
			{
				list.Add(conflictInfo);
			}
		}
		return list;
	}

	public IConflictInfo? CheckConflict(int roleId)
	{
		if (roleId <= 0)
		{
			return null;
		}
		if (IsTemplateRole(roleId))
		{
			return null;
		}
		EnergyInfo selectedEnergyInfo = SelectedEnergyInfo;
		IRoleInfo roleInfo = GetRoleInfo(roleId);
		bool flag = !selectedEnergyInfo.GetWeaponCanUse(roleInfo.Weapon, roleId);
		bool flag2 = false;
		foreach (int item in roleInfo.Phantom)
		{
			if (!selectedEnergyInfo.GetPhantomCanUse(item, roleId))
			{
				flag2 = true;
				break;
			}
		}
		if (flag | flag2)
		{
			return new ConflictInfo
			{
				RoleId = roleId,
				WeaponConflict = flag,
				PhantomConflict = flag2
			};
		}
		return null;
	}

	public int GetConflictWeaponRoleId(int roleId)
	{
		int value = (WeaponModel.Instance.GetWeaponDataByRoleDataId(roleId) as WeaponInstance).GetIncId().Value;
		return SelectedEnergyInfo.GetWeaponOccupyRoleId(value, roleId);
	}

	public IRoleInfo GetRoleInfo(int roleId)
	{
		int value = (WeaponModel.Instance.GetWeaponDataByRoleDataId(roleId) as WeaponInstance).GetIncId().Value;
		List<int> phantom = new List<int>(PhantomBattleModel.Instance.GetBattleDataById(roleId).GetIncrIdList());
		return new RoleInfo
		{
			RoleId = roleId,
			Weapon = value,
			Phantom = phantom
		};
	}

	public void TmpToSelect()
	{
		SelectedRoleList.Clear();
		List<int> list = new List<int>();
		for (int i = 0; i < GetTeamMaxRoleCount(); i++)
		{
			if (TmpSelectedRoleMap.TryGetValue(i, out var value))
			{
				list.Add(value);
			}
		}
		SelectedRoleList.AddRange(list);
	}

	public void SelectToTmp()
	{
		TmpSelectedRoleMap.Clear();
		for (int i = 0; i < SelectedRoleList.Count; i++)
		{
			int value = SelectedRoleList[i];
			TmpSelectedRoleMap[i] = value;
		}
	}

	public void SetTmpSelectRoleList(List<int> roleList)
	{
		TmpSelectedRoleMap.Clear();
		for (int i = 0; i < roleList.Count; i++)
		{
			TmpSelectedRoleMap[i] = roleList[i];
		}
	}

	public void TryAddOrDeleteRole(int roleId)
	{
		int roleSlot = GetRoleSlot(roleId);
		if (roleSlot == -1)
		{
			int firstEmptySlot = GetFirstEmptySlot();
			if (firstEmptySlot >= 0)
			{
				TmpSelectedRoleMap[firstEmptySlot] = roleId;
			}
			else
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("WheelTower_TeamSelectFullTips");
			}
		}
		else
		{
			TmpSelectedRoleMap.Remove(roleSlot);
		}
	}

	public int GetRoleSlot(int roleId)
	{
		if (roleId <= 0)
		{
			return -1;
		}
		for (int i = 0; i < GetTeamMaxRoleCount(); i++)
		{
			if (TmpSelectedRoleMap.TryGetValue(i, out var value) && value == roleId)
			{
				return i;
			}
		}
		return -1;
	}

	public bool IsSelectRole(int roleId)
	{
		return GetRoleSlot(roleId) >= 0;
	}

	public bool IsTempHasAnyEmptySlot()
	{
		return GetFirstEmptySlot() >= 0;
	}

	private int GetFirstEmptySlot()
	{
		for (int i = 0; i < GetTeamMaxRoleCount(); i++)
		{
			if (!TmpSelectedRoleMap.ContainsKey(i))
			{
				return i;
			}
		}
		return -1;
	}

	public IWheelTowerCoverRecordViewData? GetRecordPopupData()
	{
		if (!LevelRecordPopupDataMap.TryGetValue(EndlessMode, out IWheelTowerCoverRecordViewData value))
		{
			return null;
		}
		return value;
	}

	public void SetRecordPopupData(IWheelTowerCoverRecordViewData data)
	{
		LevelRecordPopupDataMap[EndlessMode] = data;
	}

	public void DeleteRecordPopupData()
	{
		LevelRecordPopupDataMap.Remove(EndlessMode);
	}

	public string GetScoreResourceIdByLevel(EScoreLevel level)
	{
		if (!WheelTowerDefine.LevelItemMappingTable.TryGetValue(level, out string value))
		{
			return "";
		}
		return value;
	}

	public EScoreLevel GetRoundScoreLevel(int score)
	{
		return EScoreLevel.None;
	}

	public EScoreLevel GetTotalScoreLevel(int score, bool? isEndless = null, int? levelId = null)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		int levelId2 = ((levelId.HasValue && levelId.Value != 0) ? levelId.Value : GetCurrentLevelRecord(isEndless).LevelId);
		Nullable levelConfigById = WheelTowerConfig.Instance.GetLevelConfigById(levelId2);
		EScoreLevel result = EScoreLevel.None;
		NewTowerLevel value = levelConfigById.Value;
		foreach (DicIntInt item in value.ScoreLevelRuleIter())
		{
			DicIntInt current = item;
			int key = current.Key;
			int value2 = current.Value;
			if (score >= value2)
			{
				result = (EScoreLevel)key;
				continue;
			}
			break;
		}
		return result;
	}

	public (int, int) GetScoreRange(int score)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		int levelId = GetCurrentLevelRecord().LevelId;
		Nullable levelConfigById = WheelTowerConfig.Instance.GetLevelConfigById(levelId);
		int num = 0;
		int item = 0;
		NewTowerLevel value = levelConfigById.Value;
		foreach (DicIntInt item2 in value.ScoreLevelRuleIter())
		{
			DicIntInt current = item2;
			int value2 = current.Value;
			if (score < value2)
			{
				return (num, value2);
			}
			item = num;
			num = value2;
		}
		return (item, num);
	}

	public List<WheelTowerScoreLevelTargetData> GetScoreLevelList()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		int levelId = GetCurrentLevelRecord().LevelId;
		if (!LevelIdToScoreLevelTargetDataList.TryGetValue(levelId, out List<WheelTowerScoreLevelTargetData> value))
		{
			Nullable levelConfigById = WheelTowerConfig.Instance.GetLevelConfigById(levelId);
			List<WheelTowerScoreLevelTargetData> list = new List<WheelTowerScoreLevelTargetData>();
			NewTowerLevel value2 = levelConfigById.Value;
			foreach (DicIntInt item in value2.ScoreLevelRuleIter())
			{
				DicIntInt current = item;
				int key = current.Key;
				int value3 = current.Value;
				if (key != 0)
				{
					list.Add(new WheelTowerScoreLevelTargetData(key, value3));
				}
			}
			LevelIdToScoreLevelTargetDataList[levelId] = list;
			return list;
		}
		return value;
	}

	public bool CheckInInstanceDungeon()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (GameModeController.Instance.IsInInstance())
		{
			int instanceId = CreatureModel.Instance.GetInstanceId();
			Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
			if (!config.HasValue)
			{
				return false;
			}
			InstanceDungeon valueOrDefault = config.GetValueOrDefault();
			return valueOrDefault.InstSubType == 47;
		}
		return false;
	}

	public bool GetIsEndlessUnlockedInInstance()
	{
		if (IsEndlessUnlockedInInstance)
		{
			IsEndlessUnlockedInInstance = false;
			return true;
		}
		return false;
	}

	public void SetIsEndlessUnlockedInInstance(bool value)
	{
		IsEndlessUnlockedInInstance = value;
	}

	public string? GetNextCycleRemainTime()
	{
		double cycleBeginTime = ActivityData.CycleBeginTime;
		if (cycleBeginTime == -1.0)
		{
			return null;
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		return RemainTimeToText(cycleBeginTime - serverTime);
	}

	public string? GetCycleEndRemainTime()
	{
		double cycleEndTime = ActivityData.CycleEndTime;
		if (cycleEndTime == -1.0)
		{
			return null;
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		return RemainTimeToText(cycleEndTime - serverTime);
	}

	private string RemainTimeToText(double remainingTime)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (remainingTime <= 1.0)
		{
			remainingTime = 1.0;
		}
		ETimeType value = (ETimeType)((remainingTime >= 86400.0) ? 3 : ((!(remainingTime >= 3600.0)) ? 1 : 2));
		ETimeType value2 = (ETimeType)((remainingTime >= 86400.0) ? 2 : ((remainingTime >= 3600.0) ? 1 : 0));
		return TimeUtil.Instance.GetCountDownDataFormat2(remainingTime, value, value2).CountDownText;
	}

	private void BuildRoleData()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<NewTowerRole> roleConfigList = WheelTowerConfig.Instance.GetRoleConfigList();
		if (roleConfigList == null)
		{
			return;
		}
		foreach (NewTowerRole item in roleConfigList)
		{
			NewTowerRole current = item;
			if (current.TemplateRoleId != 0)
			{
				RoleToTemplate[current.Id] = current.TemplateRoleId;
				TemplateToRole[current.TemplateRoleId] = current.Id;
			}
		}
	}

	private void ClearRoleData()
	{
		RoleToTemplate.Clear();
		TemplateToRole.Clear();
		EnhancedRoleSetInterval.Clear();
	}

	public bool IsTemplateRole(int roleId)
	{
		return TemplateToRole.ContainsKey(roleId);
	}

	public int GetTemplateRoleId(int roleId)
	{
		if (!RoleToTemplate.TryGetValue(roleId, out var value))
		{
			return 0;
		}
		return value;
	}

	public int GetRealRoleId(int templateRoleId)
	{
		if (!TemplateToRole.TryGetValue(templateRoleId, out var value))
		{
			return 0;
		}
		return value;
	}

	public int TryGetRealRoleId(int roleId)
	{
		if (!IsTemplateRole(roleId))
		{
			return roleId;
		}
		return GetRealRoleId(roleId);
	}

	public string GetTemplateRoleDesc(int roleId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		int roleId2 = TryGetRealRoleId(roleId);
		NewTowerRole value = WheelTowerConfig.Instance.GetRoleConfigByRoleId(roleId2).Value;
		return value.TemplateDesc;
	}

	public List<int> GetEnhanceRoleIdList()
	{
		List<int> list = new List<int>();
		foreach (int item in EnhancedRoleSet)
		{
			list.Add(item);
		}
		return list;
	}

	public List<WheelTowerRoleEnhanceSkillData> GetEnhanceSkillInfoList(int roleId)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleConfigByRoleId = WheelTowerConfig.Instance.GetRoleConfigByRoleId(roleId);
		IReadOnlyList<Skill> skillList = RoleSkillConfig.Instance.GetSkillList(roleId);
		List<WheelTowerRoleEnhanceSkillData> list = new List<WheelTowerRoleEnhanceSkillData>();
		int[] array = new int[4] { 11, 2, 3, 6 };
		foreach (int num in array)
		{
			NewTowerRole value = roleConfigByRoleId.Value;
			string enhanceSkillDesc = value.GetEnhanceSkillDesc(num);
			value = roleConfigByRoleId.Value;
			Nullable enhanceSkillDescParam = value.GetEnhanceSkillDescParam(num);
			if (enhanceSkillDesc == null || !enhanceSkillDescParam.HasValue)
			{
				continue;
			}
			bool flag = false;
			foreach (Skill item in skillList)
			{
				Skill current = item;
				if (current.SkillType == num)
				{
					flag = true;
					WheelTowerRoleEnhanceSkillData wheelTowerRoleEnhanceSkillData = new WheelTowerRoleEnhanceSkillData();
					wheelTowerRoleEnhanceSkillData.SkillName = current.SkillName;
					wheelTowerRoleEnhanceSkillData.SkillIcon = current.Icon;
					StringArray value2 = enhanceSkillDescParam.Value;
					wheelTowerRoleEnhanceSkillData.SkillDesc = GetLocalDesc(enhanceSkillDesc, value2.ArrayString());
					list.Add(wheelTowerRoleEnhanceSkillData);
					break;
				}
			}
			if (!flag)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("roleId", roleId);
				buffer[1] = ("skillType", num);
				instance.Error((ELogModule)315, (ELogAuthor)72, "角色技能信息不存在", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		return list;
	}

	public bool IsEnhanceRole(int roleId)
	{
		int item = TryGetRealRoleId(roleId);
		return EnhancedRoleSet.Contains(item);
	}

	public List<string> GetRoleEnhanceDesc(int roleId)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleConfigByRoleId = WheelTowerConfig.Instance.GetRoleConfigByRoleId(roleId);
		List<string> list = new List<string>();
		int[] array = new int[4] { 11, 2, 3, 6 };
		foreach (int num in array)
		{
			NewTowerRole value = roleConfigByRoleId.Value;
			string enhanceSkillDesc = value.GetEnhanceSkillDesc(num);
			value = roleConfigByRoleId.Value;
			Nullable enhanceSkillDescParam = value.GetEnhanceSkillDescParam(num);
			if (enhanceSkillDesc != null && enhanceSkillDescParam.HasValue)
			{
				StringArray value2 = enhanceSkillDescParam.Value;
				list.Add(GetLocalDesc(enhanceSkillDesc, value2.ArrayString()));
			}
		}
		return list;
	}

	private string GetLocalDesc(string textId, string[] param)
	{
		return StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew(textId, (string)null), param);
	}

	public bool IsEnhanceSkill(int roleId, int skillId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (!IsEnhanceRole(roleId))
		{
			return false;
		}
		Skill value = RoleSkillConfig.Instance.GetSkillConfigById(skillId).Value;
		int skillType = value.SkillType;
		return GetRoleSkillEnhanceDescAndParam(roleId, skillType).HasValue;
	}

	public (string, string[])? GetRoleSkillEnhanceDescAndParam(int roleId, int skillType)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleConfigByRoleId = WheelTowerConfig.Instance.GetRoleConfigByRoleId(roleId);
		NewTowerRole value = roleConfigByRoleId.Value;
		string enhanceSkillDesc = value.GetEnhanceSkillDesc(skillType);
		if (enhanceSkillDesc == null)
		{
			return null;
		}
		value = roleConfigByRoleId.Value;
		Nullable enhanceSkillDescParam = value.GetEnhanceSkillDescParam(skillType);
		if (!enhanceSkillDescParam.HasValue)
		{
			return null;
		}
		StringArray value2 = enhanceSkillDescParam.Value;
		return (enhanceSkillDesc, value2.ArrayString());
	}

	public int GetSpecialUpRoleAddEnergy(int roleId)
	{
		if (!SpecialUpRoleMap.TryGetValue(roleId, out var value))
		{
			return 0;
		}
		return value;
	}

	public IWheelTowerMedalGroupData? GetMedalGroupData(int groupId)
	{
		return ActivityData.GetMedalGroupData(groupId);
	}

	public List<IWheelTowerMedalGroupData> GetSeasonMedalGroupList(int seasonId, EWheelTowerMedalType medalType)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<NewTowerMedal> medalConfigListBySeasonId = WheelTowerConfig.Instance.GetMedalConfigListBySeasonId(seasonId);
		if (medalConfigListBySeasonId == null || medalConfigListBySeasonId.Count == 0)
		{
			return new List<IWheelTowerMedalGroupData>();
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (NewTowerMedal item in medalConfigListBySeasonId)
		{
			NewTowerMedal current = item;
			if (!hashSet.Contains(current.GroupId) && ((medalType == EWheelTowerMedalType.Season) ? (current.CycleId == 0) : (current.CycleId > 0)))
			{
				hashSet.Add(current.GroupId);
			}
		}
		List<IWheelTowerMedalGroupData> list = new List<IWheelTowerMedalGroupData>();
		foreach (int item2 in hashSet)
		{
			IWheelTowerMedalGroupData medalGroupData = GetMedalGroupData(item2);
			if (medalGroupData != null)
			{
				list.Add(medalGroupData);
			}
		}
		return list;
	}

	public List<IWheelTowerMedalGroupData> GetAllSeasonMedalGroupList(int seasonId)
	{
		List<IWheelTowerMedalGroupData> seasonMedalGroupList = GetSeasonMedalGroupList(seasonId, EWheelTowerMedalType.Season);
		seasonMedalGroupList.AddRange(GetSeasonMedalGroupList(seasonId, EWheelTowerMedalType.Stage));
		return seasonMedalGroupList;
	}

	public int GetSeasonMedalReadId(int groupId)
	{
		if (groupId == 0)
		{
			return 0;
		}
		if (!(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)56) is ServerStorageMap serverStorageMap))
		{
			return 0;
		}
		return serverStorageMap.Get(groupId).GetValueOrDefault();
	}

	public bool HasUnreadSeasonMedalRedDot(int seasonId)
	{
		if (seasonId == 0)
		{
			return false;
		}
		List<IWheelTowerMedalGroupData> allSeasonMedalGroupList = GetAllSeasonMedalGroupList(seasonId);
		if (allSeasonMedalGroupList.Count == 0)
		{
			return false;
		}
		if (!(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)56) is ServerStorageMap serverStorageMap))
		{
			return false;
		}
		foreach (IWheelTowerMedalGroupData item in allSeasonMedalGroupList)
		{
			if (item.GroupId != 0 && item.CurrentMedalId > 0 && serverStorageMap.Get(item.GroupId).GetValueOrDefault() != item.CurrentMedalId)
			{
				return true;
			}
		}
		return false;
	}

	public void MarkSeasonMedalsRead(int seasonId)
	{
		if (seasonId == 0)
		{
			return;
		}
		List<IWheelTowerMedalGroupData> allSeasonMedalGroupList = GetAllSeasonMedalGroupList(seasonId);
		if (allSeasonMedalGroupList.Count == 0 || !(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)56) is ServerStorageMap serverStorageMap))
		{
			return;
		}
		foreach (IWheelTowerMedalGroupData item in allSeasonMedalGroupList)
		{
			if (item.GroupId != 0 && item.CurrentMedalId > 0)
			{
				serverStorageMap.Set(item.GroupId, item.CurrentMedalId);
			}
		}
	}

	public void CleanOldSeasonMedalsStorage(int currentSeasonId)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<NewTowerSeason> allSeasonConfigs = WheelTowerConfig.Instance.GetAllSeasonConfigs();
		if (allSeasonConfigs == null || !(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)56) is ServerStorageMap serverStorageMap))
		{
			return;
		}
		foreach (NewTowerSeason item in allSeasonConfigs)
		{
			NewTowerSeason current = item;
			if (current.Id == currentSeasonId || current.Id == 0)
			{
				continue;
			}
			IReadOnlyList<NewTowerMedal> medalConfigListBySeasonId = WheelTowerConfig.Instance.GetMedalConfigListBySeasonId(current.Id);
			if (medalConfigListBySeasonId == null)
			{
				continue;
			}
			foreach (NewTowerMedal item2 in medalConfigListBySeasonId)
			{
				NewTowerMedal current2 = item2;
				if (current2.GroupId != 0)
				{
					serverStorageMap.Delete(current2.GroupId);
				}
			}
		}
	}

	public static WheelTowerModel GetOrCreateInstance()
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
		_Instance = new WheelTowerModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static WheelTowerModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
