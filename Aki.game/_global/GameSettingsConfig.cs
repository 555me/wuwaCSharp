using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class GameSettingsConfig : ConfigBase
{
	private static GameSettingsConfig? _Instance;

	public static GameSettingsConfig Instance => _Instance;

	public IReadOnlyList<DeviceRenderFeature>? GetDeviceRenderFeatureConfigListByDeviceId(int deviceId)
	{
		return ConfigDeviceRenderFeatureByDeviceId.GetConfigList(deviceId, true);
	}

	public static GameSettingsConfig GetOrCreateInstance()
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
		_Instance = new GameSettingsConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GameSettingsConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
