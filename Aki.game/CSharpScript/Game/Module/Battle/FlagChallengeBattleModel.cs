using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.FlagChallenge;
using CSharpScript.Game.Module.TrainingDegree;

namespace CSharpScript.Game.Module.Battle;

[Model(0)]
public class FlagChallengeBattleModel : ModelBase
{
	private int ActivityIdIntl;

	private int LevelIdIntl;

	private int InstanceIdIntl;

	private int AreaIdIntl;

	private int StrongholdIdIntl;

	private bool IsNeedShowMainViewIntl;

	private FlagChallengeSettleInfo SettleInfoIntl;

	private FlagChallengeRoleLevelInfo CacheLevelInfo;

	private FlagChallengeRoleLevelInfo FixedLevelInfo;

	private FlagChallengeRoleLevelInfo TempLevelInfo;

	private int BoxExp;

	private FlagChallengeRoleLevelInfo CalculatedLevelInfo;

	private FlagChallengeRoleLevelInfo PreCalculatedLevelInfo;

	private FlagChallengeRoleLevelInfo PreFixedLevelInfo;

	private FlagChallengeRoleLevelInfo PreTempLevelInfo;

	private readonly Dictionary<int, (int, int)> TempLevelExpRangeCache = new Dictionary<int, (int, int)>();

	private bool IsFlagChallengeBattleActiveIntl;

	private IReadOnlyList<BattleScoreLevelConf>? TempExpConfigListInternal;

	private static FlagChallengeBattleModel? _Instance;

	public int ActivityId => ActivityIdIntl;

	public int LevelId => LevelIdIntl;

	public int InstanceId => InstanceIdIntl;

	public bool IsInFlagChallengeDungeon => InstanceIdIntl > 0;

	public int StrongholdId
	{
		get
		{
			return StrongholdIdIntl;
		}
		set
		{
			StrongholdIdIntl = value;
		}
	}

	public int AreaId
	{
		get
		{
			return AreaIdIntl;
		}
		set
		{
			AreaIdIntl = value;
		}
	}

	public bool IsNeedShowMainView
	{
		get
		{
			return IsNeedShowMainViewIntl;
		}
		set
		{
			IsNeedShowMainViewIntl = value;
		}
	}

	public FlagChallengeSettleInfo SettleInfo => SettleInfoIntl;

	public static FlagChallengeBattleModel Instance => _Instance;

	protected override bool OnInit()
	{
		ResetLevelInfo();
		return true;
	}

	public void HandleInstNotify(FlagChallengeInstNotify notify)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		int challengeLevelId = notify.ChallengeLevelId;
		Nullable levelConfig = FlagChallengeConfig.Instance.GetLevelConfig(challengeLevelId);
		LevelIdIntl = challengeLevelId;
		FlagChallengeLevel value = levelConfig.Value;
		ActivityIdIntl = value.ActivityId;
		value = levelConfig.Value;
		InstanceIdIntl = value.InstId;
		FlagChallengeRoleLevelInfo flagChallengePerRoleLevelInfo = notify.FlagChallengePerRoleLevelInfo;
		if (flagChallengePerRoleLevelInfo != null)
		{
			FixedLevelInfo.Level = flagChallengePerRoleLevelInfo.PerLevel;
			FixedLevelInfo.Exp = flagChallengePerRoleLevelInfo.PerExp;
			CacheLevelInfo.Level = flagChallengePerRoleLevelInfo.PerLevel;
			CacheLevelInfo.Exp = flagChallengePerRoleLevelInfo.PerExp;
		}
		FlagChallengeRoleLevelInfo flagChallengeTempRoleLevelInfo = notify.FlagChallengeTempRoleLevelInfo;
		if (flagChallengeTempRoleLevelInfo != null)
		{
			TempLevelInfo.Level = flagChallengeTempRoleLevelInfo.PerLevel;
			TempLevelInfo.Exp = flagChallengeTempRoleLevelInfo.PerExp;
		}
		BoxExp = notify.BoxExp;
		UpdateCalculatedLevelInfo();
		UpdatePreCalculatedLevelInfo(GetCalculatedLevel(), GetCalculatedLevelExp());
		UpdatePreFixedLevelInfo(GetFixedLevel(), GetFixedLevelExp());
		UpdatePreTempLevelData(GetTempLevel(), GetTempLevelExp());
		OnEnterInstance();
	}

	public void OnEnterInstance()
	{
		SetFlagChallengeBattleActive(active: true);
		EventSystem.Instance.Emit(EEventName.OnFlagChallengeDungeonActiveChanged, p1: true);
	}

	public void HandleSettleNotify(int levelId)
	{
		SettleInfoIntl = new FlagChallengeSettleInfo
		{
			Level = GetFixedLevel(),
			CacheLevel = GetCacheLevel(),
			BoxLevel = GetBoxLevel()
		};
		UpdateRoleTempLevelData(0, 0);
		UpdateBoxExp(0);
	}

	public void OnLeaveInstance()
	{
		BoxExp = 0;
		TempLevelExpRangeCache.Clear();
		TempExpConfigListInternal = null;
		LevelIdIntl = 0;
		ActivityIdIntl = 0;
		InstanceIdIntl = 0;
		SetFlagChallengeBattleActive(active: false);
	}

	public bool IsFlagChallengeBattleActive()
	{
		return IsFlagChallengeBattleActiveIntl;
	}

	public void SetFlagChallengeBattleActive(bool active)
	{
		if (active != IsFlagChallengeBattleActiveIntl)
		{
			IsFlagChallengeBattleActiveIntl = active;
			EventSystem.Instance.Emit(EEventName.OnFlagChallengeDungeonActiveChanged, active);
		}
	}

	public int GetTempFlagChallengeMaxLevel()
	{
		return GetTempExpConfigList()?.Count ?? 1;
	}

	private IReadOnlyList<BattleScoreLevelConf>? GetTempExpConfigList()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (TempExpConfigListInternal == null)
		{
			Nullable activityConfig = FlagChallengeConfig.Instance.GetActivityConfig(ActivityId);
			int num;
			if (!activityConfig.HasValue)
			{
				num = 0;
			}
			else
			{
				FlagChallengeActivity valueOrDefault = activityConfig.GetValueOrDefault();
				num = valueOrDefault.BattleScoreId;
			}
			int id = num;
			Nullable battleScoreConfig = BattleScoreConfig.Instance.GetBattleScoreConfig(id);
			if (battleScoreConfig.HasValue)
			{
				BattleScoreConf valueOrDefault2 = battleScoreConfig.GetValueOrDefault();
				TempExpConfigListInternal = BattleScoreConfig.Instance.GetBattleScoreActionConfigByGroupId(valueOrDefault2.LevelGroupId);
			}
		}
		return TempExpConfigListInternal;
	}

	private void ResetLevelInfo()
	{
		CacheLevelInfo = new FlagChallengeRoleLevelInfo
		{
			Level = 0,
			Exp = 0
		};
		FixedLevelInfo = new FlagChallengeRoleLevelInfo
		{
			Level = 0,
			Exp = 0
		};
		TempLevelInfo = new FlagChallengeRoleLevelInfo
		{
			Level = 0,
			Exp = 0
		};
		CalculatedLevelInfo = new FlagChallengeRoleLevelInfo
		{
			Level = 0,
			Exp = 0
		};
		PreCalculatedLevelInfo = new FlagChallengeRoleLevelInfo
		{
			Level = 0,
			Exp = 0
		};
		PreFixedLevelInfo = new FlagChallengeRoleLevelInfo
		{
			Level = 0,
			Exp = 0
		};
		PreTempLevelInfo = new FlagChallengeRoleLevelInfo
		{
			Level = 0,
			Exp = 0
		};
		BoxExp = 0;
	}

	public IReadOnlyList<TrainingData> GetTrainingDataList()
	{
		TrainingData trainingData = new TrainingData();
		TrainingData trainingData2 = new TrainingData();
		trainingData.Icon = "SP_IconDeathKillEnemy";
		trainingData.NameId = "Morale_32_Fail_ElimatePath";
		trainingData2.Icon = "SP_IconDeathCapturePoint";
		trainingData2.NameId = "Morale_32_Fail_OccupyPath";
		return new _003C_003Ez__ReadOnlyArray<TrainingData>(new TrainingData[2] { trainingData2, trainingData });
	}

	public void UpdateRoleLevelData(int level, int exp)
	{
		UpdatePreFixedLevelInfo(GetFixedLevel(), GetFixedLevelExp());
		FixedLevelInfo.Level = level;
		FixedLevelInfo.Exp = exp;
		UpdateCalculatedLevelInfo();
		int preCalculatedLevelExp = GetPreCalculatedLevelExp();
		int calculatedLevelExp = GetCalculatedLevelExp();
		int preCalculatedLevel = GetPreCalculatedLevel();
		int calculatedLevel = GetCalculatedLevel();
		if (preCalculatedLevelExp != calculatedLevelExp || preCalculatedLevel != calculatedLevel)
		{
			EventSystem.Instance.Emit(EEventName.OnFlagChallengeExpChanged, preCalculatedLevelExp, calculatedLevelExp, preCalculatedLevel, calculatedLevel);
		}
		CheckIsTotalLevelChanged();
	}

	public void UpdateRoleTempLevelData(int level, int exp)
	{
		UpdatePreTempLevelData(GetTempLevel(), GetTempLevelExp());
		TempLevelInfo.Level = level;
		TempLevelInfo.Exp = exp;
		int preTempLevelExp = GetPreTempLevelExp();
		int tempLevelExp = GetTempLevelExp();
		if (preTempLevelExp != tempLevelExp)
		{
			EventSystem.Instance.Emit(EEventName.OnFlagChallengeTempExpChanged, preTempLevelExp, tempLevelExp, GetPreTempLevel(), GetTempLevel());
		}
		CheckIsTotalLevelChanged();
	}

	public void UpdateBoxExp(int exp)
	{
		BoxExp = exp;
		UpdateCalculatedLevelInfo();
		int preCalculatedLevelExp = GetPreCalculatedLevelExp();
		int calculatedLevelExp = GetCalculatedLevelExp();
		int preCalculatedLevel = GetPreCalculatedLevel();
		int calculatedLevel = GetCalculatedLevel();
		if (preCalculatedLevelExp != calculatedLevelExp || preCalculatedLevel != calculatedLevel)
		{
			EventSystem.Instance.Emit(EEventName.OnFlagChallengeExpChanged, preCalculatedLevelExp, calculatedLevelExp, preCalculatedLevel, calculatedLevel);
		}
		CheckIsTotalLevelChanged();
	}

	private void CheckIsTotalLevelChanged()
	{
		int preTotalLevel = GetPreTotalLevel();
		int totalLevel = GetTotalLevel();
		if (preTotalLevel != totalLevel)
		{
			EventSystem.Instance.Emit(EEventName.OnFlagChallengeTotalLevelChanged, GetPreCalculatedLevel(), GetCalculatedLevel(), GetPreTempLevel(), GetTempLevel());
		}
	}

	private void UpdatePreCalculatedLevelInfo(int level, int exp)
	{
		PreCalculatedLevelInfo.Level = level;
		PreCalculatedLevelInfo.Exp = exp;
	}

	private void UpdatePreFixedLevelInfo(int level, int exp)
	{
		PreFixedLevelInfo.Level = level;
		PreFixedLevelInfo.Exp = exp;
	}

	private void UpdatePreTempLevelData(int level, int exp)
	{
		PreTempLevelInfo.Level = level;
		PreTempLevelInfo.Exp = exp;
	}

	public int GetFixedLevel()
	{
		return FixedLevelInfo.Level;
	}

	public int GetFixedLevelExp()
	{
		return FixedLevelInfo.Exp;
	}

	public int GetTempLevel()
	{
		return TempLevelInfo.Level;
	}

	public int GetTempLevelExp()
	{
		return TempLevelInfo.Exp;
	}

	public int GetBoxLevel()
	{
		return GetCalculatedLevel() - GetFixedLevel();
	}

	public int GetBoxExp()
	{
		return BoxExp;
	}

	public int GetCalculatedLevel()
	{
		return CalculatedLevelInfo.Level;
	}

	public int GetCalculatedLevelExp()
	{
		return CalculatedLevelInfo.Exp;
	}

	public int GetPreCalculatedLevel()
	{
		return PreCalculatedLevelInfo.Level;
	}

	public int GetPreCalculatedLevelExp()
	{
		return PreCalculatedLevelInfo.Exp;
	}

	private void UpdateCalculatedLevelInfo()
	{
		UpdatePreCalculatedLevelInfo(GetCalculatedLevel(), GetCalculatedLevelExp());
		int i = GetFixedLevel();
		int num = GetFixedLevelExp() + GetBoxExp();
		for (int maxLevel = FlagChallengeModel.Instance.GetMaxLevel(ActivityId); i < maxLevel; i++)
		{
			int levelExp = FlagChallengeModel.Instance.GetLevelExp(ActivityId, i + 1);
			if (num < levelExp)
			{
				break;
			}
		}
		CalculatedLevelInfo.Level = i;
		CalculatedLevelInfo.Exp = num;
		EventSystem.Instance.Emit(EEventName.OnFlagChallengeCalculatedLevelUpdate, GetCalculatedLevel());
	}

	public int GetTotalLevel()
	{
		return GetCalculatedLevel() + GetTempLevel();
	}

	public int GetTotalLevelExp()
	{
		return GetCalculatedLevelExp();
	}

	public int GetPreFixedLevel()
	{
		return PreFixedLevelInfo.Level;
	}

	public int GetPreFixedLevelExp()
	{
		return PreFixedLevelInfo.Exp;
	}

	public int GetPreTempLevel()
	{
		return PreTempLevelInfo.Level;
	}

	public int GetPreTempLevelExp()
	{
		return PreTempLevelInfo.Exp;
	}

	public int GetPreTotalLevel()
	{
		return GetPreCalculatedLevel() + GetPreTempLevel();
	}

	public int GetPreTotalLevelExp()
	{
		return GetPreCalculatedLevelExp();
	}

	public int GetCacheLevel()
	{
		return CacheLevelInfo.Level;
	}

	public int GetCacheLevelExp()
	{
		return CacheLevelInfo.Exp;
	}

	public int GetTempLevelUpExp(int? targetLevel = null)
	{
		int level = targetLevel ?? GetTempLevel();
		(int, int) tempLevelExpRange = GetTempLevelExpRange(level);
		return Math.Max(0, tempLevelExpRange.Item2 - tempLevelExpRange.Item1);
	}

	public float GetTempExpProgress()
	{
		(int, int) tempLevelExpRange = GetTempLevelExpRange(GetTempLevel());
		int num = Math.Max(0, GetTempLevelExp() - tempLevelExpRange.Item1);
		int tempLevelUpExp = GetTempLevelUpExp();
		if (tempLevelUpExp != 0)
		{
			return Math.Min(1f, (float)num / (float)tempLevelUpExp);
		}
		return 0f;
	}

	public (int, int) GetTempLevelExpRange(int level)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (TempLevelExpRangeCache.TryGetValue(level, out var value))
		{
			return value;
		}
		foreach (BattleScoreLevelConf tempExpConfig in GetTempExpConfigList())
		{
			BattleScoreLevelConf current = tempExpConfig;
			if (current.Level == level || (current.Level == 1 && level == 0))
			{
				(int, int) tuple = (current.LowerUpperLimits(0), current.LowerUpperLimits(1));
				if (level == 0)
				{
					tuple.Item1 = 0;
					tuple.Item2 = current.LowerUpperLimits(0);
				}
				TempLevelExpRangeCache[level] = tuple;
				return tuple;
			}
		}
		return (0, 0);
	}

	public IBattleUiHoverTipsC GetInTheBattleBuffInfo()
	{
		BattleUiHoverTipsC battleUiHoverTipsC = new BattleUiHoverTipsC
		{
			TitleKey = "Morale_title_15"
		};
		int num = 1;
		List<IBattleUiHoverTipsDescInfoC> list = new List<IBattleUiHoverTipsDescInfoC>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<IBattleUiHoverTipsDescInfoC> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = new BattleUiHoverTipsDescInfoC
		{
			DescKey = "Morale_title_23"
		};
		battleUiHoverTipsC.DescInfoList = list;
		return battleUiHoverTipsC;
	}

	public static FlagChallengeBattleModel GetOrCreateInstance()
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
		_Instance = new FlagChallengeBattleModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FlagChallengeBattleModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
