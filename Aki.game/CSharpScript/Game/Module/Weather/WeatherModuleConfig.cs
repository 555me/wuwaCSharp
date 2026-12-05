using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Weather;

[Config(0)]
public class WeatherModuleConfig : ConfigBase
{
	private static WeatherModuleConfig? _Instance;

	public static WeatherModuleConfig Instance => _Instance;

	public Nullable GetWeatherConfig(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigWeatherById.GetConfig(id, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public WeatherDefines.EWeatherType GetWeatherType(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigWeatherById.GetConfig(id, true);
		if (config.HasValue)
		{
			Weather value = config.Value;
			return (WeatherDefines.EWeatherType)value.WeatherType;
		}
		return WeatherDefines.EWeatherType.None;
	}

	public Nullable GetWeatherSwitchConfig(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigWeatherSwitchById.GetConfig(id, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public IReadOnlyList<WeatherSwitch>? GetWeatherSwitchConfigAll()
	{
		return ConfigWeatherSwitchAll.GetConfigList(true);
	}

	public static WeatherModuleConfig GetOrCreateInstance()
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
		_Instance = new WeatherModuleConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static WeatherModuleConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
