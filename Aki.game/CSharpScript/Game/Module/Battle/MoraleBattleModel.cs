using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Battle;

[Model(0)]
public class MoraleBattleModel : ModelBase
{
	private const int EXTRA_TEMP_MORALE_MAX_LEVEL_BUFF_ID = 632400018;

	private const int EXTRA_TEMP_MORALE_MAX_LEVEL = 100;

	private int MoraleConfigId;

	private int MoraleExp;

	private int MoraleMaxExp;

	private int MoraleLevel = 1;

	private int TempMoraleLevel;

	private int TempMoraleExp;

	private int MoraleIndomitableLevel = 1;

	private bool IsMoraleActiveInternal;

	private bool IsMoraleInited;

	private IReadOnlyList<MoraleKeepLevel>? ExpConfigListInternal;

	private IReadOnlyList<BattleScoreLevelConf>? TempExpConfigListInternal;

	private Dictionary<int, int>? LevelExpCache;

	private Dictionary<int, (int, int)>? TempLevelExpRangeCache;

	private int ExpRatio;

	private int LastMoraleLevel = 1;

	private bool IsCheckTempMoraleMaxLevelBuff;

	private bool IsUnlockTempMoraleMaxLevel;

	private static MoraleBattleModel? _Instance;

	public static MoraleBattleModel Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		ExpConfigListInternal = null;
		TempExpConfigListInternal = null;
		LevelExpCache = null;
		TempLevelExpRangeCache = null;
		IsCheckTempMoraleMaxLevelBuff = false;
		return true;
	}

	public bool IsMoraleActive()
	{
		return IsMoraleActiveInternal;
	}

	public void SetMoraleActive(bool active)
	{
		IsMoraleActiveInternal = active;
	}

	public int GetMoraleLevel()
	{
		return MoraleLevel;
	}

	public int GetMoraleMaxLevel()
	{
		IReadOnlyList<MoraleKeepLevel> expConfigList = GetExpConfigList();
		if (expConfigList != null)
		{
			return expConfigList.Count - 1;
		}
		return 1;
	}

	public int GetLastMoraleLevel()
	{
		return LastMoraleLevel;
	}

	public int GetMoraleIndomitableLevel()
	{
		return MoraleIndomitableLevel;
	}

	public int GetTempMoraleLevel()
	{
		return TempMoraleLevel;
	}

	public int GetTempMoraleExp()
	{
		return TempMoraleExp;
	}

	public int GetExpRatio()
	{
		return ExpRatio;
	}

	public int GetTempMoraleMaxLevel()
	{
		IReadOnlyList<BattleScoreLevelConf> tempExpConfigList = GetTempExpConfigList();
		if (tempExpConfigList != null)
		{
			if (!IsCheckTempMoraleMaxLevelBuff)
			{
				IsCheckTempMoraleMaxLevelBuff = true;
				WorldEntity? worldEntity = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
				CharacterBuffComponent obj = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<CharacterBuffComponent>() : null);
				if (obj != null && obj.HasBuff(632400018L))
				{
					IsUnlockTempMoraleMaxLevel = true;
				}
				else
				{
					IsUnlockTempMoraleMaxLevel = false;
				}
			}
			if (IsUnlockTempMoraleMaxLevel)
			{
				return tempExpConfigList.Count;
			}
			return Math.Max(1, tempExpConfigList.Count - 100);
		}
		return 1;
	}

	public int GetMoraleMaxExp()
	{
		if (MoraleMaxExp == 0)
		{
			MoraleMaxExp = GetLevelExp(GetMoraleMaxLevel());
		}
		return MoraleMaxExp;
	}

	public void SetIsUnlockTempMoraleMaxLevel(bool isUnlock)
	{
		IsUnlockTempMoraleMaxLevel = isUnlock;
	}

	private IReadOnlyList<MoraleKeepLevel>? GetExpConfigList()
	{
		if (ExpConfigListInternal == null)
		{
			ExpConfigListInternal = MoraleBattleConfig.Instance.GetAllExpConfig() ?? Array.Empty<MoraleKeepLevel>();
		}
		return ExpConfigListInternal;
	}

	private IReadOnlyList<BattleScoreLevelConf>? GetTempExpConfigList()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (TempExpConfigListInternal == null)
		{
			Nullable moraleConfig = MoraleBattleConfig.Instance.GetMoraleConfig(MoraleConfigId);
			int num;
			if (!moraleConfig.HasValue)
			{
				num = 0;
			}
			else
			{
				MoralePlay valueOrDefault = moraleConfig.GetValueOrDefault();
				num = valueOrDefault.BattleScoreId;
			}
			int id = num;
			Nullable battleScoreConfig = BattleScoreConfig.Instance.GetBattleScoreConfig(id);
			if (battleScoreConfig.HasValue)
			{
				BattleScoreConfig instance = BattleScoreConfig.Instance;
				BattleScoreConf value = battleScoreConfig.Value;
				TempExpConfigListInternal = instance.GetBattleScoreActionConfigByGroupId(value.LevelGroupId);
			}
		}
		return TempExpConfigListInternal;
	}

	public int GetLevelExp(int level)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, int>? levelExpCache = LevelExpCache;
		if (levelExpCache != null && levelExpCache.TryGetValue(level, out var value))
		{
			return value;
		}
		IReadOnlyList<MoraleKeepLevel> expConfigList = GetExpConfigList();
		if (level >= 0 && level < expConfigList.Count)
		{
			Nullable expConfig = MoraleBattleConfig.Instance.GetExpConfig(level);
			if (expConfig.HasValue)
			{
				if (LevelExpCache == null)
				{
					LevelExpCache = new Dictionary<int, int>();
				}
				Dictionary<int, int>? levelExpCache2 = LevelExpCache;
				MoraleKeepLevel value2 = expConfig.Value;
				levelExpCache2[level] = value2.Experience;
				value2 = expConfig.Value;
				return value2.Experience;
			}
		}
		return 0;
	}

	public (int, int) GetTempLevelExpRange(int level)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, (int, int)>? tempLevelExpRangeCache = TempLevelExpRangeCache;
		if (tempLevelExpRangeCache != null && tempLevelExpRangeCache.TryGetValue(level, out var value))
		{
			return value;
		}
		(int, int) tuple = default;
		foreach (BattleScoreLevelConf tempExpConfig in GetTempExpConfigList())
		{
			BattleScoreLevelConf current = tempExpConfig;
			if (current.Level == level || (current.Level == 1 && level == 0))
			{
				if (TempLevelExpRangeCache == null)
				{
					TempLevelExpRangeCache = new Dictionary<int, (int, int)>();
				}
				if (level == 0)
				{
					tuple.Item1 = 0;
					tuple.Item2 = current.LowerUpperLimits(0);
				}
				else
				{
					tuple.Item1 = current.LowerUpperLimits(0);
					tuple.Item2 = current.LowerUpperLimits(1);
				}
				TempLevelExpRangeCache[level] = tuple;
				return tuple;
			}
		}
		return (0, 0);
	}

	public int GetMoraleLevelUpExp(int? targetLevel = null)
	{
		int num = targetLevel ?? MoraleLevel;
		int moraleMaxLevel = GetMoraleMaxLevel();
		if (num >= moraleMaxLevel)
		{
			num = moraleMaxLevel - 1;
		}
		int levelExp = GetLevelExp(num);
		int levelExp2 = GetLevelExp(num + 1);
		return Math.Max(0, levelExp2 - levelExp);
	}

	public int GetMoraleCurrentLevelExp()
	{
		if (MoraleLevel == 1)
		{
			return MoraleExp;
		}
		if (MoraleLevel == GetMoraleMaxLevel())
		{
			return GetMoraleLevelUpExp(MoraleLevel - 1);
		}
		int levelExp = GetLevelExp(MoraleLevel - 1);
		return Math.Max(0, MoraleExp - levelExp);
	}

	public float GetMoraleCurrentExpProgress()
	{
		if (MoraleLevel == GetMoraleMaxLevel())
		{
			return 1f;
		}
		int moraleCurrentLevelExp = GetMoraleCurrentLevelExp();
		int moraleLevelUpExp = GetMoraleLevelUpExp();
		if (moraleLevelUpExp != 0)
		{
			return (float)moraleCurrentLevelExp / (float)moraleLevelUpExp;
		}
		return 0f;
	}

	public int GetTempMoraleLevelUpExp(int? targetLevel = null)
	{
		int level = targetLevel ?? TempMoraleLevel;
		(int, int) tempLevelExpRange = GetTempLevelExpRange(level);
		return Math.Max(0, tempLevelExpRange.Item2 - tempLevelExpRange.Item1);
	}

	public int GetTempMoraleLevelExp()
	{
		(int, int) tempLevelExpRange = GetTempLevelExpRange(TempMoraleLevel);
		return Math.Max(0, TempMoraleExp - tempLevelExpRange.Item1);
	}

	public float GetTempMoraleExpProgress()
	{
		int tempMoraleLevelExp = GetTempMoraleLevelExp();
		int tempMoraleLevelUpExp = GetTempMoraleLevelUpExp();
		if (tempMoraleLevelUpExp != 0)
		{
			return Math.Min(1f, (float)tempMoraleLevelExp / (float)tempMoraleLevelUpExp);
		}
		return 0f;
	}

	public void HandleMoraleInfoNotify(MoraleInfoNotify notify)
	{
		MoraleConfigId = notify.MoraleConfigId;
		ExpRatio = notify.ExpRatio;
		bool isStart = notify.IsStart;
		if (!IsMoraleInited)
		{
			GetExpConfigList();
			GetMoraleMaxExp();
			SetMoraleInfoByNotify(notify);
			IsMoraleInited = true;
		}
		if (IsMoraleActive() != isStart)
		{
			SetMoraleActive(isStart);
			EventSystem.Instance.Emit(EEventName.OnMoraleActiveChanged, isStart);
		}
		if (isStart)
		{
			int moraleLevel = MoraleLevel;
			int tempMoraleLevel = TempMoraleLevel;
			int num = moraleLevel + tempMoraleLevel;
			int num2 = notify.KeepMoraleLevel + notify.TempMoraleLevel;
			bool flag = num != num2;
			int num3 = Math.Min(MoraleMaxExp, notify.KeepMoraleExp);
			if (MoraleExp != num3)
			{
				int moraleExp = MoraleExp;
				MoraleExp = num3;
				MoraleLevel = notify.KeepMoraleLevel;
				EventSystem.Instance.Emit(EEventName.OnMoraleExpChanged, moraleExp, MoraleExp, moraleLevel, MoraleLevel);
			}
			if (TempMoraleExp != notify.TempMoraleExp)
			{
				int tempMoraleExp = TempMoraleExp;
				TempMoraleExp = notify.TempMoraleExp;
				TempMoraleLevel = notify.TempMoraleLevel;
				EventSystem.Instance.Emit(EEventName.OnMoraleTempExpChanged, tempMoraleExp, TempMoraleExp, tempMoraleLevel, TempMoraleLevel);
			}
			if (flag)
			{
				EventSystem.Instance.Emit(EEventName.OnMoraleSumLevelChanged, moraleLevel, MoraleLevel, tempMoraleLevel, TempMoraleLevel);
			}
			if (MoraleIndomitableLevel != notify.IndomitableLevel)
			{
				int moraleIndomitableLevel = MoraleIndomitableLevel;
				MoraleIndomitableLevel = notify.IndomitableLevel;
				EventSystem.Instance.Emit(EEventName.OnMoraleIndomitableLevelChanged, moraleIndomitableLevel, MoraleIndomitableLevel);
			}
			if (notify.Reason == 1)
			{
				LastMoraleLevel = moraleLevel;
				EventSystem.Instance.Emit(EEventName.OnMoraleBattleFail);
			}
		}
		else
		{
			SetMoraleInfoByNotify(notify);
		}
	}

	private void SetMoraleInfoByNotify(MoraleInfoNotify notify)
	{
		MoraleExp = Math.Min(MoraleMaxExp, notify.KeepMoraleExp);
		MoraleLevel = notify.KeepMoraleLevel;
		MoraleIndomitableLevel = notify.IndomitableLevel;
		TempMoraleLevel = notify.TempMoraleLevel;
		TempMoraleExp = notify.TempMoraleExp;
	}

	public EMoraleLevelDiffType GetMoraleLevelDiffType(int compareLevel, int? playerLevel = null)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		int num = (playerLevel ?? (GetMoraleLevel() + GetTempMoraleLevel())) - compareLevel;
		IReadOnlyList<MoraleLevelDiffShow> allLevelDiffShowConfig = MoraleBattleConfig.Instance.GetAllLevelDiffShowConfig();
		EMoraleLevelDiffType eMoraleLevelDiffType = EMoraleLevelDiffType.Easy;
		if (allLevelDiffShowConfig == null)
		{
			return eMoraleLevelDiffType;
		}
		foreach (MoraleLevelDiffShow item in allLevelDiffShowConfig)
		{
			MoraleLevelDiffShow current = item;
			if (num >= current.LevelDiffLower && num < current.LevelDiffUpper)
			{
				eMoraleLevelDiffType = (EMoraleLevelDiffType)current.MonsterLevelPattern;
				if (eMoraleLevelDiffType > EMoraleLevelDiffType.Hard)
				{
					eMoraleLevelDiffType = EMoraleLevelDiffType.Hard;
				}
				else if (eMoraleLevelDiffType < EMoraleLevelDiffType.Easy)
				{
					eMoraleLevelDiffType = EMoraleLevelDiffType.Easy;
				}
				break;
			}
		}
		return eMoraleLevelDiffType;
	}

	public static MoraleBattleModel GetOrCreateInstance()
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
		_Instance = new MoraleBattleModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MoraleBattleModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
