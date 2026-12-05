using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.GamePlay.FindSunSpirit;
using CSharpScript.Game.LevelGamePlay.FindSunSprite.Performance;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.FindSunSprite;

[Model(0)]
public class FindSunSpiritModel : ModelBase
{
	public AActor? CurrentCameraActor;

	public BP_FindSunSpiritGlobalConfig_C? GlobalConfig;

	public IFindSunSpirit? Config;

	public Vector? LevelPosition;

	public Rotator? LevelRotator;

	public Quat? LevelQuat;

	public List<FindSunSpiritEndTarget>? LevelEndTargetList;

	public int ResetTimes;

	public int FailResetDelayTime;

	public bool IsGameFinish;

	public bool GameFinishResult;

	public Action<bool>? OnFindSunSpiritFinish;

	public IFindSunSpiritUploadInfo? UploadInfo;

	public FindSunSpiritLevelConfig? LevelConfig;

	public bool IsGameplayReady;

	public FindSunSpiritLevelPlay? LevelPlay;

	public FindSunSpiritPerformManager? PerformManager;

	public bool IsTriggerCooldown;

	public int TriggerCooldownTime;

	public TimerHandle? TriggerCooldownTimer;

	private static FindSunSpiritModel? _Instance;

	public static FindSunSpiritModel Instance => _Instance;

	public static FindSunSpiritModel GetOrCreateInstance()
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
		_Instance = new FindSunSpiritModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FindSunSpiritModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
