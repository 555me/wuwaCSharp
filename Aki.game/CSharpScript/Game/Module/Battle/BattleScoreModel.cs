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
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
	}
}
