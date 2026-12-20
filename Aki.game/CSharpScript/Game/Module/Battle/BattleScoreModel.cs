using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Battle;

[Model(0)]
public class BattleScoreModel : ModelBase
{
	private readonly Dictionary<int, int> ScoreMap = new Dictionary<int, int>();

	private readonly Dictionary<int, bool> ScoreEnableMap = new Dictionary<int, bool>();

	private readonly Dictionary<int, BattleScoreConf> ScoreConfigMap = new Dictionary<int, BattleScoreConf>();

	private readonly Dictionary<int, BattleScoreLevelConf> ScoreCurLevelConfigMap = new Dictionary<int, BattleScoreLevelConf>();

	private readonly Dictionary<int, BattleScoreLevelConf> ScoreMinLevelConfigMap = new Dictionary<int, BattleScoreLevelConf>();

	private readonly Dictionary<int, BattleScoreLevelConf> ScoreMaxLevelConfigMap = new Dictionary<int, BattleScoreLevelConf>();

	private int CurScoreId;

	public StateRef RougeScoreMusicState = new StateRef("game_rogue_combat_combo_rank", "none");

	private static BattleScoreModel? _Instance;

	public static BattleScoreModel Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		ScoreMap.Clear();
		ScoreEnableMap.Clear();
		CurScoreId = 0;
		RougeScoreMusicState.State = "none";
		return true;
	}

	public void HandleBattleScoreNotify(BattleScoreNotify notify)
	{
		UpdateScore(notify.BattleScoreConfId, notify.ScoreTotal);
	}

	public void HandleBattleScoreEnableNotify(BattleScoreEnableNotify notify)
	{
		UpdateScoreEnable(notify.BattleScoreConfId, notify.Enable);
	}

	public void CacheScoreConfig(int scoreId)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (!ScoreConfigMap.ContainsKey(scoreId))
		{
			Nullable battleScoreConfig = BattleScoreConfig.Instance.GetBattleScoreConfig(scoreId);
			if (battleScoreConfig.HasValue)
			{
				ScoreConfigMap[scoreId] = battleScoreConfig.Value;
			}
		}
	}

	public void UpdateScore(int scoreId, int score)
	{
		ScoreMap[scoreId] = score;
		if (CurScoreId != scoreId)
		{
			CurScoreId = scoreId;
			CacheScoreConfig(scoreId);
		}
		EventSystem.Instance.Emit(EEventName.BattleScoreChanged, scoreId, score);
	}

	public void UpdateScoreEnable(int scoreId, bool enable)
	{
		ScoreEnableMap[scoreId] = enable;
		if (!enable)
		{
			ScoreMap[scoreId] = 0;
		}
		CacheScoreConfig(scoreId);
		EventSystem.Instance.Emit(EEventName.BattleScoreEnableChanged, scoreId, enable);
	}

	public Nullable GetScoreConfig(int scoreId, bool cache = false)
	{
		Nullable valueOrNull = DictionaryExtension.GetValueOrNull<int, BattleScoreConf>((IReadOnlyDictionary<int, BattleScoreConf>)ScoreConfigMap, scoreId);
		if (!valueOrNull.HasValue & cache)
		{
			CacheScoreConfig(scoreId);
			valueOrNull = DictionaryExtension.GetValueOrNull<int, BattleScoreConf>((IReadOnlyDictionary<int, BattleScoreConf>)ScoreConfigMap, scoreId);
		}
		return valueOrNull;
	}

	public int GetScore(int scoreId)
	{
		return ScoreMap.GetValueOrDefault(scoreId, 0);
	}

	public int GetScoreLevel(int scoreId)
	{
		return UpdateAndGetScoreLevelInternal(scoreId);
	}

	public Nullable GetScoreCurLevelConfig(int scoreId)
	{
		UpdateAndGetScoreLevelInternal(scoreId);
		return DictionaryExtension.GetValueOrNull<int, BattleScoreLevelConf>((IReadOnlyDictionary<int, BattleScoreLevelConf>)ScoreCurLevelConfigMap, scoreId);
	}

	public bool IsScoreInLevel(int scoreId, Nullable levelConf)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (!levelConf.HasValue)
		{
			return false;
		}
		int valueOrDefault = ScoreMap.GetValueOrDefault(scoreId, 0);
		BattleScoreLevelConf value = levelConf.Value;
		if (valueOrDefault >= value.LowerUpperLimits(0))
		{
			value = levelConf.Value;
			return valueOrDefault < value.LowerUpperLimits(1);
		}
		return false;
	}

	protected int UpdateAndGetScoreLevelInternal(int scoreId)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		Nullable valueOrNull = DictionaryExtension.GetValueOrNull<int, BattleScoreLevelConf>((IReadOnlyDictionary<int, BattleScoreLevelConf>)ScoreCurLevelConfigMap, scoreId);
		BattleScoreLevelConf val;
		if (valueOrNull.HasValue && IsScoreInLevel(scoreId, valueOrNull))
		{
			val = valueOrNull.Value;
			return val.Level;
		}
		Nullable scoreConfig = GetScoreConfig(scoreId, cache: true);
		if (!scoreConfig.HasValue)
		{
			return 0;
		}
		BattleScoreConfig instance = BattleScoreConfig.Instance;
		BattleScoreConf value = scoreConfig.Value;
		IReadOnlyList<BattleScoreLevelConf> battleScoreActionConfigByGroupId = instance.GetBattleScoreActionConfigByGroupId(value.LevelGroupId);
		if (battleScoreActionConfigByGroupId == null)
		{
			return 0;
		}
		UpdateMinMaxLevelConfig(scoreId);
		int valueOrDefault = ScoreMap.GetValueOrDefault(scoreId, 0);
		if (!ScoreMinLevelConfigMap.ContainsKey(scoreId))
		{
			return 0;
		}
		val = ScoreMinLevelConfigMap[scoreId];
		if (valueOrDefault <= val.LowerUpperLimits(0))
		{
			ScoreCurLevelConfigMap[scoreId] = ScoreMinLevelConfigMap[scoreId];
			val = ScoreMinLevelConfigMap[scoreId];
			return val.Level;
		}
		val = ScoreMaxLevelConfigMap[scoreId];
		if (valueOrDefault >= val.LowerUpperLimits(1))
		{
			ScoreCurLevelConfigMap[scoreId] = ScoreMaxLevelConfigMap[scoreId];
			val = ScoreMaxLevelConfigMap[scoreId];
			return val.Level;
		}
		foreach (BattleScoreLevelConf item in battleScoreActionConfigByGroupId)
		{
			BattleScoreLevelConf current = item;
			if (IsScoreInLevel(scoreId, current))
			{
				ScoreCurLevelConfigMap[scoreId] = current;
				return current.Level;
			}
		}
		return 0;
	}

	protected void UpdateMinMaxLevelConfig(int scoreId)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		if (ScoreMinLevelConfigMap.ContainsKey(scoreId) && ScoreMaxLevelConfigMap.ContainsKey(scoreId))
		{
			return;
		}
		Nullable scoreConfig = GetScoreConfig(scoreId, cache: true);
		if (!scoreConfig.HasValue)
		{
			return;
		}
		BattleScoreConfig instance = BattleScoreConfig.Instance;
		BattleScoreConf value = scoreConfig.Value;
		IReadOnlyList<BattleScoreLevelConf> battleScoreActionConfigByGroupId = instance.GetBattleScoreActionConfigByGroupId(value.LevelGroupId);
		if (battleScoreActionConfigByGroupId == null)
		{
			return;
		}
		int? num = null;
		int? num2 = null;
		foreach (BattleScoreLevelConf item in battleScoreActionConfigByGroupId)
		{
			BattleScoreLevelConf current = item;
			if (!num.HasValue || current.Level < num)
			{
				ScoreMinLevelConfigMap[scoreId] = current;
				num = current.Level;
			}
			if (!num2.HasValue || current.Level > num2)
			{
				ScoreMaxLevelConfigMap[scoreId] = current;
				num2 = current.Level;
			}
		}
	}

	public IReadOnlyDictionary<int, int> GetScoreMap()
	{
		return ScoreMap;
	}

	public IReadOnlyDictionary<int, bool> GetScoreEnableMap()
	{
		return ScoreEnableMap;
	}

	public int GetCurScoreId()
	{
		return CurScoreId;
	}

	public int GetCurScore()
	{
		return GetScore(CurScoreId);
	}

	public static BattleScoreModel GetOrCreateInstance()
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
		_Instance = new BattleScoreModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BattleScoreModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public BattleScoreModel()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected Obj, but got Unknown
	}
}
