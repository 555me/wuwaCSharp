using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.LevelGamePlay.BigStuffedDoll;

[Model(0)]
public class BigStuffedDollModel : ModelBase
{
	private int CurrentGameplayId;

	public int BehaviorTreeConfigId;

	public int BrokenRockEntityPbDataId;

	public long BrokenRockEntityCreatureDataId;

	private Nullable GameDbConfig;

	private BrokenRockConfig? GameJsonConfig;

	private Dictionary<int, BrokenRockRingConfig>? GameJsonRingConfig;

	public readonly BigStuffedGameInfo GameInfo = new BigStuffedGameInfo();

	private EGameStage GameStage;

	public bool GameResult;

	public float CurrentScore;

	public EArrowDirection CurrentArrowDirection;

	public EGameStage LastGameStage;

	private static BigStuffedDollModel? _Instance;

	public OneOf<BrokenRockConfig, BrokenRockConfig> Config
	{
		get
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			if (!GameDbConfig.HasValue)
			{
				return default;
			}
			return OneOf<BrokenRockConfig, BrokenRockConfig>.op_Implicit(GameDbConfig.Value);
		}
	}

	public static BigStuffedDollModel Instance => _Instance;

	public void GameplayStart(int id, int treeConfigId)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		CurrentGameplayId = id;
		BehaviorTreeConfigId = treeConfigId;
		SetGameStage(EGameStage.None);
		GameInfo.Clear();
		CurrentScore = 0f;
		CurrentArrowDirection = EArrowDirection.Clockwise;
		InitialConfig();
		if (Config.HasValue)
		{
			string[] array;
			if (Config.IsT1)
			{
				BrokenRockConfig asT = Config.AsT1;
				array = asT.EntityUid.Split('_');
			}
			else
			{
				array = Config.AsT2.EntityUid.Split('_');
			}
			int.TryParse(array[2], out BrokenRockEntityPbDataId);
		}
	}

	public void InitialConfig()
	{
		GameDbConfig = ConfigBrokenRockConfigById.GetConfig(CurrentGameplayId, true);
	}

	private Dictionary<int, int> StringToMapValue(string stringValue)
	{
		string[] array = stringValue.Replace("[", "").Replace("]", "").Split(',');
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			string[] array3 = array2[i].Split(':');
			dictionary[int.Parse(array3[0])] = int.Parse(array3[1]);
		}
		return dictionary;
	}

	public int GetCurrentGameplayId()
	{
		return CurrentGameplayId;
	}

	public void SetGameStage(EGameStage stage)
	{
		LastGameStage = GameStage;
		GameStage = stage;
		EventSystem.Instance.Emit(EEventName.OnBigStuffedDollGameStageUpdate, GameStage);
	}

	public EGameStage GetGameStage()
	{
		return GameStage;
	}

	public void EnterNextGameStage()
	{
		LastGameStage = GameStage;
		EventSystem.Instance.Emit(EEventName.OnBigStuffedDollGameStageUpdate, ++GameStage);
	}

	public void ArrowEnterNextValidArea()
	{
		int validAreaNum = GameInfo.GetValidAreaNum();
		if (validAreaNum != 0)
		{
			int currentArrowStayTotalIndex = GameInfo.CurrentArrowStayTotalIndex;
			switch (CurrentArrowDirection)
			{
			case EArrowDirection.Clockwise:
				GameInfo.CurrentArrowStayTotalIndex++;
				break;
			case EArrowDirection.Anticlockwise:
				GameInfo.CurrentArrowStayTotalIndex--;
				break;
			}
			if (GameInfo.CurrentArrowStayTotalIndex > validAreaNum - 1)
			{
				GameInfo.CurrentArrowStayTotalIndex = 0;
			}
			else if (GameInfo.CurrentArrowStayTotalIndex < 0)
			{
				GameInfo.CurrentArrowStayTotalIndex = validAreaNum - 1;
			}
			if (currentArrowStayTotalIndex != GameInfo.CurrentArrowStayTotalIndex)
			{
				int currentArrowStayRingId = GameInfo.CurrentArrowStayRingId;
				GameInfo.UpdateCurrentArrowStayInfo();
				EventSystem.Instance.Emit(EEventName.OnBigStuffedDollArrowStayAreaUpdate, currentArrowStayRingId, GameInfo.CurrentArrowStayRingId, GameInfo.CurrentArrowStayRelativeValidAreaIndex);
			}
		}
	}

	public int GetGlobalTime()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable gameDbConfig = ref GameDbConfig;
		if (!gameDbConfig.HasValue)
		{
			return 0;
		}
		BrokenRockConfig valueOrDefault = gameDbConfig.GetValueOrDefault();
		return valueOrDefault.GlobalTime;
	}

	public int GetScoreDown()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable gameDbConfig = ref GameDbConfig;
		if (!gameDbConfig.HasValue)
		{
			return 0;
		}
		BrokenRockConfig valueOrDefault = gameDbConfig.GetValueOrDefault();
		return valueOrDefault.ScoreDown;
	}

	public OneOf<BrokenRockRing, BrokenRockRingConfig> GetRingConfig(int ringId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigBrokenRockRingById.GetConfig(ringId, true);
		if (!config.HasValue)
		{
			return default;
		}
		return OneOf<BrokenRockRing, BrokenRockRingConfig>.op_Implicit(config.Value);
	}

	public int GetArrowSpeed(Nullable ringConfig)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		if (!ringConfig.HasValue)
		{
			return result;
		}
		float currentScore = CurrentScore;
		if (ringConfig.Value.IsT1)
		{
			BrokenRockRing asT = ringConfig.Value.AsT1;
			for (int i = 0; i < asT.SpeedLength; i++)
			{
				Nullable val = asT.Speed(i);
				DicIntInt value = val.Value;
				int key = value.Key;
				value = val.Value;
				int value2 = value.Value;
				if (!(currentScore >= (float)key))
				{
					break;
				}
				result = value2;
			}
		}
		else
		{
			foreach (KeyValuePair<int, int> item in ringConfig.Value.AsT2.Speed)
			{
				int key2 = item.Key;
				int value3 = item.Value;
				if (currentScore >= (float)key2)
				{
					result = value3;
					continue;
				}
				break;
			}
		}
		return result;
	}

	public void ArrowDirectionReverse()
	{
		switch (CurrentArrowDirection)
		{
		case EArrowDirection.Clockwise:
			CurrentArrowDirection = EArrowDirection.Anticlockwise;
			break;
		case EArrowDirection.Anticlockwise:
			CurrentArrowDirection = EArrowDirection.Clockwise;
			break;
		}
		GameInfo.OnArrowDirectionReverse();
	}

	public static BigStuffedDollModel GetOrCreateInstance()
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
		_Instance = new BigStuffedDollModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BigStuffedDollModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
