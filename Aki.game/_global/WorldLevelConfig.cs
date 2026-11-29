using System;
using Aki.Config;

[Config(0)]
public class WorldLevelConfig : ConfigBase
{
	private static WorldLevelConfig? _Instance;

	public static WorldLevelConfig Instance => _Instance;

	public Nullable GetWorldLevelConfig(int worldLevel)
	{
		Nullable config = ConfigWorldLevelById.GetConfig(worldLevel, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)100, (ELogAuthor)19, "找不到worldLevel = 的配置", new ReadOnlySpan<(string, object)>(("worldLevel", (object)worldLevel)));
			return null;
		}
		return config;
	}

	public int? GetCommonValue(string keyName)
	{
		return ConfigCommonParamById.GetIntConfig(keyName);
	}

	public static WorldLevelConfig GetOrCreateInstance()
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
		_Instance = new WorldLevelConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static WorldLevelConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
