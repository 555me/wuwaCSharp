using System;
using Aki.Config;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using UnrealEngine;

public class GameplayCueController : IStaticVariableResetter
{
	public const int INVALID_CUE_HANDLE = 0;

	public const int INSTANT_CUE_HANDLE = -1;

	private static int LastHandle;

	static GameplayCueController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static Nullable GetConfigById(long cueId)
	{
		Nullable config = ConfigGameplayCueById.GetConfig(cueId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)29, "无法找到Cue配置！", new ReadOnlySpan<(string, object)>(("cueId", (object)cueId)));
			return null;
		}
		return config;
	}

	public static int GenerateHandle()
	{
		return ++LastHandle;
	}

	public static EMaterial GetMaterialType(UObject? materielObject)
	{
		if (materielObject is PD_CharacterControllerData_C)
		{
			return EMaterial.Data;
		}
		if (materielObject is PD_CharacterControllerDataGroup_C)
		{
			return EMaterial.DataGroup;
		}
		return EMaterial.Other;
	}

	public static ETargetSourceType GetTargetSourceType(GameplayCue cueConfig)
	{
		if (!((((cueConfig.ParametersLength > 0) ? cueConfig.Parameters(0) : null) ?? "0") == "1"))
		{
			return ETargetSourceType.LockOn;
		}
		return ETargetSourceType.Skill;
	}

	public static void CreateStaticDefaultValue()
	{
		LastHandle = 0;
	}

	public static void ResetStaticDefaultValue()
	{
		LastHandle = 0;
	}
}
