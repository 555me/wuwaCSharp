using System;
using AkiClient.Game.Aki.Data.Gameplay.RhythmGame;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

[Model(0)]
public class RhythmGameModel : ModelBase
{
	public AActor? ForceTargetActor;

	public USplineComponent? CurSplineComponent;

	public Vector SplineLocation = Vector.Create();

	public BP_RhythmGameConfig_C? RhythmGameConfig;

	public bool OnRoadMode;

	private int CurSpeedLevelConfigIndexValue;

	public int FeverCeiling;

	private int[] ScoreMultipliers = Array.Empty<int>();

	private static RhythmGameModel? _Instance;

	public int CurSpeedLevelConfigIndex
	{
		get
		{
			return CurSpeedLevelConfigIndexValue;
		}
		set
		{
			if (CurSpeedLevelConfigIndexValue != value)
			{
				CurSpeedLevelConfigIndexValue = value;
				EventSystem.Instance.Emit(EEventName.OnRhythmGameSpeedLevelConfigIndexChanged, value);
			}
		}
	}

	public static RhythmGameModel Instance => _Instance;

	private void ClearCache()
	{
		ForceTargetActor = null;
		CurSplineComponent = null;
		RhythmGameConfig = null;
	}

	protected override bool OnLeaveLevel()
	{
		ClearCache();
		return true;
	}

	protected override bool OnChangeMode()
	{
		ClearCache();
		return true;
	}

	public RhythmGameSpeedLevelConfig? GetCurrentSpeedLevelConfig()
	{
		return RhythmGameConfig.SpeedLevelConfig.Get(CurSpeedLevelConfigIndex);
	}

	public RhythmGameSpeedLevelConfig? GetSpeedLevelConfigByIndex(int configIndex)
	{
		if (configIndex < 0)
		{
			return null;
		}
		return RhythmGameConfig.SpeedLevelConfig.Get(configIndex);
	}

	public int GetScoreMultiplierByLevel(int levelIndex)
	{
		if (levelIndex >= ScoreMultipliers.Length)
		{
			return 1;
		}
		return ScoreMultipliers[levelIndex];
	}

	public void InitializeScoreMultipliers()
	{
		FKuroRhythmGameConfig val = RhythmGameConfig?.Config;
		if ((UnrealScriptStructProxy)(object)val == (UnrealScriptStructProxy)null)
		{
			ScoreMultipliers = new int[5] { 1, 1, 1, 1, 1 };
			return;
		}
		FKuroRhythmGameHiddenScore hiddenScore = val.HiddenScore;
		if ((UnrealScriptStructProxy)(object)hiddenScore == (UnrealScriptStructProxy)null)
		{
			ScoreMultipliers = new int[5] { 1, 1, 1, 1, 1 };
		}
		else
		{
			ScoreMultipliers = new int[5] { hiddenScore.Level1ScoreMultiplier, hiddenScore.Level2ScoreMultiplier, hiddenScore.Level3ScoreMultiplier, hiddenScore.Level4ScoreMultiplier, hiddenScore.Level5ScoreMultiplier };
		}
	}

	public static RhythmGameModel GetOrCreateInstance()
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
		_Instance = new RhythmGameModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RhythmGameModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
