using System;
using System.Collections.Generic;
using Aki.Config;

public class GamepadConfig : ConfigBase
{
	private static GamepadConfig? _Instance;

	public static GamepadConfig Instance => _Instance;

	public Nullable GetPsFeedbackReason(string reason)
	{
		return ConfigPsFeedbackById.GetConfig(reason, true);
	}

	public IReadOnlyList<PsFeedback>? GetAllPsFeedbackConfig()
	{
		return ConfigPsFeedbackAll.GetConfigList(true);
	}

	public float GetAudioHapticSceneScalePlot()
	{
		return ConfigCommonParamById.GetFloatConfig("AudioHapticSceneScalePlot") ?? 1f;
	}

	public float GetAudioHapticSceneScalePlotLevelD()
	{
		return ConfigCommonParamById.GetFloatConfig("AudioHapticSceneScalePlotLevelD").GetValueOrDefault();
	}

	public float GetAudioHapticSceneScaleVehicleRadio()
	{
		return ConfigCommonParamById.GetFloatConfig("AudioHapticSceneScaleVehicleRadio") ?? 0.3f;
	}

	public float GetAudioHapticSceneScaleFight()
	{
		return ConfigCommonParamById.GetFloatConfig("AudioHapticSceneScaleFight") ?? 1f;
	}

	public float GetAudioHapticSceneScaleVehicle()
	{
		return ConfigCommonParamById.GetFloatConfig("AudioHapticSceneScaleVehicle") ?? 0.6f;
	}

	public float GetAudioHapticSceneScaleDefault()
	{
		return ConfigCommonParamById.GetFloatConfig("AudioHapticSceneScaleDefault").GetValueOrDefault();
	}

	public static GamepadConfig GetOrCreateInstance()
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
		_Instance = new GamepadConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GamepadConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
