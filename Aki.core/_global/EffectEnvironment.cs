using System;
using System.Collections.Generic;
using UnrealEngine;

public class EffectEnvironment : Singleton
{
	public double GameTimeInSeconds;

	private float GlobalTimeScaleInternal = 1f;

	public bool UseLog = true;

	private readonly HashSet<int> BlockedEffectSourceEntityIds = new HashSet<int>();

	private readonly HashSet<string> BlockedEffectSourceAllowlist = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "/Game/Aki/Effect/EffectGroup/SC1JiJia10011/DA_Fx_Group_JiJia_Danqi_Loop_06.DA_Fx_Group_JiJia_Danqi_Loop_06" };

	private bool DisableOtherEffectInternal;

	public bool UsePool = true;

	private int EffectQualityBiasRemoteInternal = -1;

	public bool CloseEffectSubStat = true;

	public readonly bool OpenVisibilityOptimize = true;

	public readonly bool OpenDistanceOptimize = true;

	private static EffectEnvironment? _instance;

	public float GlobalTimeScale
	{
		get
		{
			return GlobalTimeScaleInternal;
		}
		set
		{
			if (GlobalTimeScaleInternal != value)
			{
				GlobalTimeScaleInternal = value;
				UKuroEffectSystemFunctionLibrary.SetGlobalTimeScale(value);
			}
		}
	}

	public bool EffectSourceBlockingEnabled { get; set; } = true;

	public bool DisableOtherEffect
	{
		get
		{
			return DisableOtherEffectInternal;
		}
		set
		{
			if (DisableOtherEffectInternal != value)
			{
				DisableOtherEffectInternal = value;
				UKuroEffectSystemFunctionLibrary.OnDisableOtherEffectChange(value);
			}
		}
	}

	public int EffectQualityBiasRemote
	{
		get
		{
			return EffectQualityBiasRemoteInternal;
		}
		set
		{
			if (EffectQualityBiasRemoteInternal != value)
			{
				EffectQualityBiasRemoteInternal = value;
				UKuroEffectSystemFunctionLibrary.OnEffectQualityBiasRemoteChange((float)value);
			}
		}
	}

	public static EffectEnvironment Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new EffectEnvironment();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public bool IsEffectSourceBlocked(int entityId)
	{
		if (EffectSourceBlockingEnabled)
		{
			return BlockedEffectSourceEntityIds.Contains(entityId);
		}
		return false;
	}

	public bool IsEffectAllowedForBlockedSource(string? path)
	{
		if (path != null)
		{
			return BlockedEffectSourceAllowlist.Contains(path);
		}
		return false;
	}

	public bool RegisterBlockedEffectSource(int entityId)
	{
		if (entityId != 0)
		{
			return BlockedEffectSourceEntityIds.Add(entityId);
		}
		return false;
	}

	public bool UnregisterBlockedEffectSource(int entityId)
	{
		return BlockedEffectSourceEntityIds.Remove(entityId);
	}

	public void Initialize()
	{
		UseLog = false;
	}

	public void Tick(float delta, UWorld world)
	{
		float num = delta * 0.001f;
		GameTimeInSeconds += num;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		EffectEnvironment? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static EffectEnvironment()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
